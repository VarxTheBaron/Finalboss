using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.GuestViews;

class GuestRegistrationView : ISubMenu
{
    public string MenuName { get; set; }

    private GuestServices _guestServices;

    public GuestRegistrationView(string menuName, GuestServices guestServices)
    {
        MenuName = menuName;
        _guestServices = guestServices;
    }

    public void Run()
    {
        Console.Clear();
        Guest guest = GetGuestInfo();

        int newID = _guestServices.RegisterGuest(guest.Name, guest.SocialSecurityNumber, guest.Phone, guest.Email);

        if (newID > 0)
        {
            Console.WriteLine("Registration succeeded! new guest has ID: " + newID);
        }
        else
        {
            Console.WriteLine("Guest registration failed, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private Guest GetGuestInfo()
    {
        string name, ssn;
        string? phone, email;

        name = GetName();
        ssn = getSsn();
        phone = GetPhone();
        email = GetEmail();

        Guest guest = new Guest(name, ssn, phone, email);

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

    private string? GetPhone()
    {
        if (UserInput.GetConfirmation("Does the guest have a phone number?"))
            return UserInput.GetString("Phone nr. to guest >");
        else
            return null;
    }

    private string? GetEmail()
    {
        if (UserInput.GetConfirmation("Does the guest have an email address?"))
            return UserInput.GetString("Email to guest >");
        else
            return null;
    }
}