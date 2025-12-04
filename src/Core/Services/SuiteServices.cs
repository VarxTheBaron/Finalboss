using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class SuiteServices
{
    ISuiteRepository _suiteRepository;
    public SuiteServices(ISuiteRepository suiteRepository)
    {
        _suiteRepository = suiteRepository;
    }


}