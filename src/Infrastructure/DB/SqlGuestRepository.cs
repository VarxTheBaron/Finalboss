using System.Data;
using Core.Interfaces;
using Core.Models;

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
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }

    public bool GuestExists(string ssn)
    {
        throw new NotImplementedException();
    }

    public int RegisterGuest(string name, string ssn, string phone, string email)
    {
        throw new NotImplementedException();
    }
}