using RecruitmentPlatform.Models;
using RecruitmentPlatform.Services.Interfaces;

namespace RecruitmentPlatform.Services.Implementations
{
    public class MatchingService : IMatchingService
    {
        public int CalculateMatchingPercentage(IEnumerable<Skill> candidateSkills, IEnumerable<Skill> jobSkills)
        {
            if (jobSkills == null || !jobSkills.Any()) return 100; // If job asks no specific skills
            if (candidateSkills == null || !candidateSkills.Any()) return 0;

            var jobSkillIds = jobSkills.Select(s => s.Id).ToHashSet();
            var candidateSkillIds = candidateSkills.Select(s => s.Id).ToHashSet();

            int matches = jobSkillIds.Count(id => candidateSkillIds.Contains(id));
            double percentage = ((double)matches / jobSkillIds.Count) * 100;

            return (int)Math.Round(percentage);
        }

        public int CalculateMatchingPercentage(Candidate candidate, JobOffer jobOffer)
        {
            if (candidate == null || jobOffer == null) return 0;

            var candidateSkills = candidate.CandidateSkills?.Select(cs => cs.Skill!).Where(s => s != null) ?? Enumerable.Empty<Skill>();
            var jobSkills = jobOffer.JobOfferSkills?.Select(js => js.Skill!).Where(s => s != null) ?? Enumerable.Empty<Skill>();

            return CalculateMatchingPercentage(candidateSkills, jobSkills);
        }
    }
}
