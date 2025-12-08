using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakePriceCategoryRepository : IPriceCategoryRepository
{
    public List<PriceCategory> priceCategories = [new(500), new(1000)];

    public int AddPriceCategory(decimal price)
    {
        priceCategories.Add(new(price));
        return priceCategories.Count;
    }

    public IEnumerable<PriceCategory> GetAllPriceCategories()
    {
        return priceCategories;
    }

    public void UpdatePriceCategory(int priceCategoryID, decimal updatedPrice)
    {
        priceCategories[priceCategoryID - 1].Price = updatedPrice;
    }
}