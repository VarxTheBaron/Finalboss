using System.Data;
using Core.Interfaces;
using Core.Models;

namespace InfraStructure.DB;

public class SqlBookingRepository : IBookingRepository
{
    private IDbConnection _dbconn;

    public SqlBookingRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }

    public int AddBooking(Booking booking)
    {
        throw new NotImplementedException();
    }

    public bool BookingExists(int bookingID)
    {
        throw new NotImplementedException();
    }

    public void CancelBooking(int bookingID)
    {
        throw new NotImplementedException();
    }

    public void CheckIn(int bookingID)
    {
        throw new NotImplementedException();
    }

    public void CheckOut(int bookingID)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Booking> GetAllBookings()
    {
        throw new NotImplementedException();
    }

    public Booking GetBookingByID(int bookingID)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Booking> GetBookingsByGuestID(int guestID)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Booking> GetBookingsBySuiteID(int suiteID)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Booking> GetCheckedInBookings()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Booking> GetFutureBookings()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Booking> GetLateCheckInBookings()
    {
        throw new NotImplementedException();
    }
}