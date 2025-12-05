using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class SuiteServices
{
    ISuiteRepository _suiteRepository;
    public SuiteServices(ISuiteRepository suiteRepository)
    {
        _suiteRepository = suiteRepository;
    }
    // public IEnumerable<Suite> GetAllSuites();
    // public IEnumerable<Suite> GetAvailableSuites(DateTime from, DateTime to);
    // public IEnumerable<Suite> GetAvailableSuites(DateTime to);
    // public IEnumerable<Suite> GetOccupiedSuites();
    // public Suite GetSuiteById(int id);
    // public int RegisterSuite(Suite newSuite);
    // public bool UpdateSuiteNumber(int suiteID, int newNumber);
    // public bool UpdateSuiteCapacity(int suiteID, int newCapacity);
    // public bool UpdateSuiteType(int suiteID, SuiteType newType);
    // public bool UpdateSuitePrice(int suiteID, PriceCategory newCategory);
    // public IEnumerable<PriceCategory> GetAllPriceCategories();
    // public bool MakeSuiteUnavailable(int suiteID, DateTime to);
    // public bool MakeSuiteUnavailable(int suiteID, DateTime from, DateTime to);

    public int RegisterSuite(Suite suite)
    {
        SuiteValidator validator = new SuiteValidator(_suiteRepository);
        if (validator.ValidateSuite(suite))
            return _suiteRepository.RegisterSuite(suite);

        return -1;
    }

    public bool UpdateSuiteNumber(int suiteID, int newNumber)
    {
        SuiteValidator validator = new SuiteValidator(_suiteRepository);
        if (validator.ValidateSuiteNumber(newNumber))
        {
            _suiteRepository.UpdateSuiteNumber(suiteID, newNumber);
            return true;
        }
        return false;
    }

    public bool UpdateSuiteCapacity(int suiteID, int newCapacity)
    {
        SuiteValidator validator = new SuiteValidator(_suiteRepository);
        if (validator.ValidateCapacity(newCapacity))
        {
            _suiteRepository.UpdateSuiteCapacity(suiteID, newCapacity);
            return true;
        }
        return false;
    }

    public bool UpdateSuiteType(int suiteID, SuiteType newType)
    {
        SuiteValidator validator = new SuiteValidator(_suiteRepository);
        if (validator.ValidateSuiteType(newType))
        {
            _suiteRepository.UpdateSuiteType(suiteID, newType);
            return true;
        }
        return false;
    }

    public bool UpdateSuitePrice(int suiteID, PriceCategory newPrice)
    {
        SuiteValidator validator = new SuiteValidator(_suiteRepository);
        if (validator.ValidatePriceCategory(newPrice))
        {
            _suiteRepository.UpdateSuitePrice(suiteID, newPrice);
            return true;
        }
        return false;
    }

}