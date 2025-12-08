using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class SuiteTypeServices
{
    private ISuiteTypeRepository _suiteTypeRepository;
    public SuiteTypeServices(ISuiteTypeRepository suiteTypeRepository)
    {
        _suiteTypeRepository = suiteTypeRepository;
    }

    public int AddSuiteType(string name)
    {
        return -1;
    }

    public bool UpdateSuiteType(int suiteTypeID, string newName)
    {
        return false;
    }

    public IEnumerable<SuiteType> GetAllSuiteTypes() => _suiteTypeRepository.GetAllSuiteTypes();
}