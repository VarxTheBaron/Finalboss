using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeSuiteRepository : ISuiteRepository
{
    public List<Suite> suites = [
        new Suite(new SuiteType("Standard"), new PriceCategory(500m), 1, 1),
        new Suite(new SuiteType("Standard"), new PriceCategory(500m), 2, 2)];
    public List<PriceCategory> priceCategories = [new(500), new(1000)];
    public List<SuiteType> suiteTypes = [new("Standard"), new("Deluxe")];

    public IEnumerable<PriceCategory> GetAllPriceCategories()
    {
        return priceCategories;
    }

    public IEnumerable<SuiteType> GetAllSuiteTypes()
    {
        return suiteTypes;
    }

    public int RegisterSuite(Suite newSuite)
    {
        suites.Add(newSuite);
        return suites.Count;
    }

    public void UpdateSuiteCapacity(int suiteID, int newCapacity)
    {
        suites[suiteID - 1].SuiteCapacity = newCapacity;
    }

    public void UpdateSuiteNumber(int suiteID, int newNumber)
    {
        suites[suiteID - 1].SuiteNumber = newNumber;
    }

    public void UpdateSuitePrice(int suiteID, PriceCategory newCategory)
    {
        suites[suiteID - 1].PriceCategory = newCategory;
    }

    public void UpdateSuiteType(int suiteID, SuiteType newType)
    {
        suites[suiteID - 1].SuiteType = newType;
    }

    public IEnumerable<Suite> GetAllSuites()
    {
        return suites;
    }

    public bool MakeSuiteUnavailable(int suiteID, DateTime to)
    {
        throw new NotImplementedException();
    }

    public bool MakeSuiteUnavailable(int suiteID, DateTime from, DateTime to)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Suite> GetAvailableSuites(DateTime from, DateTime to)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Suite> GetAvailableSuites(DateTime to)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Suite> GetOccupiedSuites()
    {
        throw new NotImplementedException();
    }

    public Suite GetSuiteById(int id)
    {
        return suites[id - 1];
    }

    public bool SuiteExists(int suiteID)
    {
        if (suites.Count > 0 && suiteID <= suites.Count)
            return true;
        else
            return false;
    }
}