using System.Data;
using Core.Interfaces;
using Core.Models;

namespace InfraStructure.DB;

public class SqlPriceCategoryRepository : IPriceCategoryRepository
{
    private IDbConnection _dbconn;

    public SqlPriceCategoryRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }

    public int AddPriceCategory(decimal price)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<PriceCategory> GetAllPriceCategories()
    {
        throw new NotImplementedException();
    }

    public void UpdatePriceCategory(int priceCategoryID, decimal updatedPrice)
    {
        throw new NotImplementedException();
    }
}