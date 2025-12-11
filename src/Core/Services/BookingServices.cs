using Core.Enums;
using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class BookingServices
{
    private int checkInHour = 15;

    private IBookingRepository _bookingRepository;
    private IGuestBookingRepository _guestBookingRepository;
    private ISuiteRepository _suiteRepository;
    private IGuestRepository _guestRepository;

    public BookingServices(IBookingRepository bookingRepository, IGuestBookingRepository guestBookingRepository, ISuiteRepository suiteRepository, IGuestRepository guestRepository)
    {
        _bookingRepository = bookingRepository;
        _guestBookingRepository = guestBookingRepository;
        _suiteRepository = suiteRepository;
        _guestRepository = guestRepository;
    }

    public int AddBooking(Booking booking)
    {
        BookingValidator validator = new(_suiteRepository, _bookingRepository);

        if (!GuestExists(booking.ResponsibleGuestID) || !validator.ValidateBooking(booking))
        {
            return -1;
        }

        return _bookingRepository.AddBooking(booking);
    }

    public bool AddGuestToBooking(int bookingID, int guestID)
    {
        if (GuestIsOnBooking(bookingID, guestID)) return false;
        else if (SuiteCapReached(bookingID)) return false;
        else if (!GuestExists(guestID)) return false;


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
        Console.WriteLine(bookingID);
        Booking booking = _bookingRepository.GetBookingByID(bookingID);
        Suite suite = _suiteRepository.GetSuiteById(booking.SuiteID);

        if (guests.Count() >= suite.SuiteCapacity)
        {
            return true;
        }

        return false;
    }

    private bool GuestExists(int guestID)
    {
        try
        {
            Guest guest = _guestRepository.GetGuestByID(guestID);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool CheckIn(int bookingID)
    {
        if (DateTime.Now.Hour < checkInHour)
        {
            return false;
        }

        _bookingRepository.CheckIn(bookingID);
        return true;
    }

    public bool CheckOut(int bookingID)
    {
        Booking booking = _bookingRepository.GetBookingByID(bookingID);

        if (booking.BookingStatus != BookingStatus.CheckedIn)
        {
            return false;
        }

        _bookingRepository.CheckOut(bookingID);
        return true;
    }
}