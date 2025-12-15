using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class UpdateSuitePriceView : UpdateSuite, ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;
    private PriceCategoryServices _priceCategoryServices;

    public UpdateSuitePriceView(string menuName, SuiteServices suiteServices, PriceCategoryServices priceCategoryServices)
    {
        MenuName = menuName;
        _suiteServices = suiteServices;
        _priceCategoryServices = priceCategoryServices;
    }

    public void Run()
    {
        List<Suite> suites = _suiteServices.GetAllSuites().ToList();
        List<PriceCategory> priceCategories = _priceCategoryServices.GetAllPriceCategories().ToList();

        ShowSuites(suites);

        int suiteID = ChooseSuite(suites);
        if (suiteID == 0) return;

        PriceCategory? priceCategory = ChooseNewPriceCategory(priceCategories);
        if (priceCategory == null) return;

        bool successChange = _suiteServices.UpdateSuitePrice(suiteID, priceCategory);

        if (successChange)
        {
            Console.WriteLine("Successfully changed price category!");
        }
        else
        {
            Console.WriteLine("Price change failed, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private PriceCategory? ChooseNewPriceCategory(List<PriceCategory> priceCategories)
    {
        while (true)
        {
            ShowPriceCategories(priceCategories);

            Console.WriteLine("Type ID of price category you want to change to");
            int option = UserInput.GetInt("price category ID (0 to cancel)>");

            if (option == 0) return null;

            foreach (PriceCategory pc in priceCategories)
            {
                if (option == pc.Id) return pc;
            }
        }
    }

    private void ShowPriceCategories(List<PriceCategory> priceCategories)
    {
        foreach (PriceCategory pc in priceCategories)
        {
            Console.WriteLine($"(ID {pc.Id}) {pc.Price}");
        }
    }
}