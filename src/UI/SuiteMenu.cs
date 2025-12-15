using UI.Interfaces;

namespace UI;

class SuiteMenu : ISubMenu
{
    public string MenuName { get; set; }

    public SuiteMenu(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {

    }
}