using EdUCRequest.Models.Entities;

namespace EdUCRequest.Models.ViewModels
{
    public class QueueViewModel
    {
        public QueueTicket? MyTicket { get; set; }
        public int ActiveQueueCount { get; set; }
        public int? CurrentlyServingNumber { get; set; }
        public List<QueueTicket> TicketHistory { get; set; } = new();
        public int? MyPosition { get; set; }
    }
}