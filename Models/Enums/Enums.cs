namespace EdUCRequest.Models.Enums
{
    public enum UserRole { Student = 1, Admin = 2 }
    public enum PaymentStatus { Unpaid = 1, Paid = 2 }
    public enum RequestStatus { Pending = 1, Approved = 2, Processing = 3, Completed = 4, Cancelled = 5 }
    public enum ScholarshipStatus { UnderReview = 1, Interview = 2, Approved = 3, Rejected = 4 }
    public enum QueueStatus { Waiting = 1, Serving = 2, Done = 3, Skipped = 4, Cancelled = 5 }
    public enum AppointmentStatus { Pending = 1, Confirmed = 2, Cancelled = 3, Completed = 4 }
    public enum SenderRole { Student = 1, Admin = 2 }
}