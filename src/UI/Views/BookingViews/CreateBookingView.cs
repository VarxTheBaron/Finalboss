using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public class CreateBookingView : ISubMenu
{
    public string MenuName { get; set; }

    private BookingServices _bookingServices;
    private GuestServices _guestServices;
    private SuiteServices _suiteServices;
    private string _dateFormat = "yyyymmdd";

    public CreateBookingView(string menuName, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        Console.Clear();

        Guest? guest = GetGuest();
        if (guest == null) return;

        DateTime? startDate;
        DateTime? endDate = GetEndDate(out startDate);
        if (endDate == null) return;



        Console.WriteLine("found guest: " + guest.Name);
        Console.WriteLine($"start: {startDate.Value.Year}/{startDate.Value.Month}/{startDate.Value.Day}, end: {endDate.Value.Year}/{endDate.Value.Month}/{endDate.Value.Day}");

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
                Console.WriteLine($"Guest found: {guest.Name}");

                if (UserInput.GetConfirmation("Confirm Guest?")) return guest;
            }
            else
            {
                Console.WriteLine($"Could not find guest with ssn: {ssn}");
            }
        }
    }

    private DateTime? GetEndDate(out DateTime? startDate)
    {
        while (true)
        {
            Console.WriteLine("Make booking from today or future? (y = today | n = future)");
            bool bookToday = UserInput.GetConfirmation("Today/Future booking?");
            if (bookToday)
            {
                startDate = DateTime.Today;
            }
            else
            {
                // Future booking
                startDate = GetStartDate();
                if (startDate == null) return null; // Happens when user presses 0 to cancel.
            }

            while (true)
            {
                Console.WriteLine("For how many nights does the guest wish to stay?");
                int option = UserInput.GetInt("Nights (0 to cancel) >");
                if (option == 0)
                {
                    startDate = null;
                    return null;
                }
                else if (option < 0)
                {
                    Console.WriteLine("Nights must not be negative!");
                }

                if (UserInput.GetConfirmation($"Confirm {option}x nights."))
                {
                    return startDate.Value.AddDays(option);
                }
            }
        }
    }

    private DateTime? GetStartDate()
    {
        DateTime startDate;
        while (true)
        {
            Console.WriteLine($"Type start date of booking ({_dateFormat})");

            string option = UserInput.GetString($"Start date ({_dateFormat}) (0 to cancel) >");
            if (option == "0") return null;

            bool parseSuccess = DateTime.TryParseExact(option,
                _dateFormat,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out startDate);

            if (parseSuccess && startDate >= DateTime.Now)
            {
                Console.WriteLine($"Start date you selected: {startDate.Year}/{startDate.Month}/{startDate.Day} ({_dateFormat}).");

                if (UserInput.GetConfirmation("Confirm start date?")) return startDate;
            }
            else
            {
                Console.WriteLine("Invalid date, try again");
            }
        }
    }
}