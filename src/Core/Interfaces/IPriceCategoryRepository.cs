using Core.Models;

namespace Core.Interfaces;

public interface IPriceCategoryRepository
{
    public IEnumerable<PriceCategory> GetAllPriceCategories();

    public int AddPriceCategory(decimal price);

    public void UpdatePriceCategory(int priceCategoryID, decimal updatedPrice);
}