using Core.Interfaces;
using Core.Models;

namespace Core.Services.Validators;

public class SuiteTypeValidator
{
    ISuiteTypeRepository _suiteTypeRepository;

    public SuiteTypeValidator(ISuiteTypeRepository suiteTypeRepository)
    {
        _suiteTypeRepository = suiteTypeRepository;
    }

    public bool ValidateSuiteTypeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        return true;
    }

    public bool SuiteTypeExists(string name)
    {
        IEnumerable<SuiteType> suiteTypes = _suiteTypeRepository.GetAllSuiteTypes();
        foreach (SuiteType st in suiteTypes)
        {
            if (name == st.Name) return true;
        }

        return false;
    }

    public bool SuiteTypeExists(SuiteType suiteType)
    {
        IEnumerable<SuiteType> suiteTypes = _suiteTypeRepository.GetAllSuiteTypes();
        foreach (SuiteType st in suiteTypes)
        {
            if (suiteType.Name == st.Name && suiteType.Id == st.Id) return true;
        }

        return false;
    }
}