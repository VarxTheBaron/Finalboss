using Core.Enums;

namespace InfraStructure.DB;

public static class DbExtensionMethods
{
    public static BookingStatus IDToBookingStatus(int bookingStatusID)
    {
        if (bookingStatusID == 2) return BookingStatus.CheckedIn;
        else if (bookingStatusID == 3) return BookingStatus.CheckedOut;
        else if (bookingStatusID == 4) return BookingStatus.Canceled;
        else return BookingStatus.Booked;
    }

    public static int BookingStatusToInt(BookingStatus bookingStatus)
    {
        if (bookingStatus == BookingStatus.CheckedIn) return 1;
        else if (bookingStatus == BookingStatus.CheckedOut) return 2;
        else if (bookingStatus == BookingStatus.Canceled) return 3;
        else return 0;
    }

    public static int BookingStatusToDatabaseInt(BookingStatus bookingStatus)
    {
        return BookingStatusToInt(bookingStatus) + 1;
    }
}