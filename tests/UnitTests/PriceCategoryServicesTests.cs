using Core.Models;
using Core.Services;
using UnitTests.Fakes;

namespace UnitTests;

public class PriceCategoryServicesTests
{
    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(100, true)]
    public void PriceCategoryServices_Does_Not_Allow_Negative_Or_Zero_Prices_To_Be_added(decimal price, bool expected)
    {
        // Arrange
        FakePriceCategoryRepository fakeRepo = new();
        PriceCategoryServices services = new PriceCategoryServices(fakeRepo);

        // Act
        int actual = services.AddPriceCategory(price);

        // Assert
        Assert.False(expected == (actual < 0));
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(100, true)]
    public void PriceCategoryServices_Does_Not_Allow_Negative_Or_Zero_Update_To_prices(decimal price, bool expected)
    {
        // Arrange
        FakePriceCategoryRepository fakeRepo = new();
        PriceCategoryServices services = new PriceCategoryServices(fakeRepo);

        // Act
        decimal oldPrice = fakeRepo.priceCategories[0].Price;
        bool actual = services.UpdatePriceCategory(1, price);

        // Assert
        Assert.True(expected == actual);
        if (expected == true) Assert.Equal(price, fakeRepo.priceCategories[0].Price);
        else Assert.Equal(oldPrice, fakeRepo.priceCategories[0].Price);
    }
}