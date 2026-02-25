using JobPlatform.Domain.Entities;

namespace JobPlatform.Application.Abstractions;

public interface IJobOfferRepository
{
    Task<JobOffer> AddAsync(JobOffer jobOffer, CancellationToken ct);
    Task<List<JobOffer>> GetAllAsync(CancellationToken ct);
    Task<JobOffer?> GetByIdAsync(Guid id, CancellationToken ct);
    Task UpdateAsync(JobOffer offer, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}