using Core.Enums;
using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CheckInView : ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;
    private GuestServices _guestServices;
    private SuiteServices _suiteServices;
    public CheckInView(string menuName, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        Guest? guest = GetGuest();
        if (guest == null) return;

        List<Booking> bookings = _bookingServices.GetBookingsByGuestID(guest.Id).ToList();
        TrimBookings(ref bookings);
        Booking? booking = GetBooking(bookings);
    }

    private Booking? GetBooking(List<Booking> bookings)
    {
        while (true)
        {
            Console.Clear();
            ConsoleOutput.ShowBookings(bookings, _guestServices, _suiteServices);


            return null;
        }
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

    private void TrimBookings(ref List<Booking> bookings)
    {
        for (int i = 0; i < bookings.Count; i++)
        {
            if (bookings[i].BookingStatus != BookingStatus.Booked)
            {
                bookings.RemoveAt(i);
                i--;
            }
        }
    }
}