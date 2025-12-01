using Core.Models;

namespace UnitTests;

public class GuestTests
{
    [Fact]
    public void Guest_Cannot_Have_Null_Name()
    {
        // Arange
        Guest guest = new Guest("Sven Svensson", "19801122", "0701234567", "sven@svensson.se");

        // Act
        string oldName = guest.Name;
        guest.Name = "";

        // Assert
        Assert.Equal(oldName, guest.Name);
    }
}
