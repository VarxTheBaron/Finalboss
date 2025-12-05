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
    public void UpdateSuiteNumber(int suiteID, int newNumber);
    public void UpdateSuiteCapacity(int suiteID, int newCapacity);
    public void UpdateSuiteType(int suiteID, SuiteType newType);
    public void UpdateSuitePrice(int suiteID, PriceCategory newCategory);
    public IEnumerable<PriceCategory> GetAllPriceCategories();
    public IEnumerable<SuiteType> GetAllSuiteTypes();
    public bool MakeSuiteUnavailable(int suiteID, DateTime to);
    public bool MakeSuiteUnavailable(int suiteID, DateTime from, DateTime to);
}