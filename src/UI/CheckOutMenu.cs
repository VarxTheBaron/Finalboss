using UI.Interfaces;

namespace UI;

class CheckOutMenu : ISubMenu
{
    public string MenuName { get; set; }

    public CheckOutMenu(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {

    }
}