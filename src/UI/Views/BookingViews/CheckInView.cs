using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CheckInView : ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;
    private GuestServices _guestServices;
    public CheckInView(string menuName, BookingServices bookingServices, GuestServices guestServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
    }

    public void Run()
    {
        Guest? guest = GetGuest();
        if (guest == null) return;

    }

    private Guest? GetGuest()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Type the ssn / identification of the guest.");
            string ssn = UserInput.GetString("Guest ssn (0 to cancel) >");
            if (ssn == "0") return null;

            Guest? guest;

            if (_guestServices.TryGetGuest(ssn, out guest))
            {
                Console.WriteLine($"Guest found: {guest.Name}");
                if (UserInput.GetConfirmation("Confirm guest"))
                    return guest;
            }
            else
            {
                Console.WriteLine($"No guest found with ssn: {ssn}.");
                UserInput.WaitUntilKeyPress();
            }
        }
    }
}