using Core.Interfaces;

namespace Core.Services;

public class PriceCategoryServices
{
    private IPriceCategoryRepository _priceCategoryRepository;
    public PriceCategoryServices(IPriceCategoryRepository priceCategoryRepository)
    {
        _priceCategoryRepository = priceCategoryRepository;
    }
}