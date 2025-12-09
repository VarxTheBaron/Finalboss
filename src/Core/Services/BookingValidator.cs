using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class BookingValidator
{
    ISuiteRepository _suiteRepository;

    public BookingValidator(ISuiteRepository suiteRepository)
    {
        _suiteRepository = suiteRepository;
    }

    public bool ValidateBooking(Booking booking)
    {
        if (!ValidatePrice(booking.Price)) return false;
        else if (!ValidateStartEndDates(booking)) return false;
        else if (!ValidateSuite(booking)) return false;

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

    private bool ValidateSuite(Booking booking)
    {
        if (!_suiteRepository.SuiteExists(booking.SuiteID)) return false;

        return true;
    }
}