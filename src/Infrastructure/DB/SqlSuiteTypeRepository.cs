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
        string query = "INSERT INTO SuiteType (Name) VALUES (@NewTypeName); SELECT LAST_INSERT_ID()";

        return _dbconn.ExecuteScalar<int>(query, new { NewTypeName = name });
    }

    public IEnumerable<SuiteType> GetAllSuiteTypes()
    {
        IEnumerable<SuiteType> suiteTypes = _dbconn.Query<SuiteType>("SELECT st.ID AS Id, st.Name AS Name FROM SuiteType st");

        return suiteTypes;
    }

    public void UpdateSuiteType(int suiteTypeID, string newName)
    {
        string query = @"
            UPDATE SuiteType
            SET Name = @NewName
            WHERE ID = @SuiteTypeID;";

        _dbconn.Execute(query, new { NewName = newName, SuiteTypeID = suiteTypeID });
    }
}