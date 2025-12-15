using UI.Interfaces;

namespace UI;

class UnbookingMenu : ISubMenu
{
    public string MenuName { get; set; }

    public UnbookingMenu(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {

    }
}