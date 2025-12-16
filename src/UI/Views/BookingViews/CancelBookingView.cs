using Core.Models;
using Core.Services;
using Core.Enums;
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

        bool cancel = _bookingServices.CancelBooking(bookingToCancel.Id);

        if (cancel)
        {
            Console.WriteLine("Successfully canceled booking!");
        }
        else
        {
            Console.WriteLine("Failed to cancel booking, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private Booking? GetBookingToCancel()
    {
        while (true)
        {
            List<Booking> bookings;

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

                bookings = _bookingServices.GetBookingsByGuestID(guest.Id).ToList();
            }
            else if (option == 2)
            {
                Suite? suite = GetSuite();
                if (suite == null) return null;

                bookings = _bookingServices.GetBookingsBySuiteID(suite.Id).ToList();
            }
            else
            {
                continue;
            }

            TrimBookings(ref bookings);
            Booking? booking = ChooseBooking(bookings);
            if (booking != null) return booking;
        }
    }

    private Guest? GetGuest()
    {
        Console.Clear();
        while (true)
        {
            Console.WriteLine("Type the customers ssn / identification nr.");
            string ssnSearch = UserInput.GetString("Guest ssn (0 to cancel) >");
            if (ssnSearch == "0") return null;

            Guest? guest;

            if (_guestServices.TryGetGuest(ssnSearch, out guest))
            {
                Console.WriteLine($"Guest found: {guest.Name}");
                if (UserInput.GetConfirmation("Confirm guest"))
                {
                    return guest;
                }
            }
        }
    }

    private Suite? GetSuite()
    {
        List<Suite> suites = _suiteServices.GetAllSuites().ToList();
        Console.Clear();

        while (true)
        {
            ShowSuites(suites);
            Suite? suite = ChooseSuite(suites);
            if (suite == null) return null; // if user presses 0 to cancel
            else return suite;
        }
    }

    private Suite? ChooseSuite(List<Suite> suites)
    {
        Console.Clear();

        while (true)
        {
            Console.WriteLine("Type the number left of the suite number to choose a suite");
            int option = UserInput.GetInt("Suite (0 to cancel)>");
            if (option == 0) return null;
            else if (option > 0) option--;
            else if (option < 0) continue;

            if (option < suites.Count)
                return suites[option];
        }
    }

    private void ShowSuites(List<Suite> suites)
    {
        for (int i = 0; i < suites.Count; i++)
        {
            foreach (Suite suite in suites)
            {
                Console.WriteLine($"{i + 1})Suite nr: {suite.SuiteNumber}");
            }
        }
    }

    private Booking? ChooseBooking(List<Booking> bookings)
    {
        Console.Clear();

        while (true)
        {
            ShowBookings(bookings);
            Console.WriteLine("Type the number left of the booking to choose a booking");
            int option = UserInput.GetInt("Booking (0 to go back)>");
            if (option == 0) return null;
            else if (option > 0) option--;
            else if (option < 0) continue;

            if (option < bookings.Count)
                return bookings[option];
        }
    }

    private void ShowBookings(List<Booking> bookings)
    {
        for (int i = 0; i < bookings.Count; i++)
        {
            string line = $"{i + 1}) ID: {bookings[i].Id}";

            Guest guest;
            if (_guestServices.TryGetGuest(bookings[i].ResponsibleGuestID, out guest))
            {
                line += $"Booking by: {guest.Name} - {guest.SocialSecurityNumber} - {guest.Phone} - {guest.Email}";
            }

            Suite suite = _suiteServices.GetSuiteByID(bookings[i].SuiteID);
            line += $"\n\tBooked suite: {suite.SuiteNumber}";
            line += $"\n\tFrom: {bookings[i].StartDate.ToString("yyyyMMdd")}\tTo: {bookings[i].EndDate.ToString("yyyyMMdd")}";


            Console.WriteLine(line);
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