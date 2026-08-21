using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentPlatform.Data;
using RecruitmentPlatform.Models;
using RecruitmentPlatform.Services.Interfaces;
using RecruitmentPlatform.ViewModels;

namespace RecruitmentPlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMatchingService _matchingService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ApplicationDbContext context,
            IMatchingService matchingService,
            UserManager<ApplicationUser> userManager,
            ILogger<HomeController> logger)
        {
            _context = context;
            _matchingService = matchingService;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var latestJobs = await _context.JobOffers
                .Include(j => j.Company)
                .Include(j => j.JobOfferSkills)
                    .ThenInclude(js => js.Skill)
                .Where(j => j.IsActive && (j.ExpirationDate == null || j.ExpirationDate > DateTime.UtcNow))
                .OrderByDescending(j => j.CreatedAt)
                .Take(6)
                .ToListAsync();

            var featuredCompanies = await _context.Companies
                .Include(c => c.JobOffers)
                .Where(c => c.IsVerified)
                .Take(4)
                .ToListAsync();

            ViewBag.TotalJobs = await _context.JobOffers.CountAsync(j => j.IsActive);
            ViewBag.TotalCompanies = await _context.Companies.CountAsync();
            ViewBag.TotalCandidates = await _context.Candidates.CountAsync();
            ViewBag.TotalApplications = await _context.Applications.CountAsync();

            return View(latestJobs);
        }


        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string name, string email, string message)
        {
            TempData["SuccessMessage"] = "Thank you for reaching out! Our support team will get back to you shortly.";
            return RedirectToAction(nameof(Contact));
        }

        public async Task<IActionResult> Companies()
        {
            var companies = await _context.Companies
                .Include(c => c.JobOffers)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(companies);
        }

        public async Task<IActionResult> CompanyDetails(int id)
        {
            var company = await _context.Companies
                .Include(c => c.JobOffers.Where(j => j.IsActive))
                    .ThenInclude(j => j.JobOfferSkills)
                        .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        [Route("Home/Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            if (statusCode.HasValue)
            {
                ViewBag.StatusCode = statusCode.Value;
                if (statusCode.Value == 404)
                {
                    ViewBag.ErrorMessage = "The page or job offer you were looking for could not be found.";
                }
                else if (statusCode.Value == 403)
                {
                    ViewBag.ErrorMessage = "You do not have permission to access this page or resource.";
                }
                else
                {
                    ViewBag.ErrorMessage = "An unexpected server error occurred. Our technical team has been notified.";
                }
            }

            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (exceptionFeature != null)
            {
                _logger.LogError(exceptionFeature.Error, "Unhandled exception occurred at path: {Path}", exceptionFeature.Path);
            }

            return View();
        }
    }
}
