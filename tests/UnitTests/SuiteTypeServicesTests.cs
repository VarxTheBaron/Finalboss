using Core.Services;
using UnitTests.Fakes;

namespace UnitTests;

public class SuiteTypeServicesTests
{
    [Theory]
    [InlineData("", false)]
    [InlineData("Standard", false)] // Standard exists in fake repo already
    [InlineData("NewTypeName", true)]
    public void SuiteTypeServices_Validates_SuiteType_Names_Before_Adding_To_Repository(string suiteTypeName, bool expected)
    {
        // Arrange
        FakeSuiteTypeRepository fakeRepo = new();
        SuiteTypeServices services = new(fakeRepo);

        // Act
        int newId = services.AddSuiteType(suiteTypeName);
        bool actual = newId != -1; // -1 = nothing added to repo

        // Assert
        Assert.Equal(expected, actual);
    }
}