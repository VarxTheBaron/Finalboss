using UI.Interfaces;

namespace UI;

class GuestManagementMenu : ISubMenu
{
    public string MenuName { get; set; }

    private ISubMenu[] _guestMenus;

    public GuestManagementMenu(string menuName, ISubMenu[] guestMenus)
    {
        MenuName = menuName;
        _guestMenus = guestMenus;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            ShowMenu();
            if (!ChooseMenu())
            {
                // returns to previous menu if the user presses 0 in this menu
                return;
            }
        }
    }

    private void ShowMenu()
    {
        for (int i = 0; i < _guestMenus.Length; i++)
        {
            Console.WriteLine($"{i + 1}) {_guestMenus[i].MenuName}");
        }
    }

    private bool ChooseMenu()
    {
        int option = UserInput.GetIntKey("Choose menu (0 to go back)>");
        bool continueMenuLoop = true;

        if (option <= 0)
        {
            continueMenuLoop = false;
        }
        else if (option <= _guestMenus.Length)
        {
            _guestMenus[option - 1].Run();
        }


        return continueMenuLoop;
    }
}