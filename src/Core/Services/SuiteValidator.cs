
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
        if (!ValidateSuiteNumber(suite.SuiteNumber)) return false;
        if (!ValidatePriceCategory(suite.PriceCategory)) return false;
        if (!ValidateSuiteType(suite.SuiteType)) return false;
        Console.WriteLine("TYPE PASSED");

        Console.WriteLine("VALIDATING SUITE RETURNS TRUE");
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
        PriceCategoryValidator priceCategoryValidator = new(_priceCategoryRepository);
        return priceCategoryValidator.PriceCategoryExists(priceCategory);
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