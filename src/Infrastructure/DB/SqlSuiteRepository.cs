using System.Data;
using Core.Interfaces;
using Core.Models;
using Dapper;

namespace InfraStructure.DB;

public class SqlSuiteRepository : ISuiteRepository
{
    private IDbConnection _dbconn;

    public SqlSuiteRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }

    public IEnumerable<Suite> GetAllSuites()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Suite> GetAvailableSuites(DateTime from, DateTime to)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Suite> GetAvailableSuites(DateTime to)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Suite> GetOccupiedSuites()
    {
        throw new NotImplementedException();
    }

    public Suite GetSuiteById(int id)
    {
        throw new NotImplementedException();
    }

    public bool MakeSuiteUnavailable(int suiteID, DateTime to)
    {
        throw new NotImplementedException();
    }

    public bool MakeSuiteUnavailable(int suiteID, DateTime from, DateTime to)
    {
        throw new NotImplementedException();
    }

    public int RegisterSuite(Suite newSuite)
    {
        int newID = _dbconn.ExecuteScalar<int>(@"INSERT INTO Suite (SuiteTypeID, PriceCategoryID, SuiteNumber, SuiteCapacity)
            VALUES (@SuiteTypeID, @PriceCategoryID, @SuiteNumber, @SuiteCapacity); SELECT LAST_INSERT_ID();",
            new { SuiteTypeID = newSuite.SuiteType.Id, PriceCategoryID = newSuite.PriceCategory.Id, SuiteNumber = newSuite.SuiteNumber, SuiteCapacity = newSuite.SuiteCapacity });

        return newID;
    }

    public bool SuiteExists(int suiteID)
    {
        throw new NotImplementedException();
    }

    public void UpdateSuiteCapacity(int suiteID, int newCapacity)
    {
        throw new NotImplementedException();
    }

    public void UpdateSuiteNumber(int suiteID, int newNumber)
    {
        throw new NotImplementedException();
    }

    public void UpdateSuitePrice(int suiteID, PriceCategory newCategory)
    {
        throw new NotImplementedException();
    }

    public void UpdateSuiteType(int suiteID, SuiteType newType)
    {
        throw new NotImplementedException();
    }
}