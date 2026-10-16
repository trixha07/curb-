using System;

namespace Curb.Models
{
    // Model: Booking - implements IParkingItem for uniform handling
    public class Booking : IParkingItem
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string TimeRange { get; set; }
        public int Hours { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } // Active, Completed, Pending
    }
}
