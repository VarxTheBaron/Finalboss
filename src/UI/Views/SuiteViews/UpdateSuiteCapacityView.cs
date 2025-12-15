using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class UpdateSuiteCapacityView : ISubMenu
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

        while (true)
        {
            ShowSuites(suites);

            int suiteID = ChooseSuite();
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
        }
    }

    private void ShowSuites(List<Suite> suites)
    {
        for (int i = 0; i < suites.Count; i++)
        {
            Console.WriteLine($"(ID {suites[i].Id}) Suite number: {suites[i].SuiteNumber} - current capacity: {suites[i].SuiteCapacity}");
        }
    }

    private int ChooseSuite()
    {
        Console.WriteLine("Type ID of the suite you want to update the capacity of.");
        return UserInput.GetInt("Suite ID (0 to cancel) >");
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