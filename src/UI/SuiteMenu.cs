using UI.Interfaces;

namespace UI;

class SuiteMenu : ISubMenu
{
    public string MenuName { get; set; }

    private ISubMenu[] _suiteMenus;
    public SuiteMenu(string menuName, ISubMenu[] suiteMenus)
    {
        MenuName = menuName;
        _suiteMenus = suiteMenus;
    }

    public void Run()
    {

    }
}