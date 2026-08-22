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
    [Authorize(Roles = "Recruiter")]
    public class RecruiterController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;
        private readonly INotificationService _notificationService;
        private readonly IMatchingService _matchingService;

        public RecruiterController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IFileService fileService,
            INotificationService notificationService,
            IMatchingService matchingService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
            _notificationService = notificationService;
            _matchingService = matchingService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var company = await _context.Companies
                .Include(c => c.JobOffers)
                    .ThenInclude(j => j.Applications)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (company == null)
            {
                return RedirectToAction("Profile", "Company");
            }

            var companyJobIds = company.JobOffers.Select(j => j.Id).ToList();
            var allApplications = await _context.Applications
                .Include(a => a.JobOffer)
                .Where(a => companyJobIds.Contains(a.JobOfferId))
                .ToListAsync();

            var upcomingInterviews = await _context.Interviews
                .Include(i => i.Application)
                    .ThenInclude(a => a!.Candidate)
                        .ThenInclude(c => c!.User)
                .Include(i => i.Application)
                    .ThenInclude(a => a!.JobOffer)
                .Where(i => companyJobIds.Contains(i.Application!.JobOfferId) && i.InterviewDate >= DateTime.UtcNow && i.Status == InterviewStatus.Scheduled)
                .OrderBy(i => i.InterviewDate)
                .ToListAsync();

            // Monthly applications chart data
            var monthlyChartLabels = new List<string>();
            var monthlyChartData = new List<int>();
            for (int i = 5; i >= 0; i--)
            {
                var monthDate = DateTime.UtcNow.AddMonths(-i);
                monthlyChartLabels.Add(monthDate.ToString("MMM yyyy"));
                monthlyChartData.Add(allApplications.Count(a => a.AppliedAt.Month == monthDate.Month && a.AppliedAt.Year == monthDate.Year));
            }

            var appsByStatus = new Dictionary<string, int>
            {
                { "Pending", allApplications.Count(a => a.Status == ApplicationStatus.Pending) },
                { "Accepted", allApplications.Count(a => a.Status == ApplicationStatus.Accepted) },
                { "Rejected", allApplications.Count(a => a.Status == ApplicationStatus.Rejected) },
                { "Interview", allApplications.Count(a => a.Status == ApplicationStatus.Interview) },
                { "Cancelled", allApplications.Count(a => a.Status == ApplicationStatus.Cancelled) }
            };

            var jobsByContract = company.JobOffers
                .GroupBy(j => j.ContractType.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            var vm = new RecruiterDashboardViewModel
            {
                CompanyName = company.CompanyName,
                TotalJobOffers = company.JobOffers.Count,
                ActiveJobs = company.JobOffers.Count(j => j.IsActive),
                ClosedJobs = company.JobOffers.Count(j => !j.IsActive),
                TotalApplications = allApplications.Count,
                PendingApplications = allApplications.Count(a => a.Status == ApplicationStatus.Pending),
                AcceptedCandidates = allApplications.Count(a => a.Status == ApplicationStatus.Accepted),
                RejectedCandidates = allApplications.Count(a => a.Status == ApplicationStatus.Rejected),
                UpcomingInterviews = upcomingInterviews,
                MonthlyChartLabels = monthlyChartLabels,
                MonthlyChartData = monthlyChartData,
                ApplicationsByStatus = appsByStatus,
                JobsByContractType = jobsByContract
            };

            return View(vm);
        }

        // GET: Recruiter/JobOffers
        public async Task<IActionResult> JobOffers()
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (company == null) return RedirectToAction("Profile", "Company");

            var jobs = await _context.JobOffers
                .Include(j => j.Applications)
                .Where(j => j.CompanyId == company.Id)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

            return View(jobs);
        }

        // GET: Recruiter/CreateJob
        [HttpGet]
        public async Task<IActionResult> CreateJob()
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (company == null) return RedirectToAction("Profile", "Company");

            var vm = new JobOfferCreateViewModel
            {
                AvailableSkills = await _context.Skills.OrderBy(s => s.Name).ToListAsync(),
                ExpirationDate = DateTime.UtcNow.AddDays(30)
            };

            return View(vm);
        }

        // POST: Recruiter/CreateJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob(JobOfferCreateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (company == null) return RedirectToAction("Profile", "Company");

            if (!ModelState.IsValid)
            {
                model.AvailableSkills = await _context.Skills.OrderBy(s => s.Name).ToListAsync();
                return View(model);
            }

            var job = new JobOffer
            {
                CompanyId = company.Id,
                Title = model.Title,
                Description = model.Description,
                Responsibilities = model.Responsibilities,
                Requirements = model.Requirements,
                Location = model.Location,
                ContractType = model.ContractType,
                WorkMode = model.WorkMode,
                SalaryMin = model.SalaryMin,
                SalaryMax = model.SalaryMax,
                Currency = model.Currency,
                ExperienceRequired = model.ExperienceRequired,
                ExpirationDate = model.ExpirationDate,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.JobOffers.Add(job);
            await _context.SaveChangesAsync();

            if (model.SelectedSkillIds != null && model.SelectedSkillIds.Any())
            {
                foreach (var skillId in model.SelectedSkillIds)
                {
                    _context.JobOfferSkills.Add(new JobOfferSkill { JobOfferId = job.Id, SkillId = skillId });
                }
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Job offer created and published successfully!";
            return RedirectToAction(nameof(JobOffers));
        }

        // GET: Recruiter/EditJob/5
        [HttpGet]
        public async Task<IActionResult> EditJob(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (company == null) return RedirectToAction("Profile", "Company");

            var job = await _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .FirstOrDefaultAsync(j => j.Id == id && j.CompanyId == company.Id);

            if (job == null) return NotFound();

            var vm = new JobOfferCreateViewModel
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Responsibilities = job.Responsibilities,
                Requirements = job.Requirements,
                Location = job.Location,
                ContractType = job.ContractType,
                WorkMode = job.WorkMode,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                Currency = job.Currency,
                ExperienceRequired = job.ExperienceRequired,
                ExpirationDate = job.ExpirationDate,
                SelectedSkillIds = job.JobOfferSkills.Select(js => js.SkillId).ToList(),
                AvailableSkills = await _context.Skills.OrderBy(s => s.Name).ToListAsync()
            };

            return View("CreateJob", vm);
        }

        // POST: Recruiter/EditJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(JobOfferCreateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (company == null) return RedirectToAction("Profile", "Company");

            var job = await _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .FirstOrDefaultAsync(j => j.Id == model.Id && j.CompanyId == company.Id);

            if (job == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.AvailableSkills = await _context.Skills.OrderBy(s => s.Name).ToListAsync();
                return View(model);
            }

            job.Title = model.Title;
            job.Description = model.Description;
            job.Responsibilities = model.Responsibilities;
            job.Requirements = model.Requirements;
            job.Location = model.Location;
            job.ContractType = model.ContractType;
            job.WorkMode = model.WorkMode;
            job.SalaryMin = model.SalaryMin;
            job.SalaryMax = model.SalaryMax;
            job.Currency = model.Currency;
            job.ExperienceRequired = model.ExperienceRequired;
            job.ExpirationDate = model.ExpirationDate;

            _context.JobOfferSkills.RemoveRange(job.JobOfferSkills);
            if (model.SelectedSkillIds != null && model.SelectedSkillIds.Any())
            {
                foreach (var skillId in model.SelectedSkillIds)
                {
                    _context.JobOfferSkills.Add(new JobOfferSkill { JobOfferId = job.Id, SkillId = skillId });
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Job offer updated successfully!";
            return RedirectToAction(nameof(JobOffers));
        }

        // POST: Recruiter/CloseJob/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseJob(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);

            var job = await _context.JobOffers.FirstOrDefaultAsync(j => j.Id == id && j.CompanyId == company!.Id);
            if (job != null)
            {
                job.IsActive = !job.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = job.IsActive ? "Job activated." : "Job offer closed.";
            }

            return RedirectToAction(nameof(JobOffers));
        }

        // GET: Recruiter/Applications (View applications for company jobs)
        public async Task<IActionResult> Applications(int? jobId)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (company == null) return RedirectToAction("Profile", "Company");

            var query = _context.Applications
                .Include(a => a.Candidate)
                    .ThenInclude(c => c!.User)
                .Include(a => a.Candidate)
                    .ThenInclude(c => c!.CandidateSkills)
                        .ThenInclude(cs => cs.Skill)
                .Include(a => a.JobOffer)
                    .ThenInclude(j => j!.JobOfferSkills)
                        .ThenInclude(js => js.Skill)
                .Include(a => a.Interviews)
                .Where(a => a.JobOffer!.CompanyId == company.Id);

            if (jobId.HasValue)
            {
                query = query.Where(a => a.JobOfferId == jobId.Value);
            }

            var applications = await query.OrderByDescending(a => a.AppliedAt).ToListAsync();

            ViewBag.CompanyJobs = await _context.JobOffers
                .Where(j => j.CompanyId == company.Id)
                .ToListAsync();

            ViewBag.SelectedJobId = jobId;

            return View(applications);
        }

        // POST: Recruiter/UpdateApplicationStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApplicationStatus(int applicationId, ApplicationStatus status)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);

            var application = await _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.JobOffer)
                .FirstOrDefaultAsync(a => a.Id == applicationId && a.JobOffer!.CompanyId == company!.Id);

            if (application != null)
            {
                application.Status = status;
                application.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Notify Candidate
                if (application.Candidate != null)
                {
                    await _notificationService.CreateNotificationAsync(
                        application.Candidate.UserId,
                        $"Application Status Updated: {status}",
                        $"Your application status for '{application.JobOffer?.Title}' has been updated to: {status}.",
                        "Application"
                    );
                }

                TempData["SuccessMessage"] = $"Application status updated to {status}.";
            }

            return RedirectToAction(nameof(Applications));
        }

        // GET: Recruiter/CandidateProfile/5
        public async Task<IActionResult> CandidateProfile(int id, int? jobId = null)
        {
            var candidate = await _context.Candidates
                .Include(c => c.User)
                .Include(c => c.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .Include(c => c.Educations)
                .Include(c => c.Experiences)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null) return NotFound();

            int matchPercentage = 0;
            if (jobId.HasValue)
            {
                var job = await _context.JobOffers
                    .Include(j => j.JobOfferSkills)
                        .ThenInclude(js => js.Skill)
                    .FirstOrDefaultAsync(j => j.Id == jobId.Value);

                if (job != null)
                {
                    matchPercentage = _matchingService.CalculateMatchingPercentage(candidate, job);
                }
            }

            ViewBag.MatchPercentage = matchPercentage;
            ViewBag.JobId = jobId;

            return View(candidate);
        }
    }
}
