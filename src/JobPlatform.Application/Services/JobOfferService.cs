using JobPlatform.Application.Abstractions;
using JobPlatform.Application.DTOs.JobOffers;
using JobPlatform.Domain.Entities;

namespace JobPlatform.Application.Services;

public class JobOfferService : IJobOfferService
{
    private readonly IJobOfferRepository _repo;

    public JobOfferService(IJobOfferRepository repo) => _repo = repo;
    

    public async Task<JobOfferResponse> CreateAsync(CreateJobOfferRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required.");

        var offer = new JobOffer
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            Location = request.Location
        };

        var created = await _repo.AddAsync(offer, ct);
        return ToResponse(created);
    }

    public async Task<List<JobOfferResponse>> GetAllAsync(CancellationToken ct)
    {
        var offers = await _repo.GetAllAsync(ct);
        return offers.Select(ToResponse).ToList();
    }

    public async Task<JobOfferResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var offer = await _repo.GetByIdAsync(id, ct);
        return offer is null ? null : ToResponse(offer);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateJobOfferRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required.");

        var offer = await _repo.GetByIdAsync(id, ct);
        if (offer is null) return false;

        offer.Title = request.Title.Trim();
        offer.Description = request.Description;
        offer.Location = request.Location;

        await _repo.UpdateAsync(offer, ct);
        return true;
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        => _repo.DeleteAsync(id, ct);

    private static JobOfferResponse ToResponse(JobOffer offer) => new()
    {
        Id = offer.Id,
        Title = offer.Title,
        Description = offer.Description,
        Location = offer.Location
    };
}