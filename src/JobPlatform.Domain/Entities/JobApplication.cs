using JobPlatform.Domain.Enums;

namespace JobPlatform.Domain.Entities;

public class JobApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid JobOfferId { get; set; }
    public JobOffer JobOffer { get; set; } = null!;

    public Guid StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

    public DateTimeOffset SubmittedAt { get; set; } = DateTimeOffset.UtcNow;

    // Optionnel : lettre de motivation
    public string? CoverLetter { get; set; }
}