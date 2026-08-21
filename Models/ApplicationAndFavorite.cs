using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecruitmentPlatform.Models
{
    public enum ApplicationStatus
    {
        Pending,
        Accepted,
        Rejected,
        Interview,
        Cancelled
    }

    public class Application
    {
        public int Id { get; set; }

        public int JobOfferId { get; set; }
        [ForeignKey("JobOfferId")]
        public virtual JobOffer? JobOffer { get; set; }

        public int CandidateId { get; set; }
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        public string? CoverLetter { get; set; }
        public string? CVFilePath { get; set; }

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();
    }

    public class FavoriteJob
    {
        public int Id { get; set; }

        public int CandidateId { get; set; }
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        public int JobOfferId { get; set; }
        [ForeignKey("JobOfferId")]
        public virtual JobOffer? JobOffer { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
