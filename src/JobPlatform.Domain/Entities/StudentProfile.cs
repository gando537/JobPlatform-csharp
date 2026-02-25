namespace JobPlatform.Domain.Entities;

public class StudentProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; } 
    
    public User User { get; set; } = null!;
    
    public string EducationLevel { get; set; } = string.Empty;
    
    public string SkillsCsv { get; set; } = string.Empty;
}