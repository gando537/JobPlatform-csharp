using JobPlatform.Application.DTOs.JobOffers;

namespace JobPlatform.Application.Abstractions;

public interface IJobOfferService
{
    Task<JobOfferResponse> CreateAsync(CreateJobOfferRequest request, CancellationToken ct);
    Task<List<JobOfferResponse>> GetAllAsync(CancellationToken ct);
    Task<JobOfferResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<bool> UpdateAsync(Guid id, UpdateJobOfferRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}