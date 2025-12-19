using UI;
using UI.Interfaces;
using MySql.Data.MySqlClient;
using System.Data;
using Core.Services;
using InfraStructure.DB;
using UI.Views.GuestViews;
using UI.Views.SuiteViews;
using UI.Views.BookingViews;
using UI.Views.ReviewViews;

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
        SqlGuestRepository sqlGuestRepository = new SqlGuestRepository(db);
        SqlSuiteRepository sqlSuiteRepository = new SqlSuiteRepository(db);
        SqlSuiteTypeRepository sqlSuiteTypeRepository = new SqlSuiteTypeRepository(db);
        SqlPriceCategoryRepository sqlPriceCategoryRepository = new SqlPriceCategoryRepository(db);
        SqlGuestBookingRepository sqlGuestBookingRepository = new SqlGuestBookingRepository(db);
        SqlBookingRepository sqlBookingRepository = new SqlBookingRepository(db, sqlGuestBookingRepository);
        SqlReviewRepository sqlReviewRepository = new SqlReviewRepository(db);

        GuestServices guestServices = new(sqlGuestRepository);
        SuiteServices suiteServices = new(sqlSuiteRepository, sqlSuiteTypeRepository, sqlPriceCategoryRepository);
        SuiteTypeServices suiteTypeServices = new(sqlSuiteTypeRepository);
        PriceCategoryServices priceCategoryServices = new(sqlPriceCategoryRepository);
        BookingServices bookingServices = new(sqlBookingRepository, sqlGuestBookingRepository, sqlSuiteRepository, sqlGuestRepository, 10);
        ReviewServices reviewServices = new(sqlReviewRepository, sqlBookingRepository);

        ISubMenu[] subMenus = [new CheckInView("Check in", bookingServices, guestServices, suiteServices),
            new CheckOutView("Check out", bookingServices, guestServices, suiteServices, reviewServices),
            SetUpBookingMenu(bookingServices, guestServices, suiteServices),
            SetUpSuiteMenu(suiteServices, suiteTypeServices, priceCategoryServices),
            SetupGuestManagementMenu(guestServices),
            SetUpReviewMenu(reviewServices),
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

        IDbConnection conn = new MySqlConnection(connectionString);

        conn.Open();

        return conn;
    }

    private static SecondaryMenu SetupGuestManagementMenu(GuestServices services)
    {
        ISubMenu guestRegMenu = new GuestRegistrationView("Register guest", services);
        ISubMenu viewAllGuests = new AllGuestsView("View all registered guests", services);
        ISubMenu viewCheeckedInGuests = new CheckedInGuestsView("View all checked in guests", services);
        ISubMenu viewLateGuests = new LateGuestsView("View guests that has not checked in yet", services);
        ISubMenu vieWDueCheckouts = new DueCheckoutGuestsView("View guests that has not checked out yet", services);

        ISubMenu[] guestMenus = [guestRegMenu, viewAllGuests, viewCheeckedInGuests, viewLateGuests, vieWDueCheckouts];

        return new SecondaryMenu("Guest management", guestMenus);
    }

    private static SecondaryMenu SetUpSuiteMenu(SuiteServices suiteServices, SuiteTypeServices suiteTypeServices, PriceCategoryServices priceCategoryServices)
    {
        ISubMenu addSuiteView = new AddSuiteView("Register new suite", suiteServices);
        ISubMenu updateSuiteNumberView = new UpdateSuiteNumberView("Update suite number of specific suite", suiteServices);
        ISubMenu updateSuiteCapacityView = new UpdateSuiteCapacityView("Update capacity of suites", suiteServices);
        ISubMenu updateSuiteTypeView = new UpdateSuiteTypeView("Update suite type of suite", suiteServices, suiteTypeServices);
        ISubMenu updateSuitePriceView = new UpdateSuitePriceView("Update price of suite", suiteServices, priceCategoryServices);
        ISubMenu occupiedSuitesView = new OccupiedSuitesView("See currently occupied suites", "--- Occupied suies ---", suiteServices);
        ISubMenu availableSuitesView = new AvailableSuitesView("See currently available suites", "--- Available suites ---", suiteServices);

        ISubMenu[] suiteMenus = [addSuiteView, updateSuiteNumberView, updateSuiteCapacityView, updateSuiteTypeView, updateSuitePriceView, occupiedSuitesView, availableSuitesView];

        return new SecondaryMenu("Suite Management", suiteMenus);
    }

    private static SecondaryMenu SetUpBookingMenu(BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices)
    {
        ISubMenu createBookingView = new CreateBookingView("Make a booking", bookingServices, guestServices, suiteServices);
        ISubMenu cancelBookingView = new CancelBookingView("Cancel booking", bookingServices, guestServices, suiteServices);
        ISubMenu overiew = new SecondaryMenu("Bookings overview", SetUpBookingsOverview(bookingServices, guestServices, suiteServices));

        ISubMenu[] bookingMenus = [createBookingView, cancelBookingView, overiew];

        return new SecondaryMenu("Booking menu", bookingMenus);
    }

    private static ISubMenu[] SetUpBookingsOverview(BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices)
    {

        ISubMenu lateCheckins = new LateCheckInView("View late checkin", "--- Late check ins ---", bookingServices, guestServices, suiteServices);
        ISubMenu currentlyCheckedInView = new CurrentlyCheckedInView("View currently checked in bookings", "--- Currently checked in ---", bookingServices, guestServices, suiteServices);
        ISubMenu futureBookingsView = new FutureBookingsView("View all future bookings", "--- Future bookings ---", bookingServices, guestServices, suiteServices);
        ISubMenu missedBookingsView = new MissedBookingsView("View missed bookings", "--- Missed bookings ---", bookingServices, guestServices, suiteServices);


        ISubMenu[] overviews = [currentlyCheckedInView, lateCheckins, missedBookingsView, futureBookingsView];

        return overviews;
    }

    private static SecondaryMenu SetUpReviewMenu(ReviewServices reviewServices)
    {
        ISubMenu averageScoreView = new AverageScoreView("See hotel average score", "--- Hotel average score ---", reviewServices);
        ISubMenu averageScoreBetweenDatesView = new AverageScoreBetweenDatesView("See hotel average score between dates", "--- Hotel average score ---", reviewServices);
        ISubMenu reviewsBetweenDatesView = new ReviewsBetweenDatesView("See reviews between dates", "--- Reviews ---", reviewServices);

        ISubMenu[] reviewViews = [averageScoreView, averageScoreBetweenDatesView, reviewsBetweenDatesView];

        return new SecondaryMenu("Review menu", reviewViews);
    }
}