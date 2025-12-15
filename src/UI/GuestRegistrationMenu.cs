using Core.Services;

namespace UI;

class GuestRegistrationMenu : ISubMenu
{
    public string MenuName { get; set; }

    private GuestServices _guestServices;

    public GuestRegistrationMenu(string menuName, GuestServices guestServices)
    {
        MenuName = menuName;
        _guestServices = guestServices;
    }

    public void Run()
    {

    }
}