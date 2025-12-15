using UI;
using UI.Interfaces;
using MySql.Data.MySqlClient;
using System.Data;
using Core.Services;
using InfraStructure.DB;
using UI.Views.GuestViews;

internal class Program
{
    private static void Main(string[] args)
    {
        using IDbConnection db = ConnectToDB();

        IMenu mainMenu = new ConsoleMenu(SetUpSubMenus(db), "Hotel Management Program");

        mainMenu.Run();
    }

    private static ISubMenu[] SetUpSubMenus(IDbConnection db)
    {
        ISubMenu[] subMenus = [new CheckInMenu("Check in"),
            new CheckOutMenu("Check out"),
            new BookingMenu("Make booking"),
            new UnbookingMenu("Cancel booking"),
            new SuiteMenu("Suite management"),
            SetupGuestManagementMenu(db),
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

    private static GuestManagementMenu SetupGuestManagementMenu(IDbConnection db)
    {
        GuestRegistrationMenu guestRegMenu = new("Register guest", new GuestServices(new SqlGuestRepository(db)));
        ViewAllGuests viewAllGuests = new ViewAllGuests("View all registered guests", new GuestServices(new SqlGuestRepository(db)));

        ISubMenu[] guestMenus = [guestRegMenu, viewAllGuests];

        return new GuestManagementMenu("Guest management", guestMenus);
    }
}