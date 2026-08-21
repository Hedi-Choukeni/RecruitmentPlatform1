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
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;

        public CompanyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IFileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (company == null)
            {
                company = new Company
                {
                    UserId = user.Id,
                    CompanyName = $"{user.FirstName}'s Company",
                    Email = user.Email
                };
                _context.Companies.Add(company);
                await _context.SaveChangesAsync();
            }

            var vm = new CompanyProfileViewModel
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                Description = company.Description,
                Industry = company.Industry,
                Website = company.Website,
                Email = company.Email,
                Phone = company.Phone,
                Address = company.Address,
                City = company.City,
                Country = company.Country,
                ExistingLogoPath = company.LogoPath,
                IsVerified = company.IsVerified
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(CompanyProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (company == null) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            company.CompanyName = model.CompanyName;
            company.Description = model.Description;
            company.Industry = model.Industry;
            company.Website = model.Website;
            company.Email = model.Email;
            company.Phone = model.Phone;
            company.Address = model.Address;
            company.City = model.City;
            company.Country = model.Country;

            if (model.LogoFile != null)
            {
                try
                {
                    var uploadedLogo = await _fileService.UploadFileAsync(
                        model.LogoFile,
                        "companies",
                        new[] { ".jpg", ".jpeg", ".png", ".webp" }
                    );
                    if (uploadedLogo != null) company.LogoPath = uploadedLogo;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(model);
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Company profile updated successfully!";
            return RedirectToAction(nameof(Profile));
        }
    }
}
