using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class UpdateSuiteTypeView : UpdateSuite, ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;
    private SuiteTypeServices _suiteTypeServices;

    public UpdateSuiteTypeView(string menuName, SuiteServices suiteServices, SuiteTypeServices suiteTypeServices)
    {
        MenuName = menuName;
        _suiteServices = suiteServices;
        _suiteTypeServices = suiteTypeServices;
    }

    public void Run()
    {
        List<Suite> suites = _suiteServices.GetAllSuites().ToList();

        ShowSuites(suites);

        int suiteID = ChooseSuite(suites);
        if (suiteID == 0) return;
    }
}