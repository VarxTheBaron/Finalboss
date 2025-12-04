using Core.Enums;
using Core.Models;

namespace UnitTests;

public class SuiteTests
{
    [Fact]
    public void Suite_Price_Must_Be_Positive()
    {
        // Arrange
        Suite suite = new Suite(new SuiteType("StandardRoom"), new(1000), 1, 1);
        decimal oldPrice = suite.PriceCategory.Price;

        // Act
        decimal negativePrice = -1000m;
        suite.PriceCategory.Price = negativePrice;

        // Assert
        Assert.Equal(oldPrice, suite.PriceCategory.Price);
    }

    [Fact]
    public void Suite_Number_Must_Be_Positive()
    {
        // Arrange
        Suite suite = new Suite(new SuiteType("StandardRoom"), new(1000), 1, 1);
        decimal oldNumber = suite.SuiteNumber;

        // Act
        suite.SuiteNumber = -1;

        // Assert
        Assert.Equal(oldNumber, suite.SuiteNumber);
    }

    [Fact]
    public void Suite_Capacity_Must_Be_Positive()
    {
        // Arrange
        Suite suite = new Suite(new SuiteType("StandardRoom"), new(1000), 1, 1);
        decimal oldCapacity = suite.SuiteCapacity;

        // Act
        suite.SuiteCapacity = -1;

        // Assert
        Assert.Equal(oldCapacity, suite.SuiteCapacity);
    }
}