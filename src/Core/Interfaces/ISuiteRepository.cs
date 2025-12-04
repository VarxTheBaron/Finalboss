using Core.Enums;
using Core.Models;

namespace Core.Interfaces;

public interface ISuiteRepository
{
    public IEnumerable<Suite> GetAllSuites();
    public IEnumerable<Suite> GetAvailableSuites(DateTime from, DateTime to);
    public IEnumerable<Suite> GetAvailableSuites(DateTime to);
    public IEnumerable<Suite> GetOccupiedSuites();
    public Suite GetSuiteById(int id);
    public int RegisterSuite(Suite newSuite);
    public bool UpdateSuiteNumber(int suiteID, int newNumber);
    public bool UpdateSuiteCapacity(int suiteID, int newCapacity);
    public bool UpdateSuiteType(int suiteID, SuiteType newType);
    public bool UpdateSuitePrice(int suiteID, PriceCategory newCategory);
    public IEnumerable<PriceCategory> GetAllPriceCategories();
    public IEnumerable<SuiteType> GetAllSuiteTypes();
    public bool MakeSuiteUnavailable(int suiteID, DateTime to);
    public bool MakeSuiteUnavailable(int suiteID, DateTime from, DateTime to);
}