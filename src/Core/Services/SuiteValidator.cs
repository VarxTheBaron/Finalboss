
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
        var exisitingSuiteTypes = _suiteRepository.GetAllSuiteTypes();

        if (!ValidateCapacity(suite.SuiteCapacity)) return false;
        else if (!ValidateSuiteNumber(suite.SuiteNumber)) return false;
        else if (!ValidatePriceCategory(suite)) return false;
        else if (!ValidateSuiteType(suite)) return false;

        return true;
    }

    private bool ValidateCapacity(int capacity)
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

    private bool ValidateSuiteNumber(int suiteNumber)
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

    private bool ValidatePriceCategory(Suite suite)
    {
        var existingPrices = _suiteRepository.GetAllPriceCategories();
        foreach (PriceCategory pc in existingPrices)
        {
            if (pc.Price == suite.Price) return true; // check if price exists in repository
        }

        return false;
    }

    private bool ValidateSuiteType(Suite suite)
    {
        var exisitingSuiteTypes = _suiteRepository.GetAllSuiteTypes();

        foreach (SuiteType st in exisitingSuiteTypes)
        {
            if (st.Id == suite.SuiteType.Id && st.Name == suite.SuiteType.Name) return true;
        }

        return false;
    }
}