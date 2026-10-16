using System;

namespace Curb.Models
{
    // Model: ListedSpace - implements IParkingItem
    public class ListedSpace : IParkingItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string Type { get; set; }
        public decimal PricePerHour { get; set; }
        public int BookingsCount { get; set; }
        public decimal EarningsTotal { get; set; }
        public string Status { get; set; } // Active, Pending
    }
}
