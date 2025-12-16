using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CurrentlyCheckedInView : BookingOveriew
{
    public CurrentlyCheckedInView(string menuName, string header, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices) : base(menuName, header, bookingServices, guestServices, suiteServices)
    {
    }

    protected override List<Booking> GetBookings()
    {
        return _bookingServices.GetCheckedInBookings().ToList();
    }
}