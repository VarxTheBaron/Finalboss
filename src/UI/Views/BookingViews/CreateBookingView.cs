using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CreateBookingView : ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;
    private GuestServices _guestServices;

    public CreateBookingView(string menuName, BookingServices bookingServices, GuestServices guestServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
    }

    public void Run()
    {
        Console.Clear();

        Guest? guest = GetGuest();
        if (guest == null) return;

        Console.WriteLine("found guest: " + guest.Name);

        UserInput.WaitUntilKeyPress();
    }

    private Guest? GetGuest()
    {
        string ssn;
        Guest? guest;
        while (true)
        {
            Console.WriteLine("Type the ssn / identification of the guest");
            ssn = UserInput.GetString("Guest ssn (0 to cancel)>");

            if (ssn == "0") return null;

            if (_guestServices.TryGetGuest(ssn, out guest))
            {
                Console.WriteLine($"Guest found: {guest.Name} - {guest.SocialSecurityNumber}");

                if (UserInput.GetConfirmation("Confirm Guest?")) return guest;
            }
            else
            {
                Console.WriteLine($"Could not find guest with ssn: {ssn}");
            }
        }
    }
}