using Core.Models;

namespace Core.Services;

public class BookingValidator
{
    public bool ValidateBooking(Booking booking)
    {
        if (!ValidatePrice(booking.Price)) return false;

        return true;
    }

    private bool ValidatePrice(decimal price)
    {
        return price >= 0;
    }
}