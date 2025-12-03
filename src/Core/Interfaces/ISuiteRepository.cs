using Core.Enums;
using Core.Models;

namespace Core.Interfaces;

public interface ISuiteRepository
{
    public Suite[] GetAvailableSuites();
    public Suite[] GetAvailableSuites(DateTime from, DateTime to);
    public Suite[] GetAvailableSuites(DateTime to);
    public Suite[] GetOccupiedSuites();
    public Suite GetSuiteById();
    public int CreateSuite(Suite newSuite);
    public bool UpdateSuiteNumber(int suiteID, int newNumber);
    public bool UpdateSuiteCapacity(int suiteID, int newCapacity);
    public bool UpdateSuiteType(int suiteID, SuiteType newType);
    public bool UpdateSuitePrice(int suiteID, PriceCategory newCategory);
    public bool MakeSuiteUnavailable(int suiteID, DateTime to);
    public bool MakeSuiteUnavailable(int suiteID, DateTime from, DateTime to);
}