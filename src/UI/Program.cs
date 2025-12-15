using UI;
using UI.Interfaces;
using MySql.Data.MySqlClient;
using System.Data;
using Core.Services;
using InfraStructure.DB;
using UI.Views.GuestViews;
using UI.Views.SuiteViews;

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
        GuestServices guestServices = new(new SqlGuestRepository(db));
        SuiteServices suiteServices = new(new SqlSuiteRepository(db), new SqlSuiteTypeRepository(db), new SqlPriceCategoryRepository(db));

        ISubMenu[] subMenus = [new CheckInMenu("Check in"),
            new CheckOutMenu("Check out"),
            new BookingMenu("Make booking"),
            new UnbookingMenu("Cancel booking"),
            SetUpSuiteMenu(suiteServices),
            SetupGuestManagementMenu(guestServices),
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

    private static SecondaryMenu SetupGuestManagementMenu(GuestServices services)
    {
        GuestRegistrationView guestRegMenu = new GuestRegistrationView("Register guest", services);
        ViewAllGuests viewAllGuests = new ViewAllGuests("View all registered guests", services);
        ViewCheckedInGuests viewCheeckedInGuests = new ViewCheckedInGuests("View all checked in guests", services);
        ViewLateGuests viewLateGuests = new ViewLateGuests("View guests that has not checked in yet", services);
        VieWDueCheckouts vieWDueCheckouts = new VieWDueCheckouts("View guests that has not checked out yet", services);

        ISubMenu[] guestMenus = [guestRegMenu, viewAllGuests, viewCheeckedInGuests, viewLateGuests, vieWDueCheckouts];

        return new SecondaryMenu("Guest management", guestMenus);
    }

    private static SecondaryMenu SetUpSuiteMenu(SuiteServices services)
    {
        AddSuiteView addSuiteView = new AddSuiteView("Register new suite", services);
        ISubMenu updateSuiteNumberView = new UpdateSuiteNumberView("Update suite number of specific suite", services);
        UpdateSuiteCapacityView updateSuiteCapacityView = new UpdateSuiteCapacityView("Update capacity of suites", services);

        ISubMenu[] suiteMenus = [addSuiteView, updateSuiteNumberView, updateSuiteCapacityView];

        return new SecondaryMenu("Suite Management", suiteMenus);
    }
}