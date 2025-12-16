using System.Data;
using Core.Interfaces;
using Core.Models;
using Dapper;

namespace InfraStructure.DB;

public class SqlGuestBookingRepository : IGuestBookingRepository
{
    private IDbConnection _dbconn;

    public SqlGuestBookingRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }

    private string AddGuestQuery = "INSERT INTO GuestBooking (BookingID, GuestID) VALUES (@BookingId, @GuestId)";

    public void AddGuestToBooking(int bookingID, int guestID)
    {
        _dbconn.Execute(AddGuestQuery, new { BookingId = bookingID, GuestId = guestID });
    }

    public void AddGuestToBooking(int bookingID, int guestID, IDbTransaction transaction)
    {
        _dbconn.Execute(AddGuestQuery, new { BookingId = bookingID, GuestId = guestID }, transaction);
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