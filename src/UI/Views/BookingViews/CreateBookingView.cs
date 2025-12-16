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
    private string _dateFormat = "yyyyMMdd";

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
        if (startDate == null) startDate = DateTime.Today;

        SuiteType? suiteType = GetSuiteType();
        if (suiteType == null) return;

        List<Suite> suites = _suiteServices.GetAvailableSuites(startDate.Value, endDate.Value).ToList();
        suites = TrimSuitesByType(suites, suiteType);

        Suite? suite = GetSuite(endDate.Value, startDate.Value, suites);
        if (suite == null) return;

        decimal price = GetSpecialPrice();
        if (price == 0) return;
        else if (price < 0) price = suite.Price;

        Booking booking = new Booking(suite.Id, price, guest.Id, startDate.Value, endDate.Value);
        int newBookingID = _bookingServices.AddBooking(booking);
        Console.Clear();

        if (newBookingID > 0)
        {
            Console.WriteLine($"Booking succeeded! New booking ID is: {newBookingID}");
            Console.WriteLine("Remember to also register any additional foreign guests to this booking ID if needed...");
            Console.WriteLine("Also remember to manually check in...");
        }
        else
        {
            Console.WriteLine("Booking failed, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private Guest? GetGuest()
    {
        Console.Clear();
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
        Console.Clear();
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
        Console.Clear();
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

    private SuiteType? GetSuiteType()
    {
        Console.Clear();
        IEnumerable<SuiteType> suiteTypes = _suiteServices.GetSuiteTypes();

        while (true)
        {
            ShowSuiteTypes(suiteTypes);

            Console.WriteLine("Type the ID of the suite type the guest wants.");
            int option = UserInput.GetInt("Suite type ID (0 to cancel) >");
            if (option == 0) return null;

            foreach (SuiteType suiteType in suiteTypes)
            {
                if (option == suiteType.Id)
                    return suiteType;
            }
        }
    }

    private void ShowSuiteTypes(IEnumerable<SuiteType> suiteTypes)
    {
        foreach (SuiteType suiteType in suiteTypes)
        {
            Console.WriteLine($"(ID {suiteType.Id}) {suiteType.Name}");
        }
    }

    private Suite? GetSuite(DateTime endDate, DateTime startDate, List<Suite> suites)
    {
        Console.Clear();
        if (suites.Count == 0)
        {
            Console.WriteLine("No Suite found, try again");
            UserInput.WaitUntilKeyPress();
            return null;
        }

        while (true)
        {
            Console.WriteLine("Available suites: ");
            ShowSuites(suites);

            Console.WriteLine("Type the ID of suite you wish to book");
            Suite? suite = ChooseSuite(suites);
            return suite;
        }
    }

    private void ShowSuites(IEnumerable<Suite> suites)
    {
        foreach (Suite suite in suites)
        {
            Console.WriteLine($"({suite.Id}) Suite number: {suite.SuiteNumber}");
        }
    }

    private Suite? ChooseSuite(List<Suite> suites)
    {
        while (true)
        {
            int option = UserInput.GetInt("Suite ID (0 to cancel)>");
            if (option == 0) return null;

            foreach (Suite suite in suites)
            {
                if (suite.Id == option) return suite;
            }

            Console.WriteLine("Invalid choice, try again.");
        }
    }

    private List<Suite> TrimSuitesByType(List<Suite> suites, SuiteType desiredType)
    {
        List<Suite> trimmed = [];

        foreach (Suite suite in suites)
        {
            if (suite.SuiteType.Id == desiredType.Id && suite.SuiteType.Name == desiredType.Name)
                trimmed.Add(suite);
        }

        return trimmed;
    }


    private decimal GetSpecialPrice()
    {
        Console.Clear();
        while (true)
        {
            Console.WriteLine("Is the guest going to recieve a special price or standard price?");
            if (!UserInput.GetConfirmation("Special price?")) return -1m;

            Console.WriteLine("Type the special price the guest is supposed to recieve");
            decimal option = UserInput.GetInt("Special price (0 to cancel) >");

            return option;
        }
    }
}