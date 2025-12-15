using UI.Interfaces;

namespace UI;

class CheckInMenu : ISubMenu
{
    public string MenuName { get; set; }

    public CheckInMenu(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {

    }
}