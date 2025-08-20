using Server.Models;

namespace Server.DTOs
{
    public record PackageListItemDto(
        Guid Id,
        string TrackingNumber,
        string SenderName,
        string RecipientName,
        PackageStatus Status,
        DateTimeOffset CreatedAt
    );

    public record StatusHistoryDto(PackageStatus Status, DateTimeOffset Timestamp);

    public class PackageDetailsDto
    {
        public Guid Id { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public string SenderPhone { get; set; } = string.Empty;
        public string RecipientName { get; set; } = string.Empty;
        public string RecipientAddress { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
        public PackageStatus Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public List<StatusHistoryDto> History { get; set; } = new();
        public List<String> AllowedTransitions { get; set; } = new();
    }

    public class CreatePackageRequest
    {
        public string SenderName { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public string SenderPhone { get; set; } = string.Empty;
        public string RecipientName { get; set; } = string.Empty;
        public string RecipientAddress { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
    }

    public record CreatePackageResponse(Guid Id, string TrackingNumber);

    public record UpdateStatusRequest(PackageStatus NewStatus);
}