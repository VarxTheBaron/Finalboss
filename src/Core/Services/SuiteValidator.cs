
using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class SuiteValidator
{
    private ISuiteRepository _suiteRepository;

    public SuiteValidator(ISuiteRepository repository)
    {
        _suiteRepository = repository;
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
        var existingPrices = _suiteRepository.GetAllPriceCategories();
        foreach (PriceCategory pc in existingPrices)
        {
            if (pc.Price == priceCategory.Price) return true; // check if price exists in repository
        }

        return false;
    }

    public bool ValidateSuiteType(SuiteType suiteType)
    {
        var exisitingSuiteTypes = _suiteRepository.GetAllSuiteTypes();

        foreach (SuiteType st in exisitingSuiteTypes)
        {
            if (st.Id == suiteType.Id && st.Name == suiteType.Name) return true; // check if specified type exist in repository
        }

        return false;
    }
}