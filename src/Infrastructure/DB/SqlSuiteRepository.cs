using System.Data;
using Core.Enums;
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
        string query = @"
        SELECT s.ID AS SuiteID, s.SuiteNumber, s.SuiteCapacity,
        st.ID AS SuiteTypeID, st.Name AS SuiteTypeName,
        pc.ID AS PriceCategoryID, pc.Price
        FROM Suite s
        JOIN SuiteType st ON s.SuiteTypeID = st.ID
        JOIN PriceCategory pc ON s.PriceCategoryID = pc.ID;";

        var suitesInfo = _dbconn.Query<(int SuiteID, int SuiteNumber, int SuiteCapacity, int SuiteTypeID, string SuiteTypeName, int PriceCategoryID, decimal Price)>(query);

        List<Suite> suites = OrganizeSuitesInfo(suitesInfo);

        return suites;
    }

    public IEnumerable<Suite> GetAvailableSuites(DateTime from, DateTime to)
    {
        string query = @"
        SELECT s.ID AS SuiteID, s.SuiteNumber, s.SuiteCapacity,
        st.ID AS SuiteTypeID, st.Name AS SuiteTypeName,
        pc.ID AS PriceCategoryID, pc.Price
        FROM Suite s
        JOIN SuiteType st ON s.SuiteTypeID = st.ID
        JOIN PriceCategory pc ON s.PriceCategoryID = pc.ID
        JOIN Booking b ON b.SuiteID = s.ID        
        JOIN BookingStatus bs ON b.BookingStatusID = bs.ID
        WHERE (@To <= b.StartDate OR @From >= b.EndDate) AND (bs.Name = 'Booked' OR bs.Name = 'CheckedIn')";

        var suitesInfo = _dbconn.Query<(int SuiteID, int SuiteNumber, int SuiteCapacity, int SuiteTypeID, string SuiteTypeName, int PriceCategoryID, decimal Price)>(query,
            new { To = to, From = from });


        List<Suite> suites = OrganizeSuitesInfo(suitesInfo);

        return suites;
    }

    public IEnumerable<Suite> GetAvailableSuites(DateTime to)
    {
        return GetAvailableSuites(DateTime.Today, to);
    }

    public IEnumerable<Suite> GetOccupiedSuites()
    {
        string query = @"
        SELECT s.ID AS SuiteID, s.SuiteNumber, s.SuiteCapacity,
        st.ID AS SuiteTypeID, st.Name AS SuiteTypeName,
        pc.ID AS PriceCategoryID, pc.Price
        FROM Suite s
        JOIN SuiteType st ON s.SuiteTypeID = st.ID
        JOIN PriceCategory pc ON s.PriceCategoryID = pc.ID
        JOIN Booking b ON b.SuiteID = s.ID        
        WHERE b.BookingStatusID = @CheckedInID;";

        var suitesInfo = _dbconn.Query<(int SuiteID, int SuiteNumber, int SuiteCapacity, int SuiteTypeID, string SuiteTypeName, int PriceCategoryID, decimal Price)>(query,
            new { CheckedInID = DbExtensionMethods.BookingStatusToDatabaseInt(BookingStatus.CheckedIn) });

        List<Suite> suites = OrganizeSuitesInfo(suitesInfo);

        return suites;
    }

    public Suite GetSuiteById(int id)
    {
        string query = @"
        SELECT s.ID AS SuiteID, s.SuiteNumber, s.SuiteCapacity,
        st.ID AS SuiteTypeID, st.Name AS SuiteTypeName,
        pc.ID AS PriceCategoryID, pc.Price
        FROM Suite s
        JOIN SuiteType st ON s.SuiteTypeID = st.ID
        JOIN PriceCategory pc ON s.PriceCategoryID = pc.ID
        WHERE s.ID = @SpecifiedID";

        var suiteInfo = _dbconn.QueryFirst<(int SuiteID, int SuiteNumber, int SuiteCapacity, int SuiteTypeID, string SuiteTypeName, int PriceCategoryID, decimal Price)>(query, new { SpecifiedID = id });

        Suite suite = OrganizeSuitesInfo(suiteInfo);

        return suite;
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
        bool exists = false;

        IEnumerable<Suite> suites = GetAllSuites();
        foreach (Suite suite in suites)
        {
            if (suiteID == suite.Id) exists = true;
        }

        return exists;
    }

    public void UpdateSuiteCapacity(int suiteID, int newCapacity)
    {
        _dbconn.Execute(@"
        UPDATE Suite
        SET SuiteCapacity = @NewCapacity
        WHERE ID = @SuiteID", new { NewCapacity = newCapacity, SuiteID = suiteID });
    }

    public void UpdateSuiteNumber(int suiteID, int newNumber)
    {
        _dbconn.Execute(@"
        UPDATE Suite
        SET SuiteNumber = @NewSuiteNumber
        WHERE ID = @SuiteID", new { NewSuiteNumber = newNumber, SuiteID = suiteID });
    }

    public void UpdateSuitePrice(int suiteID, PriceCategory newCategory)
    {
        _dbconn.Execute(@"
        UPDATE Suite
        SET PriceCategoryID = @NewPriceCategoryID
        WHERE ID = @SuiteID", new { SuiteID = suiteID, NewPriceCategoryID = newCategory.Id });
    }

    public void UpdateSuiteType(int suiteID, SuiteType newType)
    {
        _dbconn.Execute(@"
        UPDATE Suite
        SET SuiteTypeID = @NewSuiteTypeID
        WHERE ID = @SuiteID", new { SuiteID = suiteID, NewSuiteTypeID = newType.Id });
    }

    private List<Suite> OrganizeSuitesInfo(IEnumerable<(int SuiteID, int SuiteNumber, int SuiteCapacity, int SuiteTypeID, string SuiteTypeName, int PriceCategoryID, decimal Price)> suitesInfo)
    {
        List<Suite> suites = [];

        foreach (var si in suitesInfo)
        {
            SuiteType suiteType = new(si.SuiteTypeName) { Id = si.SuiteTypeID };
            PriceCategory priceCategory = new(si.Price) { Id = si.PriceCategoryID };
            Suite suite = new(suiteType, priceCategory, si.SuiteNumber, si.SuiteCapacity) { Id = si.SuiteID };

            suites.Add(suite);
        }

        return EliminateDuplicates(suites);
    }

    private Suite OrganizeSuitesInfo((int SuiteID, int SuiteNumber, int SuiteCapacity, int SuiteTypeID, string SuiteTypeName, int PriceCategoryID, decimal Price) suiteInfo)
    {
        SuiteType suiteType = new(suiteInfo.SuiteTypeName) { Id = suiteInfo.SuiteTypeID };
        PriceCategory priceCategory = new(suiteInfo.Price) { Id = suiteInfo.PriceCategoryID };
        Suite suite = new(suiteType, priceCategory, suiteInfo.SuiteNumber, suiteInfo.SuiteCapacity) { Id = suiteInfo.SuiteID };

        return suite;
    }

    private List<Suite> EliminateDuplicates(IEnumerable<Suite> suites)
    {
        List<Suite> trimmed = [];

        foreach (Suite suite in suites)
        {
            bool existsInTrimmed = false;
            foreach (Suite trimmedSuite in trimmed)
            {
                if (suite.Id == trimmedSuite.Id) existsInTrimmed = true;
            }
            if (!existsInTrimmed) trimmed.Add(suite);
        }

        return trimmed;
    }
}