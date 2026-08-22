using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentPlatform.Data;
using RecruitmentPlatform.Models;
using RecruitmentPlatform.Services.Interfaces;
using RecruitmentPlatform.ViewModels;

namespace RecruitmentPlatform.Controllers
{
    public class JobOfferController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMatchingService _matchingService;
        private readonly UserManager<ApplicationUser> _userManager;

        public JobOfferController(
            ApplicationDbContext context,
            IMatchingService matchingService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _matchingService = matchingService;
            _userManager = userManager;
        }

        // GET: /JobOffer
        public async Task<IActionResult> Index(JobSearchViewModel searchModel)
        {
            var query = _context.JobOffers
                .Include(j => j.Company)
                .Include(j => j.JobOfferSkills)
                    .ThenInclude(js => js.Skill)
                .Where(j => j.IsActive && (j.ExpirationDate == null || j.ExpirationDate > DateTime.UtcNow));

            // Filtering logic
            if (!string.IsNullOrWhiteSpace(searchModel.Keyword))
            {
                var term = searchModel.Keyword.Trim().ToLower();
                query = query.Where(j => j.Title.ToLower().Contains(term) ||
                                         j.Description.ToLower().Contains(term) ||
                                         j.Company!.CompanyName.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(searchModel.Location))
            {
                query = query.Where(j => j.Location.ToLower().Contains(searchModel.Location.Trim().ToLower()));
            }

            if (searchModel.ContractType.HasValue)
            {
                query = query.Where(j => j.ContractType == searchModel.ContractType.Value);
            }

            if (searchModel.WorkMode.HasValue)
            {
                query = query.Where(j => j.WorkMode == searchModel.WorkMode.Value);
            }

            if (searchModel.MinSalary.HasValue)
            {
                query = query.Where(j => j.SalaryMin >= searchModel.MinSalary.Value || j.SalaryMax >= searchModel.MinSalary.Value);
            }

            if (searchModel.MaxExperience.HasValue)
            {
                query = query.Where(j => j.ExperienceRequired <= searchModel.MaxExperience.Value);
            }

            if (searchModel.SkillIds != null && searchModel.SkillIds.Any())
            {
                query = query.Where(j => j.JobOfferSkills.Any(js => searchModel.SkillIds.Contains(js.SkillId)));
            }

            int totalCount = await query.CountAsync();
            int pageSize = searchModel.PageSize > 0 ? searchModel.PageSize : 9;
            int page = searchModel.Page > 0 ? searchModel.Page : 1;

            var jobs = await query
                .OrderByDescending(j => j.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Check logged in candidate skills & favorites/applications
            Candidate? currentCandidate = null;
            List<int> candidateFavoriteJobIds = new List<int>();
            List<int> candidateAppliedJobIds = new List<int>();

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    currentCandidate = await _context.Candidates
                        .Include(c => c.CandidateSkills)
                            .ThenInclude(cs => cs.Skill)
                        .FirstOrDefaultAsync(c => c.UserId == user.Id);

                    if (currentCandidate != null)
                    {
                        candidateFavoriteJobIds = await _context.FavoriteJobs
                            .Where(f => f.CandidateId == currentCandidate.Id)
                            .Select(f => f.JobOfferId)
                            .ToListAsync();

                        candidateAppliedJobIds = await _context.Applications
                            .Where(a => a.CandidateId == currentCandidate.Id)
                            .Select(a => a.JobOfferId)
                            .ToListAsync();
                    }
                }
            }

            searchModel.TotalCount = totalCount;
            searchModel.Page = page;
            searchModel.PageSize = pageSize;
            searchModel.AvailableSkills = await _context.Skills.OrderBy(s => s.Name).ToListAsync();

            searchModel.Jobs = jobs.Select(j => new JobOfferItemViewModel
            {
                Id = j.Id,
                Title = j.Title,
                CompanyName = j.Company?.CompanyName ?? "Unknown Company",
                CompanyLogo = j.Company?.LogoPath,
                Location = j.Location,
                ContractType = j.ContractType,
                WorkMode = j.WorkMode,
                SalaryMin = j.SalaryMin,
                SalaryMax = j.SalaryMax,
                Currency = j.Currency,
                ExperienceRequired = j.ExperienceRequired,
                CreatedAt = j.CreatedAt,
                Skills = j.JobOfferSkills.Select(js => js.Skill?.Name ?? "").Where(s => !string.IsNullOrEmpty(s)).ToList(),
                MatchPercentage = currentCandidate != null ? _matchingService.CalculateMatchingPercentage(currentCandidate, j) : 0,
                IsFavorite = candidateFavoriteJobIds.Contains(j.Id),
                HasApplied = candidateAppliedJobIds.Contains(j.Id)
            }).ToList();

            return View(searchModel);
        }

        // GET: /JobOffer/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.JobOffers
                .Include(j => j.Company)
                .Include(j => j.JobOfferSkills)
                    .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
            {
                return NotFound();
            }

            Candidate? currentCandidate = null;
            bool isFavorite = false;
            bool hasApplied = false;
            ApplicationStatus? appStatus = null;

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    currentCandidate = await _context.Candidates
                        .Include(c => c.CandidateSkills)
                            .ThenInclude(cs => cs.Skill)
                        .FirstOrDefaultAsync(c => c.UserId == user.Id);

                    if (currentCandidate != null)
                    {
                        isFavorite = await _context.FavoriteJobs.AnyAsync(f => f.CandidateId == currentCandidate.Id && f.JobOfferId == job.Id);
                        var app = await _context.Applications.FirstOrDefaultAsync(a => a.CandidateId == currentCandidate.Id && a.JobOfferId == job.Id);
                        if (app != null)
                        {
                            hasApplied = true;
                            appStatus = app.Status;
                        }
                    }
                }
            }

            var vm = new JobDetailViewModel
            {
                JobOffer = job,
                MatchPercentage = currentCandidate != null ? _matchingService.CalculateMatchingPercentage(currentCandidate, job) : 0,
                IsFavorite = isFavorite,
                HasApplied = hasApplied,
                ApplicationStatus = appStatus
            };

            return View(vm);
        }
    }
}
