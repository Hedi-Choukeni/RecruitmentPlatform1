using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecruitmentPlatform.Models
{
    public class Skill
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
        public virtual ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
    }

    public class CandidateSkill
    {
        public int CandidateId { get; set; }
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        public int SkillId { get; set; }
        [ForeignKey("SkillId")]
        public virtual Skill? Skill { get; set; }
    }

    public class JobOfferSkill
    {
        public int JobOfferId { get; set; }
        [ForeignKey("JobOfferId")]
        public virtual JobOffer? JobOffer { get; set; }

        public int SkillId { get; set; }
        [ForeignKey("SkillId")]
        public virtual Skill? Skill { get; set; }
    }
}
