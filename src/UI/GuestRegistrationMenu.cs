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
        string name = "", ssn = "";
        string? phone, email;

        name = GetName();
        ssn = getSsn();

        Guest guest;
        if (GetFullInfo(out phone, out email))
        {
            guest = new Guest(name, ssn, phone, email);
        }
        else
        {
            guest = new Guest(name, ssn);
        }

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

    private bool GetFullInfo(out string? phone, out string? email)
    {
        bool returnFullInfo = UserInput.GetConfirmation("Does the guest have contact a phone nr. and email?");

        if (returnFullInfo)
        {
            phone = UserInput.GetString("Phone nr. of new guest >");
            email = UserInput.GetString("Email of new guest >");
            return true;
        }

        phone = null;
        email = null;
        return false;
    }
}