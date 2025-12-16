using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class LateCheckInView : ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;

    public LateCheckInView(string menuName, BookingServices bookingServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
    }

    public void Run()
    {
    }
}