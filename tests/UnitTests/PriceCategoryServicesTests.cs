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
        int categoryCount = fakeRepo.priceCategories.Count;
        int actual = services.AddPriceCategory(price);

        // Assert
        Assert.False(expected == (actual < 0));
        Assert.Equal(categoryCount, fakeRepo.priceCategories.Count);
    }
}