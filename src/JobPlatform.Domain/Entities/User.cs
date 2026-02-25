namespace JobPlatform.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();  
    
    public string Email { get; set; } = string.Empty;
    
    public string DisplayName { get; set; } = string.Empty;
    
    public StudentProfile? StudentProfile { get; set; }
}