using Core.Interfaces;
using Core.Models;
using Core.Services.Validators;

namespace Core.Services;

public class SuiteServices
{
    private ISuiteRepository _suiteRepository;
    private ISuiteTypeRepository _suiteTypeRepository;
    private IPriceCategoryRepository _priceCategoryRepository;
    private SuiteValidator _suiteValidator;
    private PriceCategoryValidator _priceCategoryValidator;

    public SuiteServices(ISuiteRepository suiteRepository, ISuiteTypeRepository suiteTypeRepository, IPriceCategoryRepository priceCategoryRepository)
    {
        _suiteRepository = suiteRepository;
        _suiteTypeRepository = suiteTypeRepository;
        _priceCategoryRepository = priceCategoryRepository;
        _suiteValidator = new SuiteValidator(_suiteRepository, _suiteTypeRepository, _priceCategoryRepository);
        _priceCategoryValidator = new PriceCategoryValidator(_priceCategoryRepository);
    }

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
        if (_priceCategoryValidator.PriceCategoryExists(newPrice))
        {
            _suiteRepository.UpdateSuitePrice(suiteID, newPrice);
            return true;
        }
        return false;
    }

    public IEnumerable<Suite> GetAllSuites() => _suiteRepository.GetAllSuites();
    public IEnumerable<Suite> GetAvailableSuites(DateTime to) => _suiteRepository.GetAvailableSuites(to);
    public IEnumerable<Suite> GetAvailableSuites(DateTime from, DateTime to) => _suiteRepository.GetAvailableSuites(from, to);
    public IEnumerable<Suite> GetOccupiedSuites() => _suiteRepository.GetOccupiedSuites();
    public Suite GetSuiteByID(int id) => _suiteRepository.GetSuiteById(id);
    public bool MakeSuiteUnavailable(int id, DateTime to) => _suiteRepository.MakeSuiteUnavailable(id, to);
    public bool MakeSuiteUnavailable(int id, DateTime from, DateTime to) => _suiteRepository.MakeSuiteUnavailable(id, from, to);

    // suite type and price category repo passthroughs
    public IEnumerable<SuiteType> GetSuiteTypes() => _suiteTypeRepository.GetAllSuiteTypes();
    public IEnumerable<PriceCategory> GetPriceCategories() => _priceCategoryRepository.GetAllPriceCategories();

}