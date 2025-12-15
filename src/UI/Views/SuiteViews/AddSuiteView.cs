using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class AddSuiteView : ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;

    public AddSuiteView(string menuName, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        Console.Clear();
        Suite? suite = GetSuiteInfo();

        // Cancel if null is returned
        if (suite == null)
            return;

        int newID = _suiteServices.RegisterSuite(suite);

        if (newID > 0)
        {
            Console.WriteLine("Registration succeeded! new suite has ID: " + newID);
        }
        else
        {
            Console.WriteLine("Suite registration failed, try again.");
        }

        UserInput.WaitUntilKeyPress();

    }

    private Suite? GetSuiteInfo()
    {
        SuiteType? suiteType = GetSuiteType();
        if (suiteType == null) return null; // cancels view and goes back to previous menu

        PriceCategory? priceCategory = GetPriceCategory();
        if (priceCategory == null) return null; // cancels view and goes back to previous menu

        int suiteNumber = GetSuiteNumber();
        if (suiteNumber == 0) return null;

        int suiteCapacity = GetSuiteCapacity();
        if (suiteCapacity == 0) return null;

        Suite suite = new Suite(suiteType, priceCategory, suiteNumber, suiteCapacity);

        return suite;
    }

    private SuiteType? GetSuiteType()
    {
        // list available suite types and pick one or none to cancel
        List<SuiteType> suiteTypes = _suiteServices.GetSuiteTypes().ToList();

        while (true)
        {
            for (int i = 0; i < suiteTypes.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {suiteTypes[i].Name}");
            }

            Console.WriteLine("Type the number of the suite type you want the new suite to have.");
            int option = UserInput.GetInt("Suite type >");

            if (option == 0)
                return null;
            else if (option > 0 && option <= suiteTypes.Count)
                return suiteTypes[option - 1];
        }
    }

    private PriceCategory? GetPriceCategory()
    {
        // List available prices and pick one or none to cancel
        List<PriceCategory> priceCategories = _suiteServices.GetPriceCategories().ToList();

        while (true)
        {
            for (int i = 0; i < priceCategories.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {priceCategories[i].Price}");
            }

            Console.WriteLine("Type the number of the price category you want the new suite to have.");
            int option = UserInput.GetInt("Price category >");

            if (option == 0)
                return null;
            else if (option > 0 && option <= priceCategories.Count)
                return priceCategories[option - 1];
        }
    }

    private int GetSuiteNumber()
    {
        int suiteNumber = UserInput.GetInt("Suite number of new suite (0 to cancel) >");

        return suiteNumber;
    }

    private int GetSuiteCapacity()
    {
        int suiteCapacity = UserInput.GetInt("Suite capacity of new suite (0 to cancel) >");

        return suiteCapacity;
    }
}