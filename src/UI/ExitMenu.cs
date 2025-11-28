namespace UI;

class ExitMenu : ISubMenu
{
    public string MenuName { get; set; }

    public ExitMenu(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {

    }
}