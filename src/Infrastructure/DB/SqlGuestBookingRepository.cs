using System.Data;
using Core.Interfaces;
using Core.Models;

namespace InfraStructure.DB;

public class SqlGuestBookingRepository : IGuestBookingRepository
{
    private IDbConnection _dbconn;

    public SqlGuestBookingRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }

    public void AddGuestToBooking(int bookingID, int guestID)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Guest> GetGuestsFromBooking(int bookingID)
    {
        throw new NotImplementedException();
    }

    public void RemoveGuestFromBooking(int bookingID, int guestID)
    {
        throw new NotImplementedException();
    }
}