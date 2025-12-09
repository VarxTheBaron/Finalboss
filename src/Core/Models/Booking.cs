using Core.Enums;

namespace Core.Models;

public class Booking : Entity
{
    public int SuiteID { get; set; }
    public decimal Price { get; set; }
    public int ResponsibleGuestID { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? CheckoutTime { get; set; }
    public BookingStatus BookingStatus { get; set; }
    public string? Notes { get; set; }

    [Obsolete("For Dapper only")]
    public Booking()
    {
    }

    public Booking(int suiteID, PriceCategory priceCategory, int responsibleGuestID, DateTime start, DateTime end, string notes) : this(suiteID, priceCategory.Price, responsibleGuestID, start, end, notes)
    {
    }

    public Booking(int suiteID, PriceCategory priceCategory, int responsibleGuestID, DateTime start, DateTime end) : this(suiteID, priceCategory.Price, responsibleGuestID, start, end, "")
    {
    }

    public Booking(int suiteID, decimal specialPrice, int responsibleGuestID, DateTime start, DateTime end) : this(suiteID, specialPrice, responsibleGuestID, start, end, "")
    {
    }

    public Booking(int suiteID, decimal specialPrice, int responsibleGuestID, DateTime start, DateTime end, string notes)
    {
        SuiteID = suiteID;
        Price = specialPrice;
        ResponsibleGuestID = responsibleGuestID;
        StartDate = start;
        EndDate = end;
        BookingStatus = BookingStatus.Booked;
        Notes = notes;
    }

}