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

        if (bookings.Count <= 0)
        {
            Console.Clear();
            Console.WriteLine("No active bookings found for this guest...");
            UserInput.WaitUntilKeyPress();
            return;
        }

        Booking? booking = GetBooking(bookings);
        if (booking == null) return;

        bool checkin = _bookingServices.CheckIn(booking.Id);

        if (checkin)
        {
            Console.WriteLine("Check in succeeded!");
        }
        else
        {
            Console.WriteLine("Failed to check in, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private Booking? GetBooking(List<Booking> bookings)
    {
        while (true)
        {
            Console.Clear();
            ConsoleOutput.ShowBookings(bookings, _guestServices, _suiteServices);

            int option = UserInput.GetInt("Booking (0 to cancel) >");
            if (option == 0) return null;
            else if (option < 0 || option > bookings.Count) continue;
            else if (option > 0) option--; // to fit index

            return bookings[option];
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
            if (bookings[i].BookingStatus != BookingStatus.Booked || bookings[i].StartDate > DateTime.Now || bookings[i].EndDate < DateTime.Now)
            {
                bookings.RemoveAt(i);
                i--;
            }
        }
    }
}