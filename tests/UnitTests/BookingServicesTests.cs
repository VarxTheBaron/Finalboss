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
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo);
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
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo);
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
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo);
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
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo);

        int suiteID = 1, responsibleGuestID = 0; // default ID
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
    public void BookingServices_Does_Not_Book_Same_Suite_Twice_At_The_Same_Time()
    {
        // Arrange
        FakeBookingRepository fakeRepo = new();
        FakeSuiteRepository fakeSuiteRepo = new();
        BookingServices services = new(fakeRepo, fakeRepo, fakeSuiteRepo);

        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(10);
        decimal price = 1000;
        Booking booking = new(1, price, 1, start, end);
        Booking futureBooking = new(1, price, 1, start.AddDays(5), end.AddDays(5));
        Booking furtherFutureBooking = new(1, price, 1, end, end.AddDays(5));

        // Act
        int bookingID = services.AddBooking(booking);
        int futureBookingID = services.AddBooking(futureBooking);
        int furtherFutureBookingID = services.AddBooking(furtherFutureBooking);

        // Assert
        // Console.WriteLine($"asserting true: bookingID {bookingID}");
        Assert.True(bookingID > 0);
        // Console.WriteLine($"asserting true: futureID {futureBookingID}");
        Assert.True(futureBookingID < 0);
        // Console.WriteLine($"asserting true: further future {furtherFutureBookingID}");
        Assert.True(furtherFutureBookingID > 0);
    }
}