using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecruitmentPlatform.Models;

namespace RecruitmentPlatform.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Candidate> Candidates { get; set; } = null!;
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<JobOffer> JobOffers { get; set; } = null!;
        public DbSet<Skill> Skills { get; set; } = null!;
        public DbSet<CandidateSkill> CandidateSkills { get; set; } = null!;
        public DbSet<JobOfferSkill> JobOfferSkills { get; set; } = null!;
        public DbSet<Education> Educations { get; set; } = null!;
        public DbSet<Experience> Experiences { get; set; } = null!;
        public DbSet<Application> Applications { get; set; } = null!;
        public DbSet<FavoriteJob> FavoriteJobs { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<Interview> Interviews { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Composite Key for CandidateSkill
            builder.Entity<CandidateSkill>()
                .HasKey(cs => new { cs.CandidateId, cs.SkillId });

            builder.Entity<CandidateSkill>()
                .HasOne(cs => cs.Candidate)
                .WithMany(c => c.CandidateSkills)
                .HasForeignKey(cs => cs.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CandidateSkill>()
                .HasOne(cs => cs.Skill)
                .WithMany(s => s.CandidateSkills)
                .HasForeignKey(cs => cs.SkillId)
                .OnDelete(DeleteBehavior.Cascade);

            // Composite Key for JobOfferSkill
            builder.Entity<JobOfferSkill>()
                .HasKey(js => new { js.JobOfferId, js.SkillId });

            builder.Entity<JobOfferSkill>()
                .HasOne(js => js.JobOffer)
                .WithMany(j => j.JobOfferSkills)
                .HasForeignKey(js => js.JobOfferId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JobOfferSkill>()
                .HasOne(js => js.Skill)
                .WithMany(s => s.JobOfferSkills)
                .HasForeignKey(js => js.SkillId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint for Application (Candidate cannot apply twice to same Job)
            builder.Entity<Application>()
                .HasIndex(a => new { a.CandidateId, a.JobOfferId })
                .IsUnique();

            builder.Entity<Application>()
                .HasOne(a => a.JobOffer)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobOfferId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Application>()
                .HasOne(a => a.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint for FavoriteJob
            builder.Entity<FavoriteJob>()
                .HasIndex(fj => new { fj.CandidateId, fj.JobOfferId })
                .IsUnique();

            builder.Entity<FavoriteJob>()
                .HasOne(fj => fj.JobOffer)
                .WithMany(j => j.FavoriteJobs)
                .HasForeignKey(fj => fj.JobOfferId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<FavoriteJob>()
                .HasOne(fj => fj.Candidate)
                .WithMany(c => c.FavoriteJobs)
                .HasForeignKey(fj => fj.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationships to ApplicationUser
            builder.Entity<Candidate>()
                .HasOne(c => c.User)
                .WithOne(u => u.Candidate)
                .HasForeignKey<Candidate>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Company>()
                .HasOne(c => c.User)
                .WithOne(u => u.Company)
                .HasForeignKey<Company>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Precision for salary fields
            builder.Entity<JobOffer>()
                .Property(j => j.SalaryMin)
                .HasPrecision(18, 2);

            builder.Entity<JobOffer>()
                .Property(j => j.SalaryMax)
                .HasPrecision(18, 2);
        }
    }
}
