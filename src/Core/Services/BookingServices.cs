using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class BookingServices
{
    IBookingRepository _bookingRepository;
    IGuestBookingRepository _guestBookingRepository;
    ISuiteRepository _suiteRepository;

    public BookingServices(IBookingRepository bookingRepository, IGuestBookingRepository guestBookingRepository, ISuiteRepository suiteRepository)
    {
        _bookingRepository = bookingRepository;
        _guestBookingRepository = guestBookingRepository;
        _suiteRepository = suiteRepository;
    }

    public int AddBooking(Booking booking)
    {
        BookingValidator validator = new(_suiteRepository, _bookingRepository);

        if (!validator.ValidateBooking(booking))
        {
            return -1;
        }

        return _bookingRepository.AddBooking(booking);
    }

    public bool AddGuestToBooking(int bookingID, int guestID)
    {
        if (GuestIsOnBooking(bookingID, guestID)) return false;
        else if (SuiteCapReached(bookingID)) return false;


        _guestBookingRepository.AddGuestToBooking(bookingID, guestID);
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
        Booking booking = _bookingRepository.GetBookingByID(bookingID);
        Suite suite = _suiteRepository.GetSuiteById(booking.SuiteID);

        if (guests.Count() >= suite.SuiteCapacity)
        {
            Console.WriteLine("suite cap reached");
            return true;
        }

        Console.WriteLine("suite cap not reached");
        return false;
    }
}