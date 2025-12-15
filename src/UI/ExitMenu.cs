using UI.Interfaces;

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
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Are you sure you want to exit?");
            string choice = UserInput.GetStringKey("(y/n) >");
            if (choice == "y")
            {
                Environment.Exit(0);
            }
            else if (choice == "n")
            {
                return;
            }
        }
    }
}