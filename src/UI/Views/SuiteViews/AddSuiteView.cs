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
        Suite suite = GetSuiteInfo();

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

    private Suite GetSuiteInfo()
    {
        SuiteType suiteType = GetSuiteType();
        PriceCategory priceCategory = GetPriceCategory();
        int suiteNumber = GetSuiteNumber();
        int suiteCapacity = GetSuiteCapacity();

        Suite suite = new Suite(suiteType, priceCategory, suiteNumber, suiteCapacity);

        return suite;
    }

    private SuiteType GetSuiteType()
    {
        return new SuiteType();
    }

    private PriceCategory GetPriceCategory()
    {
        return new PriceCategory();
    }

    private int GetSuiteNumber()
    {
        int suiteNumber = UserInput.GetInt("Suite number of new suite >");

        return suiteNumber;
    }

    private int GetSuiteCapacity()
    {
        int suiteCapacity = UserInput.GetInt("Suite capacity of new suite >");

        return suiteCapacity;
    }
}