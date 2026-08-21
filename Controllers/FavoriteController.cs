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
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FavoriteController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int jobId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false, message = "Not authenticated" });

            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (candidate == null) return Json(new { success = false, message = "Candidate profile missing" });

            var existingFav = await _context.FavoriteJobs.FirstOrDefaultAsync(f => f.CandidateId == candidate.Id && f.JobOfferId == jobId);
            bool isFavoriteNow = false;

            if (existingFav != null)
            {
                _context.FavoriteJobs.Remove(existingFav);
                isFavoriteNow = false;
            }
            else
            {
                var fav = new FavoriteJob
                {
                    CandidateId = candidate.Id,
                    JobOfferId = jobId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.FavoriteJobs.Add(fav);
                isFavoriteNow = true;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, isFavorite = isFavoriteNow });
        }
    }
}
