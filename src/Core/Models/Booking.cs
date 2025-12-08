using Core.Enums;

namespace Core.Models;

public class Booking : Entity
{
    public int SuiteID { get; set; }
    public decimal Price { get; set; }
    public int ResponsibleGuestID { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CheckoutTime { get; set; }
    public BookingStatus BookingStatus { get; set; }
    public string Notes { get; set; }

    [Obsolete("For Dapper only")]
    public Booking()
    {
    }

}