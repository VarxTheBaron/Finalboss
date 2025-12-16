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
        IEnumerable<Guest> guests = _dbconn.Query<Guest>("SELECT g.ID AS Id, g.Name AS Name, g.SSN AS SocialSecurityNumber, g.Phone AS Phone, g.Email AS Email FROM Guest g;");

        return guests;
    }

    public IEnumerable<Guest> GetCheckedInGuests()
    {
        IEnumerable<Guest> guests = _dbconn.Query<Guest>(@"
        SELECT g.ID AS Id, g.Name AS Name, g.SSN AS SocialSecurityNumber, g.Phone AS Phone, g.Email AS Email 
        FROM Guest g
        JOIN GuestBooking gb ON g.ID = gb.GuestID
        JOIN Booking b ON b.ID = gb.BookingID
        JOIN BookingStatus bs ON bs.ID = b.BookingStatusID
        WHERE bs.Name = 'CheckedIn';");

        return guests;
    }

    // public Guest GetGuestByID(int id)
    // {
    //     Guest guest = _dbconn.QuerySingle<Guest>(@"SELECT g.ID AS Id, g.Name AS Name, g.SSN AS SocialSecurityNumber, g.Phone AS Phone, g.Email AS Email 
    //         FROM Guest g WHERE g.ID = @Id;",
    //         new { Id = id });

    //     return guest;
    // }

    public Guest GetGuestBySSN(string ssn)
    {
        Guest guest = _dbconn.QuerySingle<Guest>("SELECT * FROM Guest g WHERE g.SSN = '@GuestSsn';", new { GuestSsn = ssn });

        return guest;
    }

    public IEnumerable<Guest> GetLateCheckinGuests()
    {
        IEnumerable<Guest> guests = _dbconn.Query<Guest>(@"
        SELECT g.ID AS Id, g.Name AS Name, g.SSN AS SocialSecurityNumber, g.Phone AS Phone, g.Email AS Email 
        FROM Guest g
        JOIN GuestBooking gb ON g.ID = gb.GuestID
        JOIN Booking b ON b.ID = gb.BookingID
        JOIN BookingStatus bs ON bs.ID = b.BookingStatusID
        WHERE bs.Name = 'Booked' AND NOW() > b.StartDate;");

        return guests;
    }

    public IEnumerable<Guest> GetLateToCheckoutGuests()
    {
        IEnumerable<Guest> guests = _dbconn.Query<Guest>(@"
        SELECT g.ID AS Id, g.Name AS Name, g.SSN AS SocialSecurityNumber, g.Phone AS Phone, g.Email AS Email 
        FROM Guest g
        JOIN GuestBooking gb ON g.ID = gb.GuestID
        JOIN Booking b ON b.ID = gb.BookingID
        JOIN BookingStatus bs ON bs.ID = b.BookingStatusID
        WHERE bs.Name = 'CheckedIn' AND NOW() > b.EndDate;");

        return guests;
    }

    public bool GuestExists(int id)
    {
        IEnumerable<Guest> guests;

        guests = _dbconn.Query<Guest>("SELECT * FROM Guest g WHERE g.ID = @ID LIMIT 1",
            new { ID = id });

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
            new { SSN = ssn });

        foreach (Guest guest in guests)
        {
            if (guest.SocialSecurityNumber == ssn) return true;
        }

        return false;
    }

    public int RegisterGuest(string name, string ssn, string phone, string email)
    {
        int newID = _dbconn.ExecuteScalar<int>("INSERT INTO Guest (Name, SSN, Phone, Email) VALUES (@Name, @SSN, @Phone, @Email); SELECT LAST_INSERT_ID();",
            new { Name = name, SSN = ssn, Phone = phone, Email = email });

        return newID;
    }
}