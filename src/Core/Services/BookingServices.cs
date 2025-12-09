using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class BookingServices
{
    IBookingRepository _bookingRepository;
    IGuestBookingRepository _guestBookingRepository;

    public BookingServices(IBookingRepository bookingRepository, IGuestBookingRepository guestBookingRepository)
    {
        _bookingRepository = bookingRepository;
        _guestBookingRepository = guestBookingRepository;
    }

    public int AddBooking(Booking booking)
    {
        BookingValidator validator = new();

        if (!validator.ValidateBooking(booking))
        {
            return -1;
        }

        return _bookingRepository.AddBooking(booking);
    }
}