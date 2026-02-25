namespace JobPlatform.Application.DTOs.JobOffers;

public class JobOfferResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
}