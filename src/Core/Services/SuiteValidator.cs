
using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class SuiteValidator
{
    private ISuiteRepository _suiteRepository;
    private ISuiteTypeRepository _suiteTypeRepository;
    private IPriceCategoryRepository _priceCategoryRepository;

    public SuiteValidator(ISuiteRepository repository, ISuiteTypeRepository suiteTypeRepository, IPriceCategoryRepository priceCategoryRepository)
    {
        _suiteRepository = repository;
        _suiteTypeRepository = suiteTypeRepository;
        _priceCategoryRepository = priceCategoryRepository;
    }

    public bool ValidateSuite(Suite suite)
    {
        if (!ValidateCapacity(suite.SuiteCapacity)) return false;
        else if (!ValidateSuiteNumber(suite.SuiteNumber)) return false;
        else if (!ValidatePriceCategory(suite.PriceCategory)) return false;
        else if (!ValidateSuiteType(suite.SuiteType)) return false;

        return true;
    }

    public bool ValidateCapacity(int capacity)
    {
        if (capacity <= 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public bool ValidateSuiteNumber(int suiteNumber)
    {
        if (suiteNumber < 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public bool ValidatePriceCategory(PriceCategory priceCategory)
    {
        var existingPrices = _priceCategoryRepository.GetAllPriceCategories();
        foreach (PriceCategory pc in existingPrices)
        {
            if (pc.Price == priceCategory.Price) return true; // check if price exists in repository
        }

        return false;
    }

    public bool ValidateSuiteType(SuiteType suiteType)
    {
        var exisitingSuiteTypes = _suiteTypeRepository.GetAllSuiteTypes();

        foreach (SuiteType st in exisitingSuiteTypes)
        {
            if (st.Name == suiteType.Name) return true; // check if specified type exist in repository
        }

        return false;
    }
}