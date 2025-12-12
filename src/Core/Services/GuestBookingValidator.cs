using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class GuestBookingValidator
{
    IGuestBookingRepository _guestBookingRepository;
    IBookingRepository _bookingRepository;
    ISuiteRepository _suiteRepository;
    IGuestRepository _guestRepository;

    public GuestBookingValidator(IGuestBookingRepository guestBookingRepository, IBookingRepository bookingRepository, ISuiteRepository suiteRepository, IGuestRepository guestRepository)
    {
        _guestBookingRepository = guestBookingRepository;
        _bookingRepository = bookingRepository;
        _suiteRepository = suiteRepository;
        _guestRepository = guestRepository;
    }

    public bool ValidateGuestBooking(int bookingID, int guestID)
    {
        if (GuestIsOnBooking(bookingID, guestID)) return false;
        else if (SuiteCapReached(bookingID)) return false;
        else if (!_guestRepository.GuestExists(guestID)) return false;

        return true;
    }

    private bool GuestIsOnBooking(int bookingID, int guestID)
    {
        IEnumerable<Guest> guests = _guestBookingRepository.GetGuestsFromBooking(bookingID);

        foreach (Guest guest in guests)
        {
            if (guestID == guest.Id) return true;
        }

        return false;
    }

    private bool SuiteCapReached(int bookingID)
    {
        IEnumerable<Guest> guests = _guestBookingRepository.GetGuestsFromBooking(bookingID);
        Console.WriteLine(bookingID);
        Booking booking = _bookingRepository.GetBookingByID(bookingID);
        Suite suite = _suiteRepository.GetSuiteById(booking.SuiteID);

        if (guests.Count() >= suite.SuiteCapacity)
        {
            return true;
        }

        return false;
    }
}