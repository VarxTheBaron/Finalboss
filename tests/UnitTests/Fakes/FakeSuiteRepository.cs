using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeSuiteRepository : ISuiteRepository
{
    public List<Suite> suites = [];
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

    public bool UpdateSuiteCapacity(int suiteID, int newCapacity)
    {
        throw new NotImplementedException();
    }

    public bool UpdateSuiteNumber(int suiteID, int newNumber)
    {
        throw new NotImplementedException();
    }

    public bool UpdateSuitePrice(int suiteID, PriceCategory newCategory)
    {
        throw new NotImplementedException();
    }

    public bool UpdateSuiteType(int suiteID, SuiteType newType)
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
        throw new NotImplementedException();
    }
}