using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class UpdateSuiteCapacityView : UpdateSuite, ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;

    public UpdateSuiteCapacityView(string menuName, SuiteServices suiteServices)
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

        int newCapacity = GetNewCapacity(suiteID);
        if (newCapacity == 0) return;

        bool successChange = _suiteServices.UpdateSuiteCapacity(suiteID, newCapacity);

        if (successChange)
        {
            Console.WriteLine($"Successfully changed capacity of suite {suiteID} to {newCapacity}");
        }
        else
        {
            Console.WriteLine("Suite capacity update failed, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private int GetNewCapacity(int suiteID)
    {
        while (true)
        {
            Console.WriteLine("Type the new capacity of suite with ID " + suiteID);

            int option = UserInput.GetInt("New Capacity (0 to cancel) >");

            if (option < 0)
            {
                Console.WriteLine("Suite capacity must be above 0");
            }
            else
            {
                return option;
            }
        }
    }
}