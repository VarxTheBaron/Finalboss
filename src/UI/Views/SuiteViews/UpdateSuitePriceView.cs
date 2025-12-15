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
    }
}