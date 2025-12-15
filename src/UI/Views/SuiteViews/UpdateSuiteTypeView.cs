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
        List<SuiteType> suiteTypes = _suiteTypeServices.GetAllSuiteTypes().ToList();

        ShowSuites(suites);

        int suiteID = ChooseSuite(suites);
        if (suiteID == 0) return;

        SuiteType? newSuiteType = ChooseNewSuiteType(suiteTypes);
        if (newSuiteType == null) return;

        bool successChange = _suiteServices.UpdateSuiteType(suiteID, newSuiteType);

        if (successChange)
        {
            Console.WriteLine("Successfully changed suitetype!");
        }
        else
        {
            Console.WriteLine("Suite type change failed, try again.");
        }

        UserInput.WaitUntilKeyPress();
    }

    private SuiteType? ChooseNewSuiteType(List<SuiteType> suiteTypes)
    {
        while (true)
        {
            ShowSuiteTypes(suiteTypes);

            Console.WriteLine("Type ID suite type you want to change to");
            int option = UserInput.GetInt("Suite type ID (0 to cancel)>");

            if (option == 0) return null;

            foreach (SuiteType st in suiteTypes)
            {
                if (option == st.Id) return st;
            }
        }
    }

    private void ShowSuiteTypes(List<SuiteType> suiteTypes)
    {
        foreach (SuiteType st in suiteTypes)
        {
            Console.WriteLine($"(ID {st.Id}) {st.Name}");
        }
    }
}