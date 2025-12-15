using System.Data;
using Core.Interfaces;
using Core.Models;

namespace InfraStructure.DB;

public class SqlSuiteTypeRepository : ISuiteTypeRepository
{
    private IDbConnection _dbconn;
    public SqlSuiteTypeRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }

    public int AddSuiteType(string name)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<SuiteType> GetAllSuiteTypes()
    {
        throw new NotImplementedException();
    }

    public void UpdateSuiteType(int suiteTypeID, string newName)
    {
        throw new NotImplementedException();
    }
}