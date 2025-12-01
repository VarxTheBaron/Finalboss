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

    [Fact]
    public void Guest_Cannot_Have_Null_Social_Security_Number()
    {
        // Arange
        Guest guest = new Guest("Sven Svensson", "19801122", "0701234567", "sven@svensson.se");

        // Act
        string oldSSN = guest.SocialSecurityNumber;
        guest.SocialSecurityNumber = "";

        // Assert
        Assert.Equal(oldSSN, guest.SocialSecurityNumber);
    }

    [Fact]
    public void Guest_Cannot_Have_Null_Phone()
    {
        // Arange
        Guest guest = new Guest("Sven Svensson", "19801122", "0701234567", "sven@svensson.se");

        // Act
        string oldPhone = guest.Phone;
        guest.Phone = "";

        // Assert
        Assert.Equal(oldPhone, guest.Phone);
    }

    [Theory]
    [InlineData("svenATsvensson.com")]
    [InlineData("")]
    public void Guest_Validates_Email_Before_Setting_Field(string email)
    {
        // Arange
        Guest guest = new Guest("Sven Svensson", "19801122", "0701234567", "correct@email.com");

        // Act
        string oldEmail = guest.Email;
        guest.Email = email;

        // Assert
        Assert.Equal(oldEmail, guest.Email);
    }
}
