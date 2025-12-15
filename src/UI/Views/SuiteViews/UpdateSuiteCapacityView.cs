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

    }
}