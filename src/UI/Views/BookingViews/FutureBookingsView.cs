using Core.Models;
using Core.Services;

namespace UI.Views.BookingViews;

public class FutureBookingsView : BookingOveriew
{
    public FutureBookingsView(string menuName, string header, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices) : base(menuName, header, bookingServices, guestServices, suiteServices)
    {
    }

    protected override List<Booking> GetBookings()
    {
        List<Booking> bookings = _bookingServices.GetFutureBookings().ToList();

        SortBookings(ref bookings);

        return bookings;
    }
}