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
        return _bookingServices.GetLateCheckInBookings().ToList();
    }
}