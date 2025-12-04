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
}