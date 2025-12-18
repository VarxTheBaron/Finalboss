using System.Data;
using Core.Enums;
using Core.Interfaces;
using Core.Models;
using Dapper;

namespace InfraStructure.DB;

public class SqlBookingRepository : IBookingRepository
{
    private IDbConnection _dbconn;
    private SqlGuestBookingRepository _sqlGuestBookingRepository;

    public SqlBookingRepository(IDbConnection dbconn, SqlGuestBookingRepository sqlGuestBookingRepository)
    {
        _dbconn = dbconn;
        _sqlGuestBookingRepository = sqlGuestBookingRepository;
    }

    public int AddBooking(Booking booking)
    {
        // Console.WriteLine("inside AddBooking in SQL booking REPO");
        string query = @"
            INSERT INTO Booking (SuiteID, Price, ResponsibleGuestID, StartDate, EndDate, BookingStatusID, Notes) 
            VALUES (@SuiteId, @Price, @ResponsibleGuestId, @StartDate, @EndDate, 1, @Notes); SELECT LAST_INSERT_ID();";
        int newID;
        var transaction = _dbconn.BeginTransaction();

        try
        {
            // Console.WriteLine("trying step 1");
            newID = _dbconn.ExecuteScalar<int>(query, new
            {
                SuiteId = booking.SuiteID,
                Price = booking.Price,
                ResponsibleGuestId = booking.ResponsibleGuestID,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                BookingStatusId = BookingStatusToInt(booking.BookingStatus),
                Notes = booking.Notes
            }, transaction
            );
            // Console.WriteLine("step 1 succeeded! newID: " + newID + " \ntrying step 2, responsible guest: ");
            _sqlGuestBookingRepository.AddGuestToBooking(newID, booking.ResponsibleGuestID, transaction);
            // Console.WriteLine("trying step 3 commit");
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            newID = -1;
        }

        return newID;
    }

    public bool BookingExists(int bookingID)
    {
        try
        {
            GetBookingByID(bookingID);
            // Console.WriteLine("booking " + bookingID + " did exist, returning TRUE");
            return true;
        }
        catch
        {
            // Console.WriteLine("booking " + bookingID + " did not exist, returning FALSE");
            return false;
        }
    }

    public void CancelBooking(int bookingID)
    {
        string query = @"
        UPDATE Booking b
        SET b.BookingStatusID = @NewStatusID
        WHERE b.ID = @BookingID";

        _dbconn.Execute(query, new { NewStatusID = BookingStatusToDatabaseInt(BookingStatus.Canceled), BookingID = bookingID });
    }

    public void CheckIn(int bookingID)
    {
        string query = @"
        UPDATE Booking b
        SET b.BookingStatusID = @NewStatusID
        WHERE b.ID = @BookingID";

        _dbconn.Execute(query, new { NewStatusID = BookingStatusToDatabaseInt(BookingStatus.CheckedIn), BookingID = bookingID });
    }

    public void CheckOut(int bookingID)
    {
        string query = @"
        UPDATE Booking b
        SET b.BookingStatusID = @NewStatusID
        WHERE b.ID = @BookingID";

        _dbconn.Execute(query, new { NewStatusID = BookingStatusToDatabaseInt(BookingStatus.CheckedOut), BookingID = bookingID });
    }

    public IEnumerable<Booking> GetAllBookings()
    {
        string query = "SELECT * FROM Booking";

        var bookingsInfo = _dbconn.Query<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)>(query);

        List<Booking> bookings = BookingInfoToModel(bookingsInfo);

        return bookings;
    }

    public Booking GetBookingByID(int bookingID)
    {
        string query = "SELECT * FROM Booking b WHERE b.ID = @BookingID";

        var bookingInfo = _dbconn.QueryFirst<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)>(query,
        new { BookingID = bookingID });

        return BookingInfoToModel(bookingInfo);
    }

    public IEnumerable<Booking> GetBookingsByGuestID(int guestID)
    {
        string query = "SELECT * FROM Booking b WHERE b.ResponsibleGuestID = @SpecifiedID";

        var bookingsInfo = _dbconn.Query<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)>(query,
        new { SpecifiedID = guestID });

        List<Booking> bookings = BookingInfoToModel(bookingsInfo);

        return bookings;
    }

    public IEnumerable<Booking> GetBookingsBySuiteID(int suiteID)
    {
        string query = "SELECT * FROM Booking b WHERE b.SuiteID = @SpecifiedSuite";

        var bookingsInfo = _dbconn.Query<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)>(query,
        new { SpecifiedSuite = suiteID });

        List<Booking> bookings = BookingInfoToModel(bookingsInfo);

        return bookings;
    }

    public IEnumerable<Booking> GetCheckedInBookings()
    {
        string query = "SELECT * FROM Booking b WHERE b.BookingStatusID = @BookingStatusID;";

        var bookingsInfo = _dbconn.Query<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)>(query,
        new { BookingStatusID = BookingStatusToDatabaseInt(BookingStatus.CheckedIn) });

        List<Booking> bookings = BookingInfoToModel(bookingsInfo);
        return bookings;
    }

    public IEnumerable<Booking> GetFutureBookings()
    {
        string query = "SELECT * FROM Booking b WHERE b.StartDate >= NOW() AND b.BookingStatusID = @BookingStatusID;";

        var bookingsInfo = _dbconn.Query<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)>(query,
        new { BookingStatusID = BookingStatusToDatabaseInt(BookingStatus.Booked) });

        List<Booking> bookings = BookingInfoToModel(bookingsInfo);
        return bookings;
    }

    public IEnumerable<Booking> GetLateCheckInBookings()
    {
        string query = "SELECT * FROM Booking b WHERE b.StartDate <= NOW() AND b.BookingStatusID = @BookingStatusID;";

        var bookingsInfo = _dbconn.Query<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)>(query,
        new { BookingStatusID = BookingStatusToDatabaseInt(BookingStatus.Booked) });

        List<Booking> bookings = BookingInfoToModel(bookingsInfo);
        return bookings;
    }

    private List<Booking> BookingInfoToModel(IEnumerable<(int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes)> bookingsInfo)
    {
        List<Booking> bookings = [];

        foreach (var bi in bookingsInfo)
        {
            Booking booking = new Booking(bi.SuiteID, bi.Price, bi.ResponsibleGuestID, bi.StartDate, bi.EndDate, bi.Notes) { Id = bi.ID };
            booking.BookingStatus = IDToBookingStatus(bi.BookingStatusID);
            booking.CheckoutTime = bi.CheckOutTime;

            bookings.Add(booking);
        }

        return bookings;
    }

    private Booking BookingInfoToModel((int ID, int SuiteID, decimal Price, int ResponsibleGuestID, DateTime StartDate, DateTime EndDate, DateTime? CheckOutTime, int BookingStatusID, string Notes) bookingInfo)
    {
        Booking booking = new Booking(bookingInfo.SuiteID, bookingInfo.Price, bookingInfo.ResponsibleGuestID, bookingInfo.StartDate, bookingInfo.EndDate, bookingInfo.Notes) { Id = bookingInfo.ID };
        booking.BookingStatus = IDToBookingStatus(bookingInfo.BookingStatusID);
        booking.CheckoutTime = bookingInfo.CheckOutTime;

        return booking;
    }

    private BookingStatus IDToBookingStatus(int bookingStatusID)
    {
        if (bookingStatusID == 2) return BookingStatus.CheckedIn;
        else if (bookingStatusID == 3) return BookingStatus.CheckedOut;
        else if (bookingStatusID == 4) return BookingStatus.Canceled;
        else return BookingStatus.Booked;
    }

    private int BookingStatusToInt(BookingStatus bookingStatus)
    {
        if (bookingStatus == BookingStatus.CheckedIn) return 1;
        else if (bookingStatus == BookingStatus.CheckedOut) return 2;
        else if (bookingStatus == BookingStatus.Canceled) return 3;
        else return 0;
    }

    private int BookingStatusToDatabaseInt(BookingStatus bookingStatus)
    {
        return BookingStatusToInt(bookingStatus) + 1;
    }
}