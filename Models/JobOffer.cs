using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecruitmentPlatform.Models
{
    public enum ContractType
    {
        FullTime,
        PartTime,
        Internship,
        Freelance,
        Temporary
    }

    public enum WorkMode
    {
        OnSite,
        Remote,
        Hybrid
    }

    public enum Currency
    {
        USD,
        TND
    }

    public class JobOffer
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        [ForeignKey("CompanyId")]
        public virtual Company? Company { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? Requirements { get; set; }
        public string? Responsibilities { get; set; }
        public string Location { get; set; } = string.Empty;

        public ContractType ContractType { get; set; } = ContractType.FullTime;
        public WorkMode WorkMode { get; set; } = WorkMode.OnSite;

        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public Currency Currency { get; set; } = Currency.USD;
        public int ExperienceRequired { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpirationDate { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
        public virtual ICollection<FavoriteJob> FavoriteJobs { get; set; } = new List<FavoriteJob>();
    }
}
