using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentPlatform.Data;
using RecruitmentPlatform.Models;
using RecruitmentPlatform.ViewModels;

namespace RecruitmentPlatform.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalCandidates = await _context.Candidates.CountAsync();
            var totalCompanies = await _context.Companies.CountAsync();
            var totalRecruiters = await _context.UserRoles
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur, r })
                .Where(x => x.r.Name == "Recruiter")
                .CountAsync();

            var totalJobs = await _context.JobOffers.CountAsync();
            var activeJobs = await _context.JobOffers.CountAsync(j => j.IsActive);
            var totalApps = await _context.Applications.CountAsync();
            var acceptedApps = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Accepted);

            // Chart data
            var monthlyUserLabels = new List<string>();
            var monthlyUserData = new List<int>();
            var monthlyJobData = new List<int>();
            var monthlyAppData = new List<int>();

            for (int i = 5; i >= 0; i--)
            {
                var monthDate = DateTime.UtcNow.AddMonths(-i);
                monthlyUserLabels.Add(monthDate.ToString("MMM yyyy"));

                monthlyUserData.Add(await _context.Users.CountAsync(u => u.CreatedAt.Month == monthDate.Month && u.CreatedAt.Year == monthDate.Year));
                monthlyJobData.Add(await _context.JobOffers.CountAsync(j => j.CreatedAt.Month == monthDate.Month && j.CreatedAt.Year == monthDate.Year));
                monthlyAppData.Add(await _context.Applications.CountAsync(a => a.AppliedAt.Month == monthDate.Month && a.AppliedAt.Year == monthDate.Year));
            }

            var appsByStatus = new Dictionary<string, int>
            {
                { "Pending", await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Pending) },
                { "Accepted", acceptedApps },
                { "Rejected", await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Rejected) },
                { "Interview", await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Interview) }
            };

            var vm = new AdminDashboardViewModel
            {
                TotalUsers = totalUsers,
                TotalCandidates = totalCandidates,
                TotalRecruiters = totalRecruiters,
                TotalCompanies = totalCompanies,
                TotalJobs = totalJobs,
                ActiveJobs = activeJobs,
                TotalApplications = totalApps,
                AcceptedApplications = acceptedApps,
                MonthlyUserLabels = monthlyUserLabels,
                MonthlyUserData = monthlyUserData,
                MonthlyJobData = monthlyJobData,
                MonthlyApplicationData = monthlyAppData,
                ApplicationsByStatus = appsByStatus
            };

            return View(vm);
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users(string? search, string? role)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(u => u.Email!.ToLower().Contains(s) || u.FirstName.ToLower().Contains(s) || u.LastName.ToLower().Contains(s));
            }

            var usersList = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
            var userRolesList = new List<(ApplicationUser User, string Role)>();

            foreach (var user in usersList)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var mainRole = roles.FirstOrDefault() ?? "Candidate";

                if (string.IsNullOrEmpty(role) || mainRole.Equals(role, StringComparison.OrdinalIgnoreCase))
                {
                    userRolesList.Add((user, mainRole));
                }
            }

            ViewBag.Search = search;
            ViewBag.SelectedRole = role;

            return View(userRolesList);
        }

        // POST: Admin/ToggleUserStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            var currentAdmin = await _userManager.GetUserAsync(User);
            if (currentAdmin != null && currentAdmin.Id == userId)
            {
                TempData["ErrorMessage"] = "You cannot deactivate your own logged-in admin account.";
                return RedirectToAction(nameof(Users));
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"User {(user.IsActive ? "activated" : "deactivated")} successfully.";
            }

            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/DeleteUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var currentAdmin = await _userManager.GetUserAsync(User);
            if (currentAdmin != null && currentAdmin.Id == userId)
            {
                TempData["ErrorMessage"] = "You cannot delete your own logged-in admin account.";
                return RedirectToAction(nameof(Users));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
                TempData["SuccessMessage"] = "User deleted successfully.";
            }

            return RedirectToAction(nameof(Users));
        }

        // GET: Admin/Jobs
        public async Task<IActionResult> Jobs(string? search, bool? activeOnly)
        {
            var query = _context.JobOffers
                .Include(j => j.Company)
                .Include(j => j.Applications)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(j => j.Title.ToLower().Contains(s) || j.Company!.CompanyName.ToLower().Contains(s));
            }

            if (activeOnly.HasValue && activeOnly.Value)
            {
                query = query.Where(j => j.IsActive);
            }

            var jobs = await query.OrderByDescending(j => j.CreatedAt).ToListAsync();

            ViewBag.Search = search;
            ViewBag.ActiveOnly = activeOnly;

            return View(jobs);
        }

        // POST: Admin/ToggleJobStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleJobStatus(int jobId)
        {
            var job = await _context.JobOffers.FirstOrDefaultAsync(j => j.Id == jobId);
            if (job != null)
            {
                job.IsActive = !job.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Job offer {(job.IsActive ? "activated" : "disabled")}.";
            }
            return RedirectToAction(nameof(Jobs));
        }

        // POST: Admin/DeleteJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteJob(int jobId)
        {
            var job = await _context.JobOffers.FirstOrDefaultAsync(j => j.Id == jobId);
            if (job != null)
            {
                _context.JobOffers.Remove(job);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Job offer deleted by Admin.";
            }
            return RedirectToAction(nameof(Jobs));
        }

        // GET: Admin/Companies
        public async Task<IActionResult> Companies()
        {
            var companies = await _context.Companies
                .Include(c => c.User)
                .Include(c => c.JobOffers)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(companies);
        }

        // POST: Admin/ToggleCompanyVerify
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCompanyVerify(int companyId)
        {
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
            if (company != null)
            {
                company.IsVerified = !company.IsVerified;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Company {(company.IsVerified ? "verified" : "unverified")}.";
            }
            return RedirectToAction(nameof(Companies));
        }
    }
}
