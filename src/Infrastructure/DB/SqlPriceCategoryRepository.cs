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
        string query = "INSERT INTO PriceCategory (Price) VALUES (@NewPrice); SELECT LAST_INSERT_ID();";

        int newID = _dbconn.ExecuteScalar<int>(query, new { NewPrice = price });

        return newID;
    }

    public IEnumerable<PriceCategory> GetAllPriceCategories()
    {
        IEnumerable<PriceCategory> priceCategories = _dbconn.Query<PriceCategory>("SELECT pc.ID AS Id, pc.Price AS Price FROM PriceCategory pc;");

        return priceCategories;
    }

    public void UpdatePriceCategory(int priceCategoryID, decimal updatedPrice)
    {
        string query = @"
        UPDATE PriceCategory
        Price = @UpdatedPrice
        WHERE ID = @PriceCategoryId";

        _dbconn.Execute(query, new { PriceCategoryId = priceCategoryID, UpdatedPrice = updatedPrice });
    }
}