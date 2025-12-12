

using Core.Interfaces;
using Core.Models;

namespace Core.Services.Validators;

public class PriceCategoryValidator
{
    IPriceCategoryRepository _priceCategoryRepository;

    public PriceCategoryValidator(IPriceCategoryRepository priceCategoryRepository)
    {
        _priceCategoryRepository = priceCategoryRepository;
    }

    public bool ValidatePriceCategory(PriceCategory priceCategory)
    {
        if (!ValidatePrice(priceCategory.Price)) return false;
        else if (PriceCategoryExists(priceCategory)) return false;

        return true;
    }

    public bool ValidatePrice(decimal price)
    {
        if (price <= 0)
            return false;

        return true;
    }

    public bool PriceCategoryExists(PriceCategory priceCategory)
    {
        var prices = _priceCategoryRepository.GetAllPriceCategories();
        foreach (PriceCategory p in prices)
        {
            if (p.Price == priceCategory.Price) return true;
        }

        return false;
    }
}