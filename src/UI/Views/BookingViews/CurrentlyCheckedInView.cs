using Core.Models;
using Core.Services;

namespace UI.Views.BookingViews;

public class CurrentlyCheckedInView : BookingOveriew
{
    public CurrentlyCheckedInView(string menuName, string header, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices) : base(menuName, header, bookingServices, guestServices, suiteServices)
    {
    }

    protected override List<Booking> GetBookings()
    {
        List<Booking> bookings = _bookingServices.GetCheckedInBookings().ToList();
        SortBookings(ref bookings);

        return bookings;
    }
}