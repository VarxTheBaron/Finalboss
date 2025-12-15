using System.Data;
using Core.Interfaces;
using Core.Models;
using Dapper;

namespace InfraStructure.DB;

public class SqlGuestRepository : IGuestRepository
{
    private readonly IDbConnection _dbconn;

    public SqlGuestRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }


    public IEnumerable<Guest> GetAllGuests()
    {
        IEnumerable<Guest> guests = _dbconn.Query<Guest>("SELECT * FROM Guest;");

        return guests;
    }

    public IEnumerable<Guest> GetCheckedInGuests()
    {
        throw new NotImplementedException();
    }

    public Guest GetGuestByID(int id)
    {
        throw new NotImplementedException();
    }

    public Guest GetGuestBySSN(string ssn)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Guest> GetLateCheckinGuests()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Guest> GetLateToCheckoutGuests()
    {
        throw new NotImplementedException();
    }

    public bool GuestExists(int id)
    {
        IEnumerable<Guest> guests;

        guests = _dbconn.Query<Guest>("SELECT * FROM Guest g WHERE g.ID = @ID LIMIT 1",
            new { @ID = id });

        foreach (Guest guest in guests)
        {
            if (guest.Id == id) return true;
        }

        return false;
    }

    public bool GuestExists(string ssn)
    {
        IEnumerable<Guest> guests;

        guests = _dbconn.Query<Guest>("SELECT * FROM Guest g WHERE g.SSN = @SSN LIMIT 1",
            new { @SSN = ssn });

        foreach (Guest guest in guests)
        {
            if (guest.SocialSecurityNumber == ssn) return true;
        }

        return false;
    }

    public int RegisterGuest(string name, string ssn, string phone, string email)
    {
        int newID = _dbconn.ExecuteScalar<int>("INSERT INTO Guest (Name, SSN, Phone, Email) VALUES (@Name, @SSN, @Phone, @Email); SELECT LAST_INSERT_ID();",
            new { @Name = name, @SSN = ssn, @Phone = phone, @Email = email });

        return newID;
    }
}