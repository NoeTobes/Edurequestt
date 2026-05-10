using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.ViewModels
{
    public class DashboardViewModel
    {
        public OfficePulse? OfficePulse { get; set; }
        public int ActiveQueueCount { get; set; }
        public int WaitingCount { get; set; }
        public int ServingCount { get; set; }
        public int EstimatedWaitMinutes { get; set; }
        public int TodayAvailableSlots { get; set; }
        public List<Scholarship> Scholarships { get; set; } = new();
        public int? ActiveQueueNumber { get; set; }
        public QueueStatus? ActiveQueueStatus { get; set; }
        public int? QueuePosition { get; set; }
        public int QueuePercentage { get; set; }
        public string QueueLabel { get; set; } = "Low Traffic";
        public string LastUpdatedText { get; set; } = "just now";
    }
}