namespace ServiceBookingApp.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? ServiceType { get; set; }  // e.g., "Table for 4", "Wedding Hall"
        public string? Notes { get; set; }
        public bool IsConfirmed { get; set; }
    }
}