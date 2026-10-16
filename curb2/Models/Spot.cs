using System;
using System.Collections.Generic;

namespace Curb.Models
{
    // Model: Spot - implements IParkingItem
    public class Spot : IParkingItem
    {
        public int Id { get; set; }
        public string Title { get; set; } // short title
        public string Area { get; set; }
        public string City { get; set; }
        public decimal PricePerHour { get; set; }
        public string Hours { get; set; }
        public double DistanceKm { get; set; }
        public double Rating { get; set; }
        public int RatingCount { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public bool IsOpen { get; set; }
        public string ImageUrl { get; set; }
    }
}
