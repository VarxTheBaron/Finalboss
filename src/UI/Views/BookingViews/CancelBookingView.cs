using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CancelBookingView : ISubMenu
{
    public string MenuName { get; set; }

    BookingServices _bookingServices;

    public CancelBookingView(string menuName, BookingServices bookingServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
    }

    public void Run()
    {

    }
}