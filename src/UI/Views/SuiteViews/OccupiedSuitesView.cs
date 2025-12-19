using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.SuiteViews;

public class OccupiedSuitesView : ISubMenu
{
    public string MenuName { get; set; }

    private SuiteServices _suiteServices;

    private string _header;

    public OccupiedSuitesView(string menuName, string header, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _header = header;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        List<Suite> suites = _suiteServices.GetOccupiedSuites().ToList();
        Console.Clear();

        Console.WriteLine(_header);
        ConsoleOutput.ShowSuites(suites);
        Console.WriteLine(_header);
        Console.WriteLine();

        UserInput.WaitUntilKeyPress();
    }
}