using Core.Enums;
using Core.Models;
using Core.Services;
using UI.Interfaces;
using UI.Views.ReviewViews;

namespace UI.Views.BookingViews;

public class CheckOutView : ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;
    private GuestServices _guestServices;
    private SuiteServices _suiteServices;
    private ReviewServices _reviewServices;

    public CheckOutView(string menuName, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices, ReviewServices reviewServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
        _suiteServices = suiteServices;
        _reviewServices = reviewServices;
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
            Console.WriteLine("No checked in bookings found for this guest...");
            UserInput.WaitUntilKeyPress();
            return;
        }

        Booking? booking = GetBooking(bookings);
        if (booking == null) return;

        bool checkin = _bookingServices.CheckOut(booking.Id);

        if (checkin)
        {
            Console.WriteLine("Check out succeeded!");
            if (!UserInput.GetConfirmation("Did the customer leave a review?"))
            {
                return;
            }

            ISubMenu makeReviewView = new MakeReviewView("", booking.Id, _reviewServices);
            makeReviewView.Run();
        }
        else
        {
            Console.WriteLine("Failed to check out, try again.");
            UserInput.WaitUntilKeyPress();
        }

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
            if (bookings[i].BookingStatus != BookingStatus.CheckedIn || bookings[i].EndDate < DateTime.Now)
            {
                bookings.RemoveAt(i);
                i--;
            }
        }
    }
}