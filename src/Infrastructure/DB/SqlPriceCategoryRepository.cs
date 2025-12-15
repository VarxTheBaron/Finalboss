using System.Data;
using Core.Interfaces;
using Core.Models;
using Dapper;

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
        IEnumerable<PriceCategory> priceCategories = _dbconn.Query<PriceCategory>("SELECT pc.ID AS Id, pc.Price AS Price FROM PriceCategory pc;");

        return priceCategories;
    }

    public void UpdatePriceCategory(int priceCategoryID, decimal updatedPrice)
    {
        throw new NotImplementedException();
    }
}