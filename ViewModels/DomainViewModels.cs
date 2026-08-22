using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using RecruitmentPlatform.Models;

namespace RecruitmentPlatform.ViewModels
{
    public class CandidateProfileViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? ExistingProfilePicture { get; set; }
        public IFormFile? ProfilePictureFile { get; set; }

        public string? ProfessionalTitle { get; set; }
        public string? Biography { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public int YearsOfExperience { get; set; }
        public string? ExistingCVFilePath { get; set; }
        public IFormFile? CVFile { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GitHubUrl { get; set; }

        public int ProfileCompletionPercentage { get; set; }

        public List<Skill> SelectedSkills { get; set; } = new List<Skill>();
        public List<int> SelectedSkillIds { get; set; } = new List<int>();
        public List<Skill> AvailableSkills { get; set; } = new List<Skill>();

        public List<Education> Educations { get; set; } = new List<Education>();
        public List<Experience> Experiences { get; set; } = new List<Experience>();
    }

    public class CompanyProfileViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Industry { get; set; }
        public string? Website { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ExistingLogoPath { get; set; }
        public IFormFile? LogoFile { get; set; }
        public bool IsVerified { get; set; }
    }

    public class JobOfferCreateViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        public string? Requirements { get; set; }
        public string? Responsibilities { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; } = string.Empty;

        [Required]
        public ContractType ContractType { get; set; } = ContractType.FullTime;

        [Required]
        public WorkMode WorkMode { get; set; } = WorkMode.OnSite;

        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public Currency Currency { get; set; } = Currency.USD;
        public int ExperienceRequired { get; set; } = 0;

        public DateTime? ExpirationDate { get; set; }

        public List<int> SelectedSkillIds { get; set; } = new List<int>();
        public List<Skill> AvailableSkills { get; set; } = new List<Skill>();
    }

    public class JobSearchViewModel
    {
        public string? Keyword { get; set; }
        public string? Location { get; set; }
        public ContractType? ContractType { get; set; }
        public WorkMode? WorkMode { get; set; }
        public decimal? MinSalary { get; set; }
        public int? MaxExperience { get; set; }
        public List<int>? SkillIds { get; set; }

        public List<JobOfferItemViewModel> Jobs { get; set; } = new List<JobOfferItemViewModel>();
        public List<Skill> AvailableSkills { get; set; } = new List<Skill>();
        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;
    }

    public class JobOfferItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyLogo { get; set; }
        public string Location { get; set; } = string.Empty;
        public ContractType ContractType { get; set; }
        public WorkMode WorkMode { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public Currency Currency { get; set; } = Currency.USD;
        public int ExperienceRequired { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
        public int MatchPercentage { get; set; }
        public bool IsFavorite { get; set; }
        public bool HasApplied { get; set; }
    }

    public class JobDetailViewModel
    {
        public JobOffer JobOffer { get; set; } = null!;
        public int MatchPercentage { get; set; }
        public bool IsFavorite { get; set; }
        public bool HasApplied { get; set; }
        public ApplicationStatus? ApplicationStatus { get; set; }
    }

    public class ApplicationCreateViewModel
    {
        public int JobOfferId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string? ExistingCVFilePath { get; set; }
        public IFormFile? NewCVFile { get; set; }
        public string? CoverLetter { get; set; }
    }

    public class CandidateDashboardViewModel
    {
        public string CandidateName { get; set; } = string.Empty;
        public int ProfileCompletionPercentage { get; set; }
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public int AcceptedApplications { get; set; }
        public int RejectedApplications { get; set; }
        public int FavoriteJobsCount { get; set; }
        public List<Interview> UpcomingInterviews { get; set; } = new List<Interview>();
        public List<Notification> RecentNotifications { get; set; } = new List<Notification>();
        public List<Application> RecentApplications { get; set; } = new List<Application>();
    }

    public class RecruiterDashboardViewModel
    {
        public string CompanyName { get; set; } = string.Empty;
        public int TotalJobOffers { get; set; }
        public int ActiveJobs { get; set; }
        public int ClosedJobs { get; set; }
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public int AcceptedCandidates { get; set; }
        public int RejectedCandidates { get; set; }
        public List<Interview> UpcomingInterviews { get; set; } = new List<Interview>();

        // Chart Data
        public List<string> MonthlyChartLabels { get; set; } = new List<string>();
        public List<int> MonthlyChartData { get; set; } = new List<int>();
        public Dictionary<string, int> ApplicationsByStatus { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> JobsByContractType { get; set; } = new Dictionary<string, int>();
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalCandidates { get; set; }
        public int TotalRecruiters { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalApplications { get; set; }
        public int AcceptedApplications { get; set; }

        public List<string> MonthlyUserLabels { get; set; } = new List<string>();
        public List<int> MonthlyUserData { get; set; } = new List<int>();
        public List<int> MonthlyJobData { get; set; } = new List<int>();
        public List<int> MonthlyApplicationData { get; set; } = new List<int>();
        public Dictionary<string, int> ApplicationsByStatus { get; set; } = new Dictionary<string, int>();
    }
}
