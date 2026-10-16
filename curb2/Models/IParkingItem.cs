using System;

namespace Curb.Models
{
    // Interface: demonstrates use of interfaces
    public interface IParkingItem
    {
        int Id { get; set; }
        string Title { get; set; }
    }
}
