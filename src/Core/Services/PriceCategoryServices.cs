using Core.Interfaces;
using Core.Models;
using Core.Services.Validators;

namespace Core.Services;

public class PriceCategoryServices
{
    private IPriceCategoryRepository _priceCategoryRepository;
    public PriceCategoryServices(IPriceCategoryRepository priceCategoryRepository)
    {
        _priceCategoryRepository = priceCategoryRepository;
    }

    public int AddPriceCategory(decimal price)
    {
        PriceCategoryValidator validator = new PriceCategoryValidator(_priceCategoryRepository);
        if (!validator.ValidatePrice(price))
        {
            return -1;
        }

        return _priceCategoryRepository.AddPriceCategory(price);
    }

    public bool UpdatePriceCategory(int id, decimal newPrice)
    {
        PriceCategoryValidator validator = new(_priceCategoryRepository);
        if (!validator.ValidatePrice(newPrice))
        {
            return false;
        }

        _priceCategoryRepository.UpdatePriceCategory(id, newPrice);
        return true;
    }

    public IEnumerable<PriceCategory> GetAllPriceCategories() => _priceCategoryRepository.GetAllPriceCategories();
}