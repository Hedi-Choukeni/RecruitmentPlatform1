using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecruitmentPlatform.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Type { get; set; }
    }

    public enum InterviewStatus
    {
        Scheduled,
        Completed,
        Cancelled
    }

    public class Interview
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }
        [ForeignKey("ApplicationId")]
        public virtual Application? Application { get; set; }

        public DateTime InterviewDate { get; set; }
        public string? Location { get; set; }
        public string? MeetingUrl { get; set; }
        public string? Notes { get; set; }

        public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
