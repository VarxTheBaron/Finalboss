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

    }
}