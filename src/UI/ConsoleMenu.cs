using UI.Interfaces;

namespace UI;

class ConsoleMenu : IMenu
{
    private ISubMenu[] _submenus;
    private string _menuHead;

    public ConsoleMenu(ISubMenu[] submenus, string menuHead)
    {
        _submenus = submenus;
        _menuHead = menuHead;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            ShowMenu();
            ChooseMenu();
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine(_menuHead);
        for (int i = 0; i < _submenus.Length; i++)
        {
            Console.WriteLine($"{i + 1}) {_submenus[i].MenuName}");
        }
    }

    private void ChooseMenu()
    {
        int option = UserInput.GetIntKey(">") - 1;
        if (option >= 0 && option < _submenus.Length)
        {
            _submenus[option].Run();
        }
    }
}