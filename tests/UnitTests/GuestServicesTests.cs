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
        Assert.True(id1 == 1);
        Assert.True(id2 < 0);
    }
}