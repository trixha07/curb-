using System;
using System.Collections.Generic;
using System.Globalization;

namespace Curb.Models
{
    // Mock data static class: demonstrates use of generic collections and LINQ-ready models
    public static class MockData
    {
        public static List<Spot> GetSpots()
        {
            return new List<Spot>
            {
                new Spot {
                    Id = 1,
                    Title = "14th Cross, Koramangala 5th Block",
                    Area = "Koramangala",
                    City = "Bengaluru",
                    PricePerHour = 40m,
                    Hours = "7:00 AM–10:00 PM",
                    DistanceKm = 0.3,
                    Rating = 4.8,
                    RatingCount = 34,
                    Tags = new List<string>{"CCTV","Covered","EV"},
                    IsOpen = true,
                    ImageUrl = "~/Images/spot1.jpg"
                },
                new Spot {
                    Id = 2,
                    Title = "100 Feet Road, Indiranagar",
                    Area = "Indiranagar",
                    City = "Bengaluru",
                    PricePerHour = 30m,
                    Hours = "8:00 AM–8:00 PM",
                    DistanceKm = 0.6,
                    Rating = 4.6,
                    RatingCount = 21,
                    Tags = new List<string>{"CCTV","Maruti Swift / i20 Only"},
                    IsOpen = true,
                    ImageUrl = "~/Images/spot2.jpg"
                },
                new Spot {
                    Id = 3,
                    Title = "Hill Road, Bandra West",
                    Area = "Bandra West",
                    City = "Mumbai",
                    PricePerHour = 50m,
                    Hours = "24 hrs",
                    DistanceKm = 0.9,
                    Rating = 4.9,
                    RatingCount = 67,
                    Tags = new List<string>{"CCTV","EV Charging"},
                    IsOpen = true,
                    ImageUrl = "~/Images/spot3.jpg"
                },
                new Spot {
                    Id = 4,
                    Title = "Kasturba Gandhi Marg, Hauz Khas",
                    Area = "Hauz Khas",
                    City = "Delhi",
                    PricePerHour = 35m,
                    Hours = "6:00 AM–11:00 PM",
                    DistanceKm = 1.2,
                    Rating = 4.7,
                    RatingCount = 18,
                    Tags = new List<string>{"CCTV","Covered"},
                    IsOpen = false, // FULL
                    ImageUrl = "~/Images/spot4.jpg"
                },
                new Spot {
                    Id = 5,
                    Title = "Block EB, Salt Lake Sector V",
                    Area = "Salt Lake",
                    City = "Kolkata",
                    PricePerHour = 25m,
                    Hours = "9:00 AM–9:00 PM",
                    DistanceKm = 1.5,
                    Rating = 4.5,
                    RatingCount = 12,
                    Tags = new List<string>{"Up to Hyundai Creta"},
                    IsOpen = true,
                    ImageUrl = "~/Images/spot5.jpg"
                }
            };
        }

        public static List<Booking> GetBookings()
        {
            return new List<Booking>
            {
                new Booking {
                    Id = 1,
                    Code = "B-4421",
                    Title = "14th Cross Koramangala 5th Block",
                    Date = DateTime.ParseExact("18/09/2026","dd/MM/yyyy", CultureInfo.InvariantCulture),
                    TimeRange = "9:00 AM–2:00 PM",
                    Hours = 5,
                    Amount = 200m,
                    Status = "Active"
                },
                new Booking {
                    Id = 2,
                    Code = "B-4389",
                    Title = "Hill Road Bandra West",
                    Date = DateTime.ParseExact("12/09/2026","dd/MM/yyyy", CultureInfo.InvariantCulture),
                    TimeRange = "8:00 AM–6:00 PM",
                    Hours = 10,
                    Amount = 500m,
                    Status = "Completed"
                },
                new Booking {
                    Id = 3,
                    Code = "B-4301",
                    Title = "100 Feet Road Indiranagar",
                    Date = DateTime.ParseExact("04/09/2026","dd/MM/yyyy", CultureInfo.InvariantCulture),
                    TimeRange = "11:00 AM–3:00 PM",
                    Hours = 4,
                    Amount = 120m,
                    Status = "Completed"
                }
            };
        }

        public static List<ListedSpace> GetListedSpaces()
        {
            return new List<ListedSpace>
            {
                new ListedSpace {
                    Id = 201,
                    Title = "S-201 Viman Nagar, Near Phoenix Marketcity, Pune",
                    Location = "Viman Nagar, Pune",
                    Type = "Driveway",
                    PricePerHour = 30m,
                    BookingsCount = 14,
                    EarningsTotal = 24360m,
                    Status = "Active"
                },
                new ListedSpace {
                    Id = 188,
                    Title = "S-188 Adyar, Chennai (Rear of Building)",
                    Location = "Adyar, Chennai",
                    Type = "Open Lot",
                    PricePerHour = 25m,
                    BookingsCount = 6,
                    EarningsTotal = 8400m,
                    Status = "Pending"
                }
            };
        }

        public static List<MonthlyIncome> GetMonthlyIncome()
        {
            return new List<MonthlyIncome>
            {
                new MonthlyIncome { Month = "Apr 2026", Amount = 3100m },
                new MonthlyIncome { Month = "May 2026", Amount = 4900m },
                new MonthlyIncome { Month = "Jun 2026", Amount = 5700m },
                new MonthlyIncome { Month = "Jul 2026", Amount = 6400m },
                new MonthlyIncome { Month = "Aug 2026", Amount = 5200m },
                new MonthlyIncome { Month = "Sep 2026", Amount = 7090m } // Sep current
            };
        }

        // Summary totals - as specified
        public static decimal TotalEarned => 32390m;
        public static decimal ThisMonth => 7090m; // Sep
        public static decimal PendingPayout => 1420m;
        public static DateTime PendingPayoutDate => new DateTime(2026,10,1);
    }
}
