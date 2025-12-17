using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CheckOutView : ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;
    private GuestServices _guestServices;
    public CheckOutView(string menuName, BookingServices bookingServices, GuestServices guestServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
    }

    public void Run()
    {

    }
}