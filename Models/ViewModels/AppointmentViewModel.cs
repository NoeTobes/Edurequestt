using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.ViewModels
{
    public class AppointmentIndexViewModel
    {
        public List<SlotWithBookingInfo> AvailableSlots { get; set; } = new();
        public List<AppointmentBooking> MyBookings { get; set; } = new();
    }

    public class SlotWithBookingInfo
    {
        public AppointmentSlot Slot { get; set; } = new();
        public int Remaining { get; set; }
        public bool IsBookedByMe { get; set; }
        public int? MyBookingId { get; set; }
        public AppointmentStatus? MyBookingStatus { get; set; }
    }
}