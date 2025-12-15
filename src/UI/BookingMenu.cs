using UI.Interfaces;

namespace UI;

class BookingMenu : ISubMenu
{
    public string MenuName { get; set; }

    public BookingMenu(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {

    }
}