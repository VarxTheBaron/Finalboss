using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CancelBookingView : ISubMenu
{
    public string MenuName { get; set; }

    BookingServices _bookingServices;
    GuestServices _guestServices;
    SuiteServices _suiteServices;

    public CancelBookingView(string menuName, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        Console.Clear();

        Booking? bookingToCancel = GetBookingToCancel();
        if (bookingToCancel == null) return;

    }

    private Booking? GetBookingToCancel()
    {
        while (true)
        {
            IEnumerable<Booking> bookings;

            Console.WriteLine("Do you want to search for the booking by guest or suite?");
            int option = UserInput.GetIntKey("Guest (1), suite (2) - (0 to cancel) >");
            if (option == 0)
            {
                return null;
            }
            else if (option == 1)
            {
                Guest? guest = GetGuest();
                if (guest == null) return null; // if user presses 0 to cancel

                bookings = _bookingServices.GetBookingsByGuestID(guest.Id);
            }
            else if (option == 2)
            {
                Suite? suite = GetSuite();
                if (suite == null) return null;

                bookings = _bookingServices.GetBookingsBySuiteID(suite.Id);
            }
            else
            {
                continue;
            }

        }
    }

    private Guest? GetGuest()
    {
        while (true)
        {
            // Console.WriteLine("Type the customers ssn / identification nr.");
            // string ssnSearch = UserInput.GetString("Guest ssn (0 to cancel) >");
            // Guest? guest;

            return null;
        }
    }

    private Suite? GetSuite()
    {
        while (true)
        {
            return null;
        }
    }
}