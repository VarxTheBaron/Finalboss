using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class UpdateSuiteNumberView : UpdateSuite, ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;

    public UpdateSuiteNumberView(string menuName, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        List<Suite> suites = _suiteServices.GetAllSuites().ToList();

        ShowSuites(suites);

        int suiteID = ChooseSuite(suites);
        if (suiteID == 0) return;

        int newSuiteNumber = GetNewSuiteNumber();
        if (newSuiteNumber == 0) return;

        bool successChange = _suiteServices.UpdateSuiteNumber(suiteID, newSuiteNumber);

        if (successChange)
        {
            Console.WriteLine($"Successfully changed suite number of suite {suiteID} to {newSuiteNumber}");
        }
        else
        {
            Console.WriteLine("Suite number update failed, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private int GetNewSuiteNumber()
    {
        while (true)
        {
            Console.WriteLine("Type the new suite number");

            int option = UserInput.GetInt("New suite number (0 to cancel) >");

            if (option < 0)
            {
                Console.WriteLine("Suite number must be above 0");
            }
            else
            {
                return option;
            }
        }
    }
}