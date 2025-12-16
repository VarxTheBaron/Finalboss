using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CreateBookingView : ISubMenu
{
    public string MenuName { get; set; }

    public CreateBookingView(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {
    }
}