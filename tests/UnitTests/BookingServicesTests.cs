using Core.Enums;
using Core.Models;
using Core.Services;
using UnitTests.Fakes;

namespace UnitTests;

public class BookingServicesTests
{
    [Fact]
    public void BookingServices_Does_Not_Allow_Negative_Prices()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);
        int oldBookingCount = fakeRepo.bookings.Count;

        int suiteID = 1, responsibleGuestID = 1;
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(10);
        decimal price = -100;

        Booking myBooking = new(suiteID, price, responsibleGuestID, start, end);

        // Act
        int newID = services.AddBooking(myBooking);
        int newBookingCount = fakeRepo.bookings.Count;

        // Asset
        Assert.True(newID < 0);
        Assert.Equal(oldBookingCount, newBookingCount);
    }

    [Fact]
    public void BookingServices_Validates_Start_And_End_of_Booking()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);
        int oldBookingCount = fakeRepo.bookings.Count;

        int suiteID = 1, responsibleGuestID = 1;
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(-10);
        decimal price = 1000;

        Booking myBooking = new(suiteID, price, responsibleGuestID, start, end);

        // Act        
        int newID = services.AddBooking(myBooking);
        int newBookingCount = fakeRepo.bookings.Count;

        // Assert
        Assert.True(newID < 0);
        Assert.Equal(oldBookingCount, newBookingCount);
    }

    [Fact]
    public void BookingServices_Disallows_Booking_Non_Existant_Suites()
    {
        // Arrange    
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);
        int oldBookingCount = fakeRepo.bookings.Count;

        //Register suites
        fakeSuiteRepo.RegisterSuite(new Suite(new SuiteType("Standard"), new PriceCategory(500m), 1, 1));
        fakeSuiteRepo.RegisterSuite(new Suite(new SuiteType("Standard"), new PriceCategory(500m), 2, 1));

        // suiteID is set to ridonkulous so it shouldn't ever work
        int suiteID = int.MaxValue, responsibleGuestID = 1;
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(10);
        decimal price = 1000;

        Booking myBooking = new(suiteID, price, responsibleGuestID, start, end);

        // Act
        int newID = services.AddBooking(myBooking);
        int newBookingCount = fakeRepo.bookings.Count;

        // Assert
        Assert.True(newID < 0);
        Assert.Equal(oldBookingCount, newBookingCount);
    }

    [Fact]
    public void BookingServices_Checks_If_Guest_Is_Already_Reigstered_On_A_Booking()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        int suiteID = 1, responsibleGuestID = 1;
        DateTime start = DateTime.Today.AddDays(10);
        DateTime end = start.AddDays(10);
        decimal price = 1000;

        Booking myBooking = new(suiteID, price, responsibleGuestID, start, end);
        int bookingID = services.AddBooking(myBooking);

        // Act
        int oldGuestCount = fakeRepo.guestsBookings.Count;
        bool actual = services.AddGuestToBooking(bookingID, responsibleGuestID); // ReponsibleGuestID should've been added from adding the booking

        // Assert
        Assert.Equal(oldGuestCount, fakeRepo.guestsBookings.Count);
        Assert.False(actual);
    }

    [Fact]
    public void BookingServices_Does_Not_Allow_Double_Bookings()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        DateTime start = DateTime.Today.AddDays(20);
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        Booking futureBooking = new(1, price, 1, start.AddDays(5), end.AddDays(5));
        Booking booking = new(1, price, 1, start, end);
        Booking furtherFutureBooking = new(1, price, 1, end.AddDays(5), end.AddDays(10));

        // Act
        int futureBookingID = services.AddBooking(futureBooking);
        int bookingID = services.AddBooking(booking);
        int furtherFutureBookingID = services.AddBooking(furtherFutureBooking);

        // Assert
        Assert.True(futureBookingID > 0);
        Assert.False(bookingID > 0);
        Assert.True(furtherFutureBookingID > 0);
    }

    [Fact]
    public void BookingServices_Caps_Guest_Registration_At_Suite_Capacity()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        DateTime start = DateTime.Today.AddDays(20);
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        Booking booking = new(1, price, 1, start, end);
        int bookingID = services.AddBooking(booking);

        // Act;
        bool actual = services.AddGuestToBooking(bookingID, 2);

        // Assert
        Assert.False(actual);
    }

    [Fact]
    public void BookingServices_Does_Not_Allow_Non_Existant_Guests_To_Book()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        DateTime start = DateTime.Today.AddDays(20);
        DateTime end = start.AddDays(10);
        decimal price = 1000;

        // Act
        int guestID = int.MaxValue; // shouldn't be allowed
        Booking booking = new(1, price, guestID, start, end);
        int bookingID = services.AddBooking(booking);

        // Assert
        Assert.Equal(-1, bookingID);
    }

    [Fact]
    public void BookingServices_Does_Not_Allow_Non_Existant_Guests_To_Be_Added_To_Booking()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        DateTime start = DateTime.Today.AddDays(20);
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        int suiteID = 2; // suite 2 has a capacity of 2 in fake repo
        Booking booking = new(suiteID, price, 1, start, end);
        int bookingID = services.AddBooking(booking);

        // Act
        bool actual = services.AddGuestToBooking(bookingID, int.MaxValue);

        // Assert
        Assert.False(actual);
    }

    [Fact]
    public void BookingServices_Checks_In_Correctly()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        int timeoffsethours = 0;
        int timeoffsetDays = 20;
        if (DateTime.Now.Hour < 15) // 15 = check in hour
        {
            timeoffsethours = 15 - DateTime.Now.Hour;
        }
        timeoffsethours += timeoffsetDays * 24;
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository, timeoffsethours);

        DateTime start = DateTime.Today.AddDays(timeoffsetDays);
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        Booking booking = new(1, price, 1, start, end);
        int bookingID = services.AddBooking(booking);

        // Act
        bool actual = services.CheckIn(bookingID);

        // Assert
        Assert.Equal(BookingStatus.CheckedIn, fakeRepo.GetBookingByID(bookingID).BookingStatus);
        Assert.True(actual);
    }

    [Fact]
    public void BookingServices_Checks_Out_Properly()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        DateTime start = DateTime.Today.AddDays(20);
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        Booking booking = new(1, price, 1, start, end);
        int bookingID = services.AddBooking(booking);

        // Act
        bool checkoutBeforeCheckingIn = services.CheckOut(bookingID);
        // set directly if test is run before 3 o' clock (you can't check in before that)
        fakeRepo.GetBookingByID(bookingID).BookingStatus = BookingStatus.CheckedIn;
        bool checkout = services.CheckOut(bookingID);

        // Assert
        Assert.False(checkoutBeforeCheckingIn);
        Assert.True(checkout);
        Assert.Equal(BookingStatus.CheckedOut, fakeRepo.GetBookingByID(bookingID).BookingStatus);
    }

    [Fact]
    public void BookingServices_Cancels_Bookings()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        DateTime start = DateTime.Today.AddDays(20);
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        Booking booking = new(1, price, 1, start, end);
        int bookingID = services.AddBooking(booking);

        // Act
        bool cancelation = services.CancelBooking(bookingID);

        // Assert
        Assert.True(cancelation);
        Assert.Equal(BookingStatus.Canceled, fakeRepo.GetBookingByID(bookingID).BookingStatus);
    }

    [Fact]
    public void BookingServices_Only_Cancels_Booked_Bookings()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        int timeoffsethours = 0;
        if (DateTime.Now.Hour < 15) // 15 = check in hour
        {
            timeoffsethours = 15 - DateTime.Now.Hour;
        }
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository, timeoffsethours);

        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        Booking booking = new(1, price, 1, start, end);
        int bookingID = services.AddBooking(booking);

        // Act
        services.CheckIn(bookingID);
        bool cancelcation = services.CancelBooking(bookingID);

        // Assert
        Assert.False(cancelcation);
    }

    [Fact]
    public void BookingServices_Removes_Guest_From_Booking_Correctly()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        FakeGuestRepository fakeGuestRepository = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo, fakeGuestRepository);

        DateTime start = DateTime.Today.AddDays(20);
        DateTime end = start.AddDays(10);
        int responsibleGuestID = 1;
        int additionalGuestID = 2;
        int suiteID = 2;
        decimal price = 1000;
        Booking booking = new(suiteID, price, responsibleGuestID, start, end);
        int bookingID = services.AddBooking(booking);
        services.AddGuestToBooking(bookingID, additionalGuestID);

        // Act
        bool removeResponsibleGuest = services.RemoveGuestFromBooking(bookingID, responsibleGuestID);
        bool removeAdditionalGuest = services.RemoveGuestFromBooking(bookingID, additionalGuestID);
        bool removeNonExistantGuest = services.RemoveGuestFromBooking(bookingID, int.MaxValue);

        // Assert
        Assert.Single(fakeRepo.guestsBookings);
        Assert.False(removeResponsibleGuest);
        Assert.True(removeAdditionalGuest);
        Assert.False(removeNonExistantGuest);
    }
}