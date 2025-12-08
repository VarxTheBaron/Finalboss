using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeSuiteTypeRepository : ISuiteTypeRepository
{
    public List<SuiteType> suiteTypes = [new("Standard"), new("Deluxe")];

    public int AddSuiteType(string name)
    {
        suiteTypes.Add(new(name));
        return suiteTypes.Count;
    }

    public IEnumerable<SuiteType> GetAllSuiteTypes()
    {
        return suiteTypes;
    }

    public void UpdateSuiteType(int suiteTypeID, string newName)
    {
        suiteTypes[suiteTypeID - 1].Name = newName;
    }
}