using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class AvailableSuitesView : ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;

    private string _header;
    private string _dateFormat = "yyyyMMdd";

    public AvailableSuitesView(string menuName, string header, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _header = header;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        DateTime? toDate = GetToDate();
        if (toDate == null) return;


        List<Suite> suites = _suiteServices.GetAvailableSuites(toDate.Value).ToList();
        Console.Clear();

        Console.WriteLine(_header);
        ConsoleOutput.ShowSuites(suites);
        Console.WriteLine(_header);
        Console.WriteLine();

        UserInput.WaitUntilKeyPress();
    }

    private DateTime? GetToDate()
    {
        while (true)
        {
            Console.Clear();
            DateTime toDate;

            string input = UserInput.GetString(_dateFormat + " (0 to cancel) >");
            if (input == "0") return null;

            if (DateTime.TryParseExact(input, _dateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out toDate))
            {
                if (toDate >= DateTime.Today)
                    return toDate;
            }
        }
    }
}