using UI;

internal class Program
{
    private static void Main(string[] args)
    {
        IMenu mainMenu = new ConsoleMenu(SetUpSubMenus(), "Hotel Management Program");

        mainMenu.Run();
    }

    private static ISubMenu[] SetUpSubMenus()
    {
        ISubMenu[] subMenus = [new CheckInMenu("Check in"),
            new CheckOutMenu("Check out"),
            new BookingMenu("Make booking"),
            new UnbookingMenu("Cancel booking"),
            new SuiteMenu("Suite management"),
            new GuestRegistrationMenu("Guest registration"),
            new ExitMenu("Exit program")];

        return subMenus;
    }
}