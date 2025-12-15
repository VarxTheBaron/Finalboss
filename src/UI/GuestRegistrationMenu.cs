using Core.Models;
using Core.Services;
using ui;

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
        Console.Clear();
        Guest guest = GetGuestInfo();
    }

    private Guest GetGuestInfo()
    {
        string name, ssn, phone, email;

        name = GetName();
        ssn = getSsn();
        phone = GetPhone();
        email = GetEmail();

        Guest guest = guest = new Guest(name, ssn, phone, email);

        return guest;
    }

    private string GetName()
    {
        return UserInput.GetString("Name of guest >");
    }

    private string getSsn()
    {
        return UserInput.GetString("Guests SSN / identificaiton nr. >");
    }

    private string GetPhone()
    {
        return UserInput.GetString("Phone nr. to guest >");
    }

    private string GetEmail()
    {
        return UserInput.GetString("Email to guest >");
    }
}