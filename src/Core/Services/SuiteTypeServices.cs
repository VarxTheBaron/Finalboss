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
        if (!ValidateSuiteTypeName(name) || SuiteTypeExists(name))
        {
            return -1;
        }

        return _suiteTypeRepository.AddSuiteType(name);
    }

    public bool UpdateSuiteType(int suiteTypeID, string newName)
    {
        if (!ValidateSuiteTypeName(newName) || SuiteTypeExists(newName))
        {
            return false;
        }

        _suiteTypeRepository.UpdateSuiteType(suiteTypeID, newName);
        return true;
    }

    public IEnumerable<SuiteType> GetAllSuiteTypes() => _suiteTypeRepository.GetAllSuiteTypes();

    private bool ValidateSuiteTypeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        return true;
    }

    private bool SuiteTypeExists(string name)
    {
        IEnumerable<SuiteType> suiteTypes = _suiteTypeRepository.GetAllSuiteTypes();
        foreach (SuiteType st in suiteTypes)
        {
            if (name == st.Name) return true;
        }

        return false;
    }
}