using Core.Interfaces;

namespace Core.Services;

public class BookingServices
{
    IBookingRepository _bookingRepository;

    public BookingServices(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }
}