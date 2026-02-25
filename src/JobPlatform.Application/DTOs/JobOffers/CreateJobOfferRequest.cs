namespace JobPlatform.Application.DTOs.JobOffers;

public class CreateJobOfferRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
}