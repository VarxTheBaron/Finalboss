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
    }
}