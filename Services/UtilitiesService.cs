using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;

namespace EdUCRequest.Services
{
    public interface IUtilitiesService
    {
        string Sanitize(string input);
        string GenerateReferenceNumber();
        decimal GetDocumentPrice(string documentType);
        List<DocumentPrice> GetAllDocumentTypes();
        string FormatCurrency(decimal amount);
        string GetStatusBadge(string status);
        string GetRequiredDocuments(string scholarshipType);
        Task<List<Notification>> GetUnreadNotifications(int userId);
        Task<int> GetUnreadCount(int userId);
        Task MarkNotificationsRead(int userId);
    }

    public class UtilitiesService : IUtilitiesService
    {
        private readonly ApplicationDbContext _context;

        public UtilitiesService(ApplicationDbContext context)
        {
            _context = context;
        }

        public string Sanitize(string input)
        {
            return string.IsNullOrWhiteSpace(input) ? string.Empty : System.Net.WebUtility.HtmlEncode(input.Trim());
        }

        public string GenerateReferenceNumber()
        {
            return $"UC-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        }

        public decimal GetDocumentPrice(string documentType)
        {
            var doc = _context.DocumentPrices.FirstOrDefault(d => d.DocumentType == documentType);
            return doc?.Price ?? 0;
        }

        public List<DocumentPrice> GetAllDocumentTypes()
        {
            return _context.DocumentPrices.OrderBy(d => d.DocumentType).ToList();
        }

        public string FormatCurrency(decimal amount)
        {
            return $"₱{amount:N2}";
        }

        public string GetStatusBadge(string status)
        {
            var badges = new Dictionary<string, string>
            {
                {"Pending", "warning"},
                {"Processing", "info"},
                {"Completed", "success"},
                {"Cancelled", "danger"},
                {"Under Review", "warning"},
                {"Approved", "success"},
                {"Rejected", "danger"},
                {"Interview", "primary"},
                {"Paid", "success"},
                {"Unpaid", "danger"},
                {"Waiting", "warning"},
                {"Serving", "primary"},
                {"Done", "success"},
                {"Skipped", "secondary"},
                {"Confirmed", "success"}
            };
            var color = badges.ContainsKey(status) ? badges[status] : "secondary";
            return $"<span class='badge bg-{color}'>{status}</span>";
        }

        public string GetRequiredDocuments(string scholarshipType)
        {
            return scholarshipType switch
            {
                "Working Scholar Program" => "1. Letter of Intent\n2. Parent's Income Tax Return\n3. Certificate of Enrollment\n4. Barangay Certificate\n5. Letter of Recommendation",
                "Academic Excellence Scholarship" => "1. Certificate of Grades (with GWA)\n2. Certificate of Good Moral\n3. Recommendation Letter from Dean",
                "Athletic Scholarship" => "1. Sports Achievement Certificate\n2. Coach's Recommendation\n3. Medical Clearance",
                _ => "1. Certificate of Enrollment\n2. Income Tax Return of Parents\n3. Certificate of Good Moral"
            };
        }

        public async Task<List<Notification>> GetUnreadNotifications(int userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCount(int userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task MarkNotificationsRead(int userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();
            foreach (var n in notifications)
            {
                n.IsRead = true;
            }
            await _context.SaveChangesAsync();
        }
    }
}