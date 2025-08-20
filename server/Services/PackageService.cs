using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.DTOs;
using Server.Models;

namespace Server.Services
{
    public interface IPackageService
    {
        Task<(IEnumerable<PackageListItemDto> items, int total)> GetListAsync(string? trackingFilter, PackageStatus? status);
        Task<PackageDetailsDto?> GetDetailsAsync(Guid id);
        Task<CreatePackageResponse> CreateAsync(CreatePackageRequest request);
        Task<bool> UpdateStatusAsync(Guid id, PackageStatus newStatus);
        List<PackageStatus> GetAllowedTransitions(PackageStatus current);
    }

    public class PackageService : IPackageService
    {
        private readonly AppDbContext _db;
        public PackageService(AppDbContext db) => _db = db;

        public async Task<(IEnumerable<PackageListItemDto> items, int total)> GetListAsync(string? trackingFilter, PackageStatus? status)
        {
            var query = _db.Packages.AsQueryable();
            if (!string.IsNullOrWhiteSpace(trackingFilter))
            {
                query = query.Where(p => p.TrackingNumber.Contains(trackingFilter));
            }
            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status);
            }

            var total = await query.CountAsync();
            var list = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PackageListItemDto(p.Id, p.TrackingNumber, p.SenderName, p.RecipientName, p.Status, p.CreatedAt))
                .ToListAsync();

            return (list, total);
        }

        public async Task<PackageDetailsDto?> GetDetailsAsync(Guid id)
        {
            var p = await _db.Packages.Include(p => p.History).FirstOrDefaultAsync(p => p.Id == id);
            if (p is null) return null;

            var dto = new PackageDetailsDto
            {
                Id = p.Id,
                TrackingNumber = p.TrackingNumber,
                SenderName = p.SenderName,
                SenderAddress = p.SenderAddress,
                SenderPhone = p.SenderPhone,
                RecipientName = p.RecipientName,
                RecipientAddress = p.RecipientAddress,
                RecipientPhone = p.RecipientPhone,
                Status = p.Status,
                CreatedAt = p.CreatedAt,
                History = p.History
                    .OrderBy(h => h.Timestamp)
                    .Select(h => new StatusHistoryDto(h.Status, h.Timestamp))
                    .ToList(),
                AllowedTransitions = GetAllowedTransitions(p.Status).Select(x => x.ToString()).ToList()
            };
            return dto;
        }

        public async Task<CreatePackageResponse> CreateAsync(CreatePackageRequest request)
        {
            var p = new Package
            {
                SenderName = request.SenderName,
                SenderAddress = request.SenderAddress,
                SenderPhone = request.SenderPhone,
                RecipientName = request.RecipientName,
                RecipientAddress = request.RecipientAddress,
                RecipientPhone = request.RecipientPhone,
                TrackingNumber = TrackingNumberGenerator.Generate(),
                Status = PackageStatus.Created,
                CreatedAt = DateTimeOffset.UtcNow
            };
            p.History.Add(new StatusHistory { Status = PackageStatus.Created, Timestamp = DateTimeOffset.UtcNow });
            _db.Packages.Add(p);
            await _db.SaveChangesAsync();
            return new CreatePackageResponse(p.Id, p.TrackingNumber);
        }

        public async Task<bool> UpdateStatusAsync(Guid id, PackageStatus newStatus)
        {
            var p = await _db.Packages.Include(p => p.History).FirstOrDefaultAsync(p => p.Id == id);
            if (p is null) return false;

            var allowed = GetAllowedTransitions(p.Status);
            if (!allowed.Contains(newStatus)) return false;

            p.Status = newStatus;
            p.History.Add(new StatusHistory { Status = newStatus, Timestamp = DateTimeOffset.UtcNow });
            await _db.SaveChangesAsync();
            return true;
        }

        public List<PackageStatus> GetAllowedTransitions(PackageStatus current)
        {
            return current switch
            {
                PackageStatus.Created => new() { PackageStatus.Sent, PackageStatus.Canceled },
                PackageStatus.Sent => new() { PackageStatus.Accepted, PackageStatus.Returned, PackageStatus.Canceled },
                PackageStatus.Returned => new() { PackageStatus.Sent, PackageStatus.Canceled },
                PackageStatus.Accepted => new(),
                PackageStatus.Canceled => new(),
                _ => new()
            };
        }
    }
}