using Core.Models;
using Core.Services;
using UnitTests.Fakes;

namespace UnitTests;

public class GuestServicesTests
{
    [Fact]
    public void GuestServices_Does_Not_Register_Same_Guest_Twice()
    {
        // Arrange
        FakeGuestRepository fakeRepo = new();
        GuestServices guestServices = new(fakeRepo);

        // Act
        int guestsToAdd = 2;
        for (int i = 0; i < guestsToAdd; i++)
        {
            guestServices.RegisterGuest("Gustav Kristersson", "19800101-0420", "0701234567", "krister@kapten.se");
        }

        // Assert
        Assert.False(fakeRepo.guests.Count == guestsToAdd);
    }

    [Fact]
    public void GuestServices_Returns_Correct_Value_At_Registration()
    {
        // Arrange    
        FakeGuestRepository fakeRepo = new();
        GuestServices guestServices = new(fakeRepo);

        // Act
        int id1 = guestServices.RegisterGuest("Krister Gustavsson", "19800101-1337", "0701234567", "gustav@katten.se");
        int id2 = guestServices.RegisterGuest("Krister Gustavsson", "19800101-1337", "0701234567", "gustav@katten.se");

        // Assert
        Assert.True(id1 > 1);
        Assert.True(id2 < 0);
    }

    [Theory]
    [InlineData("", "", "", "", false)]
    [InlineData("Correct Name", "0000000", "0701234567", "correct@email.com", false)]
    [InlineData("Correct Name", "19800101-1010", "abcNumberOOgaBooga", "correct@email.com", false)]
    [InlineData("Correct Name", "19800101-1010", "0701234567", "incorrectATemail.com", false)]
    [InlineData("Correct Name", "19800101-1010", "0701234567", "correct@email.com", true)]
    [InlineData("Correct Name", "19800101-1010", "", "", true)]
    public void GuestServices_Validates_Guest_Data_Before_Registering(string name, string ssn, string phone, string email, bool expected)
    {
        // Arrange    
        FakeGuestRepository fakeRepo = new();
        GuestServices guestServices = new(fakeRepo);

        // Act
        int oldGuestCount = fakeRepo.guests.Count;
        guestServices.RegisterGuest(name, ssn, phone, email);
        bool actual = fakeRepo.guests.Count > oldGuestCount;

        // Assert
        Assert.Equal(expected, actual);
    }
}