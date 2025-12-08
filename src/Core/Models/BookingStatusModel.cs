using Core.Enums;

namespace Core.Models;

public class BookingStatusModel : Entity
{
    public string Name { get; set; }

    [Obsolete("For Dapper only")]
    public BookingStatusModel()
    {
    }

    public BookingStatusModel(string name)
    {
        Name = name;
    }

    public static BookingStatus ModelToEnum(BookingStatusModel bookingStatusModel)
    {
        if (bookingStatusModel.Name == "CheckedIn") return BookingStatus.CheckedIn;
        else if (bookingStatusModel.Name == "CheckedOut") return BookingStatus.CheckedOut;
        else if (bookingStatusModel.Name == "Canceled") return BookingStatus.Canceled;


        return BookingStatus.Booked;
    }
}