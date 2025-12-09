using Core.Models;

namespace Core.Services;

public class BookingValidator
{
    public bool ValidateBooking(Booking booking)
    {
        if (!ValidatePrice(booking.Price)) return false;
        else if (!ValidateStartEndDates(booking)) return false;

        return true;
    }

    private bool ValidatePrice(decimal price)
    {
        return price >= 0;
    }

    private bool ValidateStartEndDates(Booking booking)
    {
        TimeSpan bookingSpan = booking.EndDate - booking.StartDate;

        if (bookingSpan.TotalDays < 1) return false;

        return true;
    }
}