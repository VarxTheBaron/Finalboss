using Core.Models;

namespace Core.Interfaces;

public interface ISuiteTypeRepository
{
    public IEnumerable<PriceCategory> GetAllSuiteTypes();

    public int AddPSuiteType(string name);

    public void UpdateSuite(int priceCategoryID);
}