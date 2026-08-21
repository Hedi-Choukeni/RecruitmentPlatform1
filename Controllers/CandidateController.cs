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
    [Authorize(Roles = "Candidate")]
    public class CandidateController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;
        private readonly INotificationService _notificationService;

        public CandidateController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IFileService fileService,
            INotificationService notificationService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var candidate = await _context.Candidates
                .Include(c => c.Applications)
                    .ThenInclude(a => a.JobOffer)
                        .ThenInclude(j => j!.Company)
                .Include(c => c.FavoriteJobs)
                .Include(c => c.Educations)
                .Include(c => c.Experiences)
                .Include(c => c.CandidateSkills)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (candidate == null)
            {
                // Auto create candidate record if missing
                candidate = new Candidate { UserId = user.Id };
                _context.Candidates.Add(candidate);
                await _context.SaveChangesAsync();
            }

            var upcomingInterviews = await _context.Interviews
                .Include(i => i.Application)
                    .ThenInclude(a => a!.JobOffer)
                        .ThenInclude(j => j!.Company)
                .Where(i => i.Application!.CandidateId == candidate.Id && i.InterviewDate >= DateTime.UtcNow && i.Status == InterviewStatus.Scheduled)
                .OrderBy(i => i.InterviewDate)
                .ToListAsync();

            var notifications = await _notificationService.GetUserNotificationsAsync(user.Id, 5);

            int completion = CalculateCompletion(user, candidate);

            var vm = new CandidateDashboardViewModel
            {
                CandidateName = $"{user.FirstName} {user.LastName}",
                ProfileCompletionPercentage = completion,
                TotalApplications = candidate.Applications.Count,
                PendingApplications = candidate.Applications.Count(a => a.Status == ApplicationStatus.Pending),
                AcceptedApplications = candidate.Applications.Count(a => a.Status == ApplicationStatus.Accepted),
                RejectedApplications = candidate.Applications.Count(a => a.Status == ApplicationStatus.Rejected),
                FavoriteJobsCount = candidate.FavoriteJobs.Count,
                UpcomingInterviews = upcomingInterviews,
                RecentNotifications = notifications,
                RecentApplications = candidate.Applications.OrderByDescending(a => a.AppliedAt).Take(5).ToList()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var candidate = await _context.Candidates
                .Include(c => c.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .Include(c => c.Educations)
                .Include(c => c.Experiences)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (candidate == null)
            {
                candidate = new Candidate { UserId = user.Id };
                _context.Candidates.Add(candidate);
                await _context.SaveChangesAsync();
            }

            var allSkills = await _context.Skills.OrderBy(s => s.Name).ToListAsync();
            var candidateSkillIds = candidate.CandidateSkills.Select(cs => cs.SkillId).ToList();

            var vm = new CandidateProfileViewModel
            {
                Id = candidate.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                ExistingProfilePicture = user.ProfilePicture,
                ProfessionalTitle = candidate.ProfessionalTitle,
                Biography = candidate.Biography,
                DateOfBirth = candidate.DateOfBirth,
                Address = candidate.Address,
                City = candidate.City,
                Country = candidate.Country,
                YearsOfExperience = candidate.YearsOfExperience,
                ExistingCVFilePath = candidate.CVFilePath,
                LinkedInUrl = candidate.LinkedInUrl,
                GitHubUrl = candidate.GitHubUrl,
                ProfileCompletionPercentage = CalculateCompletion(user, candidate),
                SelectedSkillIds = candidateSkillIds,
                AvailableSkills = allSkills,
                Educations = candidate.Educations.OrderByDescending(e => e.StartDate).ToList(),
                Experiences = candidate.Experiences.OrderByDescending(e => e.StartDate).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(CandidateProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var candidate = await _context.Candidates
                .Include(c => c.CandidateSkills)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (candidate == null) return NotFound();

            // Update User fields
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;

            if (model.ProfilePictureFile != null)
            {
                try
                {
                    var uploadedPath = await _fileService.UploadFileAsync(
                        model.ProfilePictureFile,
                        "profiles",
                        new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }
                    );
                    if (uploadedPath != null) user.ProfilePicture = uploadedPath;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await _userManager.UpdateAsync(user);

            // Update Candidate fields
            candidate.ProfessionalTitle = model.ProfessionalTitle;
            candidate.Biography = model.Biography;
            candidate.DateOfBirth = model.DateOfBirth;
            candidate.Address = model.Address;
            candidate.City = model.City;
            candidate.Country = model.Country;
            candidate.YearsOfExperience = model.YearsOfExperience;
            candidate.LinkedInUrl = model.LinkedInUrl;
            candidate.GitHubUrl = model.GitHubUrl;

            if (model.CVFile != null)
            {
                try
                {
                    var uploadedCv = await _fileService.UploadFileAsync(
                        model.CVFile,
                        "cvs",
                        new[] { ".pdf", ".doc", ".docx" }
                    );
                    if (uploadedCv != null) candidate.CVFilePath = uploadedCv;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            // Update Skills
            _context.CandidateSkills.RemoveRange(candidate.CandidateSkills);
            if (model.SelectedSkillIds != null && model.SelectedSkillIds.Any())
            {
                foreach (var skillId in model.SelectedSkillIds)
                {
                    _context.CandidateSkills.Add(new CandidateSkill { CandidateId = candidate.Id, SkillId = skillId });
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction(nameof(Profile));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEducation(string institution, string degree, string fieldOfStudy, DateTime startDate, DateTime? endDate, string? description)
        {
            var user = await _userManager.GetUserAsync(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (candidate != null)
            {
                var edu = new Education
                {
                    CandidateId = candidate.Id,
                    Institution = institution,
                    Degree = degree,
                    FieldOfStudy = fieldOfStudy,
                    StartDate = startDate,
                    EndDate = endDate,
                    Description = description
                };
                _context.Educations.Add(edu);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Education added!";
            }
            return RedirectToAction(nameof(Profile));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEducation(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            var edu = await _context.Educations.FirstOrDefaultAsync(e => e.Id == id && e.CandidateId == candidate!.Id);
            if (edu != null)
            {
                _context.Educations.Remove(edu);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Education deleted!";
            }
            return RedirectToAction(nameof(Profile));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExperience(string companyName, string position, DateTime startDate, DateTime? endDate, bool isCurrent, string? description)
        {
            var user = await _userManager.GetUserAsync(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (candidate != null)
            {
                var exp = new Experience
                {
                    CandidateId = candidate.Id,
                    CompanyName = companyName,
                    Position = position,
                    StartDate = startDate,
                    EndDate = isCurrent ? null : endDate,
                    IsCurrent = isCurrent,
                    Description = description
                };
                _context.Experiences.Add(exp);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Experience added!";
            }
            return RedirectToAction(nameof(Profile));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExperience(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            var exp = await _context.Experiences.FirstOrDefaultAsync(e => e.Id == id && e.CandidateId == candidate!.Id);
            if (exp != null)
            {
                _context.Experiences.Remove(exp);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Experience deleted!";
            }
            return RedirectToAction(nameof(Profile));
        }

        public async Task<IActionResult> Applications()
        {
            var user = await _userManager.GetUserAsync(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (candidate == null) return NotFound();

            var applications = await _context.Applications
                .Include(a => a.JobOffer)
                    .ThenInclude(j => j!.Company)
                .Include(a => a.Interviews)
                .Where(a => a.CandidateId == candidate.Id)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            return View(applications);
        }

        public async Task<IActionResult> Favorites()
        {
            var user = await _userManager.GetUserAsync(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (candidate == null) return NotFound();

            var favorites = await _context.FavoriteJobs
                .Include(f => f.JobOffer)
                    .ThenInclude(j => j!.Company)
                .Include(f => f.JobOffer!.JobOfferSkills)
                    .ThenInclude(js => js.Skill)
                .Where(f => f.CandidateId == candidate.Id)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return View(favorites);
        }

        private int CalculateCompletion(ApplicationUser user, Candidate candidate)
        {
            int score = 0;
            if (!string.IsNullOrEmpty(user.FirstName) && !string.IsNullOrEmpty(user.LastName)) score += 15;
            if (!string.IsNullOrEmpty(candidate.ProfessionalTitle)) score += 15;
            if (!string.IsNullOrEmpty(candidate.Biography)) score += 15;
            if (!string.IsNullOrEmpty(candidate.CVFilePath)) score += 25;
            if (candidate.CandidateSkills != null && candidate.CandidateSkills.Any()) score += 15;
            if (candidate.Educations != null && candidate.Educations.Any()) score += 15;
            return Math.Min(score, 100);
        }
    }
}
