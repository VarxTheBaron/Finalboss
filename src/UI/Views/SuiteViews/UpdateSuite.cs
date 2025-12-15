using Core.Models;

namespace UI.Views.SuiteViews;

public abstract class UpdateSuite
{
    protected void ShowSuites(List<Suite> suites)
    {
        for (int i = 0; i < suites.Count; i++)
        {
            Console.WriteLine($"(ID {suites[i].Id}) Suite number: {suites[i].SuiteNumber} - current capacity: {suites[i].SuiteCapacity}");
        }
    }

    protected int ChooseSuite()
    {
        Console.WriteLine("Type ID of the suite you want to edit");
        return UserInput.GetInt("Suite ID (0 to cancel) >");
    }
}