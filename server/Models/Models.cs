namespace Server.Models
{
    public enum PackageStatus
    {
        Created,
        Sent,
        Returned,
        Accepted,
        Canceled
    }

    public class Package
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string TrackingNumber { get; set; } = string.Empty;

        public string SenderName { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public string SenderPhone { get; set; } = string.Empty;

        public string RecipientName { get; set; } = string.Empty;
        public string RecipientAddress { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;

        public PackageStatus Status { get; set; } = PackageStatus.Created;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public List<StatusHistory> History { get; set; } = new();
    }

    public class StatusHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PackageId { get; set; }
        public Package? Package { get; set; }
        public PackageStatus Status { get; set; }
        public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    }

    public static class TrackingNumberGenerator
    {
        private static readonly Random _rand = new Random();
        public static string Generate()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return string.Concat(Enumerable.Range(0, 12).Select(_ => chars[_rand.Next(chars.Length)]));
        }
    }
}