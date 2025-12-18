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
        string query = @"
            SELECT g.ID, g.Name, g.SSN, g.Phone, g.Email 
            FROM Guest g
            JOIN GuestBooking gb ON g.ID = gb.
            WHERE gb.BookingID = @BookingId";

        IEnumerable<Guest> guests = _dbconn.Query<Guest>(query, new { BookingId = bookingID });

        return guests;
    }

    public void RemoveGuestFromBooking(int bookingID, int guestID)
    {
        string query = @"
            DELETE FROM GuestBooking
            WHERE BookingID = @BookingId AND GuestID = @GuestId";

        _dbconn.Execute(query, new { BookingId = bookingID, GuestId = guestID });
    }
}