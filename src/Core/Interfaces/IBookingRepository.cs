using Core.Models;

namespace Core.Interfaces;

public interface IBookingRepository
{
    public IEnumerable<Booking> GetAllBookings();
    public IEnumerable<Booking> GetLateCheckInBookings();
    public IEnumerable<Booking> GetCheckedInBookings();
    public IEnumerable<Booking> GetFutureBookings();
    public IEnumerable<Booking> GetBookingsByGuestID(int guestID);
    public IEnumerable<Booking> GetBookingsBySuiteID(int suiteID);
    public Booking GetBookingByID(int bookingID);
    public bool BookingExists(int bookingID);
    public int AddBooking(Booking booking);
    public void CheckIn(int bookingID);
    public void CheckOut(int bookingID);
    public void CancelBooking(int bookingID);
}