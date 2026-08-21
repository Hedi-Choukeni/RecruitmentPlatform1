using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentPlatform.Data;
using RecruitmentPlatform.Models;
using RecruitmentPlatform.Services.Interfaces;

namespace RecruitmentPlatform.Controllers
{
    [Authorize(Roles = "Recruiter,Admin")]
    public class InterviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notificationService;

        public InterviewController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            INotificationService notificationService)
        {
            _context = context;
            _userManager = userManager;
            _notificationService = notificationService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Schedule(int applicationId, DateTime interviewDate, string? location, string? meetingUrl, string? notes)
        {
            var application = await _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.JobOffer)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application == null) return NotFound();

            var interview = new Interview
            {
                ApplicationId = applicationId,
                InterviewDate = interviewDate,
                Location = location,
                MeetingUrl = meetingUrl,
                Notes = notes,
                Status = InterviewStatus.Scheduled,
                CreatedAt = DateTime.UtcNow
            };

            _context.Interviews.Add(interview);

            // Change application status to Interview
            application.Status = ApplicationStatus.Interview;
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Notify Candidate
            if (application.Candidate != null)
            {
                await _notificationService.CreateNotificationAsync(
                    application.Candidate.UserId,
                    "Interview Scheduled",
                    $"An interview for '{application.JobOffer?.Title}' has been scheduled for {interviewDate:MMM dd, yyyy HH:mm}.",
                    "Interview"
                );
            }

            TempData["SuccessMessage"] = "Interview scheduled successfully and candidate notified!";
            return RedirectToAction("Applications", "Recruiter");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int interviewId, InterviewStatus status)
        {
            var interview = await _context.Interviews
                .Include(i => i.Application)
                    .ThenInclude(a => a!.Candidate)
                .FirstOrDefaultAsync(i => i.Id == interviewId);

            if (interview != null)
            {
                interview.Status = status;
                await _context.SaveChangesAsync();

                if (status == InterviewStatus.Cancelled && interview.Application?.Candidate != null)
                {
                    await _notificationService.CreateNotificationAsync(
                        interview.Application.Candidate.UserId,
                        "Interview Cancelled",
                        "Your scheduled interview has been cancelled.",
                        "Interview"
                    );
                }

                TempData["SuccessMessage"] = $"Interview status set to {status}.";
            }

            return RedirectToAction("Applications", "Recruiter");
        }
    }
}
