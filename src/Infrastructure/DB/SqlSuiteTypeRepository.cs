using System.Data;
using Core.Interfaces;
using Core.Models;
using Dapper;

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
        IEnumerable<SuiteType> suiteTypes = _dbconn.Query<SuiteType>("SELECT st.ID AS Id, st.Name AS Name FROM SuiteType st");

        return suiteTypes;
    }

    public void UpdateSuiteType(int suiteTypeID, string newName)
    {
        throw new NotImplementedException();
    }
}