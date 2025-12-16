using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class LateCheckInView : BookingOveriew, ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;

    public LateCheckInView(string menuName, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices) : base(guestServices, suiteServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
    }

    public void Run()
    {
        List<Booking> bookings = _bookingServices.GetLateCheckInBookings().ToList();

        ShowBookings(bookings);

        UserInput.WaitUntilKeyPress();
    }


}