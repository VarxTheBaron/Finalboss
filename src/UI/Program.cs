using UI;
using MySql.Data.MySqlClient;
using System.Data;

internal class Program
{
    private static void Main(string[] args)
    {
        using IDbConnection db = ConnectToDB();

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

    private static IDbConnection ConnectToDB()
    {
        string connectionString;

        if (System.Diagnostics.Debugger.IsAttached)
            connectionString = File.ReadAllText("../../../../../ConnectionInfo.txt");
        else
            connectionString = File.ReadAllText("../../ConnectionInfo.txt");

        return new MySqlConnection(connectionString);
    }
}