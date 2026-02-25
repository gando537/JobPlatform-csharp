namespace JobPlatform.Domain.Entities;

public class JobOffer
{  
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    // Compétences requises (version simple)
    public string RequiredSkillsCsv { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? Deadline { get; set; }

    public List<JobApplication> Applications { get; set; } = new();
}