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
        FakeSuiteTypeRepository fakeSuiteTypes = new();
        FakePriceCategoryRepository fakePrices = new();
        SuiteServices services = new SuiteServices(fakeRepo, fakeSuiteTypes, fakePrices);

        // Act
        Suite incorrectSuite = new Suite(new("afdsgdfg"), new(0m), -100, -1);
        Suite correctSuite = new Suite(new("Standard"), new(500m), 1001, 1);
        int incorrect = services.RegisterSuite(incorrectSuite);
        int correct = services.RegisterSuite(correctSuite);

        // Assert
        Assert.Equal(-1, incorrect);
        Assert.Equal(fakeRepo.suites.Count, correct);
    }

    [Theory]
    [InlineData(1001, 1001, true)]
    [InlineData(1001, 2001, true)]
    [InlineData(1001, -1, false)]
    [InlineData(1001, -1337, false)]
    public void SuiteServices_Validates_SuiteNumber_Correctly(int correctSuiteNumber, int updatedSuiteNumber, bool expected)
    {
        // Arrange
        FakeSuiteRepository fakeRepo = new();
        FakeSuiteTypeRepository fakeSuiteTypes = new();
        FakePriceCategoryRepository fakePrices = new();
        SuiteServices services = new SuiteServices(fakeRepo, fakeSuiteTypes, fakePrices);
        Suite suite = new Suite(new("Standard"), new(500m), correctSuiteNumber, 1);
        int suiteID = services.RegisterSuite(suite);

        // Act
        bool actual = services.UpdateSuiteNumber(suiteID, updatedSuiteNumber);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 2, true)]
    [InlineData(1, 0, false)]
    [InlineData(1, -1, false)]
    public void SuiteServices_Validates_SuiteCapacity_Correctly(int correctSuiteCapacity, int updatedSuiteCapacity, bool expected)
    {
        // Arrange
        FakeSuiteRepository fakeRepo = new();
        FakeSuiteTypeRepository fakeSuiteTypes = new();
        FakePriceCategoryRepository fakePrices = new();
        SuiteServices services = new SuiteServices(fakeRepo, fakeSuiteTypes, fakePrices);
        Suite suite = new Suite(new("Standard"), new(500m), 1001, correctSuiteCapacity);
        int suiteID = services.RegisterSuite(suite);

        // Act
        bool actual = services.UpdateSuiteCapacity(suiteID, updatedSuiteCapacity);

        // Assert        
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Standard", true)] // "Standard" is added in fake repo
    [InlineData("Deluxe", true)]
    [InlineData("", false)]
    [InlineData("ooga booga", false)]
    public void SuiteServices_Only_Allows_Reigstered_SuiteTypes(string typeName, bool expected)
    {
        // Arrange
        FakeSuiteRepository fakeRepo = new();
        FakeSuiteTypeRepository fakeSuiteTypes = new();
        FakePriceCategoryRepository fakePrices = new();
        SuiteServices services = new SuiteServices(fakeRepo, fakeSuiteTypes, fakePrices);
        Suite suite = new Suite(new("Standard"), new(500m), 1001, 1);
        int suiteID = services.RegisterSuite(suite);

        // Act
        SuiteType newType = new(typeName);
        bool actual = services.UpdateSuiteType(suiteID, newType);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1000, true)] // exists in fake repo
    [InlineData(100, false)]
    [InlineData(-1, false)]
    public void SuiteServices_Only_Allows_Reigstered_PriceCategories(decimal price, bool expected)
    {
        // Arrange
        FakeSuiteRepository fakeRepo = new();
        FakeSuiteTypeRepository fakeSuiteTypes = new();
        FakePriceCategoryRepository fakePrices = new();
        SuiteServices services = new SuiteServices(fakeRepo, fakeSuiteTypes, fakePrices);
        Suite suite = new Suite(new("Standard"), new(500m), 1001, 1);
        int suiteID = services.RegisterSuite(suite);

        // Act
        PriceCategory newPrice = new(price);
        bool actual = services.UpdateSuitePrice(suiteID, newPrice);

        // Assert
        Assert.Equal(expected, actual);
    }
}