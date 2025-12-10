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
        BookingValidator validator = new(_suiteRepository);

        if (!validator.ValidateBooking(booking))
        {
            return -1;
        }

        return _bookingRepository.AddBooking(booking);
    }

    public void AddGuestToBooking(int bookingID, int guestID)
    {
        if (GuestIsOnBooking(bookingID, guestID))
        {
            return;
        }

        _guestBookingRepository.AddGuestToBooking(bookingID, guestID);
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
}