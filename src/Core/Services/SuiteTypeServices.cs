using System.Diagnostics.CodeAnalysis;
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
        SuiteTypeValidator validator = new(_suiteTypeRepository);
        if (!validator.ValidateSuiteTypeName(name) || validator.SuiteTypeExists(name))
        {
            return -1;
        }

        return _suiteTypeRepository.AddSuiteType(name);
    }

    public bool UpdateSuiteType(int suiteTypeID, string newName)
    {
        SuiteTypeValidator validator = new(_suiteTypeRepository);
        if (!validator.ValidateSuiteTypeName(newName) || validator.SuiteTypeExists(newName))
        {
            return false;
        }

        _suiteTypeRepository.UpdateSuiteType(suiteTypeID, newName);
        return true;
    }

    public IEnumerable<SuiteType> GetAllSuiteTypes() => _suiteTypeRepository.GetAllSuiteTypes();
}