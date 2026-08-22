using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentPlatform.Data;
using RecruitmentPlatform.Models;
using RecruitmentPlatform.Services.Interfaces;
using RecruitmentPlatform.ViewModels;

namespace RecruitmentPlatform.Controllers
{
    [Authorize]
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;
        private readonly INotificationService _notificationService;
        private readonly IWebHostEnvironment _environment;

        public ApplicationController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IFileService fileService,
            INotificationService notificationService,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
            _notificationService = notificationService;
            _environment = environment;
        }

        // GET: Application/Apply/5
        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> Apply(int jobId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (candidate == null)
            {
                TempData["ErrorMessage"] = "Please complete your profile before applying for jobs.";
                return RedirectToAction("Profile", "Candidate");
            }

            var job = await _context.JobOffers
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.Id == jobId && j.IsActive);

            if (job == null || (job.ExpirationDate.HasValue && job.ExpirationDate < DateTime.UtcNow))
            {
                TempData["ErrorMessage"] = "This job offer is no longer active or available.";
                return RedirectToAction("Index", "JobOffer");
            }

            // Check duplicate application
            bool alreadyApplied = await _context.Applications.AnyAsync(a => a.CandidateId == candidate.Id && a.JobOfferId == jobId);
            if (alreadyApplied)
            {
                TempData["ErrorMessage"] = "You have already applied for this job offer.";
                return RedirectToAction("Details", "JobOffer", new { id = jobId });
            }

            var vm = new ApplicationCreateViewModel
            {
                JobOfferId = job.Id,
                JobTitle = job.Title,
                CompanyName = job.Company?.CompanyName ?? "",
                ExistingCVFilePath = candidate.CVFilePath
            };

            return View(vm);
        }

        // POST: Application/Apply
        [Authorize(Roles = "Candidate")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplicationCreateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (candidate == null) return NotFound();

            var job = await _context.JobOffers
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.Id == model.JobOfferId && j.IsActive);

            if (job == null) return NotFound();

            bool alreadyApplied = await _context.Applications.AnyAsync(a => a.CandidateId == candidate.Id && a.JobOfferId == model.JobOfferId);
            if (alreadyApplied)
            {
                TempData["ErrorMessage"] = "You have already applied for this job offer.";
                return RedirectToAction("Details", "JobOffer", new { id = model.JobOfferId });
            }

            string? cvPath = candidate.CVFilePath;
            if (model.NewCVFile != null)
            {
                try
                {
                    cvPath = await _fileService.UploadFileAsync(model.NewCVFile, "cvs", new[] { ".pdf", ".doc", ".docx" });
                    candidate.CVFilePath = cvPath; // Save new CV as profile default
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(model);
                }
            }

            if (string.IsNullOrEmpty(cvPath))
            {
                ModelState.AddModelError("", "Please upload a CV to submit your application.");
                return View(model);
            }

            var application = new Application
            {
                JobOfferId = job.Id,
                CandidateId = candidate.Id,
                CoverLetter = model.CoverLetter,
                CVFilePath = cvPath,
                Status = ApplicationStatus.Pending,
                AppliedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            // Notify Recruiter
            if (job.Company != null && !string.IsNullOrEmpty(job.Company.UserId))
            {
                await _notificationService.CreateNotificationAsync(
                    job.Company.UserId,
                    "New Application Received",
                    $"{user.FirstName} {user.LastName} applied for '{job.Title}'.",
                    "Application"
                );
            }

            // Notify Candidate
            await _notificationService.CreateNotificationAsync(
                user.Id,
                "Application Submitted",
                $"Your application for '{job.Title}' at {job.Company?.CompanyName} was submitted successfully.",
                "Application"
            );

            TempData["SuccessMessage"] = "Application submitted successfully.";
            return RedirectToAction("Applications", "Candidate");
        }

        // POST: Application/Cancel/5
        [Authorize(Roles = "Candidate")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (candidate == null) return NotFound();

            var application = await _context.Applications
                .Include(a => a.JobOffer)
                    .ThenInclude(j => j!.Company)
                .FirstOrDefaultAsync(a => a.Id == id && a.CandidateId == candidate.Id);

            if (application != null && application.Status == ApplicationStatus.Pending)
            {
                application.Status = ApplicationStatus.Cancelled;
                application.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                if (application.JobOffer?.Company != null)
                {
                    await _notificationService.CreateNotificationAsync(
                        application.JobOffer.Company.UserId,
                        "Application Cancelled",
                        $"{user!.FirstName} {user.LastName} cancelled their application for '{application.JobOffer.Title}'.",
                        "Application"
                    );
                }

                TempData["SuccessMessage"] = "Application cancelled successfully.";
            }

            return RedirectToAction("Applications", "Candidate");
        }

        // Candidate / Recruiter CV Download Action
        public async Task<IActionResult> DownloadCV(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return NotFound();

            var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var fullPath = Path.Combine(webRoot, filePath.TrimStart('/').TrimStart('\\'));
            if (!System.IO.File.Exists(fullPath)) return NotFound();

            var memory = new MemoryStream();
            using (var stream = new FileStream(fullPath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            var contentType = "application/octet-stream";
            var ext = Path.GetExtension(fullPath).ToLowerInvariant();
            if (ext == ".pdf") contentType = "application/pdf";
            else if (ext == ".doc") contentType = "application/msword";
            else if (ext == ".docx") contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            return File(memory, contentType, Path.GetFileName(fullPath));
        }
    }
}
