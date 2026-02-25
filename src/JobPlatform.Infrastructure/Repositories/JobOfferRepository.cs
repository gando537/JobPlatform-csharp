using JobPlatform.Application.Abstractions;
using JobPlatform.Domain.Entities;
using JobPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JobPlatform.Infrastructure.Repositories;

public class JobOfferRepository : IJobOfferRepository
{
    private readonly AppDbContext _db;

    public JobOfferRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<JobOffer> AddAsync(JobOffer offer, CancellationToken ct)
    {
        _db.JobOffers.Add(offer);
        await _db.SaveChangesAsync(ct);
        return offer;
    }

    public Task<List<JobOffer>> GetAllAsync(CancellationToken ct)
        => _db.JobOffers.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public Task<JobOffer?> GetByIdAsync(Guid id, CancellationToken ct)
        => _db.JobOffers.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task UpdateAsync(JobOffer offer, CancellationToken ct)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var offer = await _db.JobOffers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (offer is null) return false;

        _db.JobOffers.Remove(offer);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}