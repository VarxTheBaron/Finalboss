using Core.Enums;
using Core.Interfaces;
using Core.Models;
using Core.Services.Validators;

namespace Core.Services;

public class BookingServices
{
    private int checkInHour = 15;
    private int _timeOffsetHours;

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

    public BookingServices(IBookingRepository bookingRepository, IGuestBookingRepository guestBookingRepository, ISuiteRepository suiteRepository, IGuestRepository guestRepository, int timeOffsetHours) : this(bookingRepository, guestBookingRepository, suiteRepository, guestRepository)
    {
        _timeOffsetHours = timeOffsetHours;
    }

    public int AddBooking(Booking booking)
    {
        BookingValidator validator = new(_suiteRepository, _bookingRepository);

        if (!_guestRepository.GuestExists(booking.ResponsibleGuestID) || !validator.ValidateBooking(booking))
        {
            return -1;
        }

        return _bookingRepository.AddBooking(booking);
    }

    public bool AddGuestToBooking(int bookingID, int guestID)
    {
        if (!_bookingRepository.BookingExists(bookingID))
        {
            return false;
        }

        GuestBookingValidator validator = new(_guestBookingRepository, _bookingRepository, _suiteRepository, _guestRepository);

        if (!validator.ValidateGuestBooking(bookingID, guestID))
        {
            return false;
        }

        _guestBookingRepository.AddGuestToBooking(bookingID, guestID);
        return true;
    }

    public bool CheckIn(int bookingID)
    {
        if (!_bookingRepository.BookingExists(bookingID)) return false;
        else if (DateTime.Now.Hour + _timeOffsetHours < checkInHour) return false;

        Booking booking = _bookingRepository.GetBookingByID(bookingID);
        if (DateTime.Now.AddHours(_timeOffsetHours) < booking.StartDate) return false;
        else if (DateTime.Now.AddHours(_timeOffsetHours) > booking.EndDate) return false;

        _bookingRepository.CheckIn(bookingID);
        return true;
    }

    public bool CheckOut(int bookingID)
    {
        if (!_bookingRepository.BookingExists(bookingID))
        {
            return false;
        }

        Booking booking = _bookingRepository.GetBookingByID(bookingID);

        if (booking.BookingStatus != BookingStatus.CheckedIn)
        {
            return false;
        }

        _bookingRepository.CheckOut(bookingID);
        return true;
    }

    public bool CancelBooking(int bookingID)
    {
        if (!_bookingRepository.BookingExists(bookingID))
        {
            return false;
        }

        Booking booking = _bookingRepository.GetBookingByID(bookingID);
        if (booking.BookingStatus != BookingStatus.Booked)
        {
            return false;
        }


        _bookingRepository.CancelBooking(bookingID);
        return true;
    }

    public bool RemoveGuestFromBooking(int bookingID, int guestID)
    {
        if (!_bookingRepository.BookingExists(bookingID)) return false;
        else if (_bookingRepository.GetBookingByID(bookingID).ResponsibleGuestID == guestID) return false;
        else if (!_guestRepository.GuestExists(guestID)) return false;

        _guestBookingRepository.RemoveGuestFromBooking(bookingID, guestID);
        return true;
    }

    public IEnumerable<Booking> GetAllBookings() => _bookingRepository.GetAllBookings();
    public IEnumerable<Booking> GetLateCheckInBookings() => _bookingRepository.GetLateCheckInBookings();
    public IEnumerable<Booking> GetCheckedInBookings() => _bookingRepository.GetCheckedInBookings();
    public IEnumerable<Booking> GetFutureBookings() => _bookingRepository.GetFutureBookings();
    public IEnumerable<Booking> GetBookingsByGuestID(int guestID) => _bookingRepository.GetBookingsByGuestID(guestID);
    public IEnumerable<Booking> GetBookingsBySuiteID(int suiteID) => _bookingRepository.GetBookingsBySuiteID(suiteID);
}