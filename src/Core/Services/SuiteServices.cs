using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class SuiteServices
{
    private ISuiteRepository _suiteRepository;
    private ISuiteTypeRepository _suiteTypeRepository;
    private IPriceCategoryRepository _priceCategoryRepository;
    private SuiteValidator _suiteValidator;

    public SuiteServices(ISuiteRepository suiteRepository, ISuiteTypeRepository suiteTypeRepository, IPriceCategoryRepository priceCategoryRepository)
    {
        _suiteRepository = suiteRepository;
        _suiteTypeRepository = suiteTypeRepository;
        _priceCategoryRepository = priceCategoryRepository;
        _suiteValidator = new SuiteValidator(_suiteRepository, _suiteTypeRepository, _priceCategoryRepository);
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
        if (_suiteValidator.ValidateSuite(suite))
        {
            return _suiteRepository.RegisterSuite(suite);
        }

        return -1;
    }

    public bool UpdateSuiteNumber(int suiteID, int newNumber)
    {
        if (_suiteValidator.ValidateSuiteNumber(newNumber))
        {
            _suiteRepository.UpdateSuiteNumber(suiteID, newNumber);
            return true;
        }
        return false;
    }

    public bool UpdateSuiteCapacity(int suiteID, int newCapacity)
    {
        if (_suiteValidator.ValidateCapacity(newCapacity))
        {
            _suiteRepository.UpdateSuiteCapacity(suiteID, newCapacity);
            return true;
        }
        return false;
    }

    public bool UpdateSuiteType(int suiteID, SuiteType newType)
    {
        if (_suiteValidator.ValidateSuiteType(newType))
        {
            _suiteRepository.UpdateSuiteType(suiteID, newType);
            return true;
        }
        return false;
    }

    public bool UpdateSuitePrice(int suiteID, PriceCategory newPrice)
    {
        if (_suiteValidator.ValidatePriceCategory(newPrice))
        {
            _suiteRepository.UpdateSuitePrice(suiteID, newPrice);
            return true;
        }
        return false;
    }

}