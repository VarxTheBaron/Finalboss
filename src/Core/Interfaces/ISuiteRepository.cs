using Core.Enums;
using Core.Models;

namespace Core.Interfaces;

public interface ISuiteRepository
{
    public Suite[] GetAvailableSuits();
    public Suite[] GetAvailableSuits(DateTime from, DateTime to);
    public Suite[] GetAvailableSuits(DateTime to);
    public bool UpdateSuiteNumber(int suiteID, int newNumber);
    public bool UpdateSuiteCapacity(int suiteID, int newCapacity);
    public bool UpdateSuiteType(int suiteID, SuiteType newType);
    public bool UpdateSuitePrice(int suiteID, PriceCategory newCategory);
    public bool MakeSuiteUnavailable(int suiteID, SuiteStatus suiteStatus);
}