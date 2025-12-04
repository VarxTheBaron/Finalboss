using Core.Models;
using Core.Services;
using UnitTests.Fakes;

namespace UnitTests;

public class SuiteServicesTests
{
    [Fact]
    public void SuiteServices_Validates_Suites_Before_Registration()
    {
        // Arrange
        FakeSuiteRepository fakeRepo = new();
        SuiteServices services = new SuiteServices(fakeRepo);

        // Act
        Suite incorrectSuite = new Suite(new("afdsgdfg"), new(0m), -100, -1);
        Suite correctSuite = new Suite(new("Standard"), new(500m), 1001, 1);
        int incorrect = services.RegisterSuite(incorrectSuite);
        int correct = services.RegisterSuite(correctSuite);

        // Assert
        Assert.Equal(-1, incorrect);
        Assert.Equal(1, correct);
    }
}