using RecruitmentPlatform.Models;

namespace RecruitmentPlatform.Services.Interfaces
{
    public interface IMatchingService
    {
        int CalculateMatchingPercentage(IEnumerable<Skill> candidateSkills, IEnumerable<Skill> jobSkills);
        int CalculateMatchingPercentage(Candidate candidate, JobOffer jobOffer);
    }
}
