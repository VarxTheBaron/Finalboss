using Core.Models;

namespace UI.Views.SuiteViews;

public abstract class UpdateSuite
{
    protected void ShowSuites(List<Suite> suites)
    {
        for (int i = 0; i < suites.Count; i++)
        {
            Console.WriteLine($"(ID {suites[i].Id}) Suite number: {suites[i].SuiteNumber} - capacity: {suites[i].SuiteCapacity} - type: {suites[i].SuiteType.Name} - price: {suites[i].Price}");
        }
    }

    protected int ChooseSuite(List<Suite> suites)
    {
        int option = 0;

        while (true)
        {
            Console.WriteLine("Type ID of the suite you want to edit");
            option = UserInput.GetInt("Suite ID (0 to cancel) >");

            foreach (Suite suite in suites)
            {
                if (option == suite.Id || option == 0) return option;
                else Console.WriteLine("You must type a correct suite ID!");
            }
        }
    }
}