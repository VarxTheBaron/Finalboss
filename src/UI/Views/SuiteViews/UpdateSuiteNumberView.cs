using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class UpdateSuiteNumberView : UpdateSuite, ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;

    public UpdateSuiteNumberView(string menuName, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _suiteServices = suiteServices;
    }

    public void Run()
    {

    }
}