using Core.Models;

namespace Core.Interfaces;

public interface ISuiteTypeRepository
{
    public IEnumerable<SuiteType> GetAllSuiteTypes();

    public int AddSuiteType(string name);

    public void UpdateSuiteType(int suiteTypeID, string newName);
}