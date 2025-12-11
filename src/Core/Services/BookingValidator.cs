using System.Globalization;
using Core.Enums;
using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class BookingValidator
{
    ISuiteRepository _suiteRepository;
    IBookingRepository _bookingRepository;

    public BookingValidator(ISuiteRepository suiteRepository, IBookingRepository bookingRepository)
    {
        _suiteRepository = suiteRepository;
        _bookingRepository = bookingRepository;
    }

    public bool ValidateBooking(Booking booking)
    {
        if (!ValidatePrice(booking.Price)) return false;
        else if (!ValidateStartEndDates(booking)) return false;
        else if (!ValidateSuite(booking)) return false;
        else if (!ValidateDoubleBooking(booking)) return false;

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

    private bool ValidateDoubleBooking(Booking booking)
    {
        IEnumerable<Booking> suiteBookings = _bookingRepository.GetBookingsBySuiteID(booking.SuiteID);

        foreach (Booking b in suiteBookings)
        {
            if (b.BookingStatus == BookingStatus.Canceled || b.BookingStatus == BookingStatus.CheckedOut)
            {
                continue;
            }

            // If "booking" and "b" overlaps, the booking is invalid
            if (BookingsOverlaps(booking, b)) return false;
        }

        return true;
    }

    private bool BookingsOverlaps(Booking a, Booking b)
    {
        bool noOverlap = (a.EndDate <= b.StartDate) || (a.StartDate >= b.EndDate);

        return !noOverlap;
    }
}