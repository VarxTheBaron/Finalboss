using Core.Interfaces;
using Core.Models;
using Core.Enums;

namespace UnitTests.Fakes;

public class FakeBookingRepository : IBookingRepository, IGuestBookingRepository
{
    public List<Booking> bookings = [
        new(1, 500m, 1, DateTime.Today, DateTime.Today.AddDays(1), BookingStatus.Booked),
        new(1, 500m, 1, DateTime.Today.AddDays(5), DateTime.Today.AddDays(7), BookingStatus.Booked)];

    public int AddBooking(Booking booking)
    {
        bookings.Add(booking);
        return bookings.Count;
    }

    public void CheckIn(int bookingID)
    {
        bookings[bookingID - 1].BookingStatus = BookingStatus.CheckedIn;
    }

    public void CheckOut(int bookingID)
    {
        bookings[bookingID - 1].BookingStatus = BookingStatus.CheckedOut;
    }

    public void CancelBooking(int bookingID)
    {
        bookings[bookingID - 1].BookingStatus = BookingStatus.Canceled;
    }

    public IEnumerable<Booking> GetAllBookings()
    {
        return bookings;
    }

    public Booking GetBookingByID(int bookingID)
    {
        return bookings[bookingID - 1];
    }

    public IEnumerable<Booking> GetBookingsByGuestID(int guestID)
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

    public IEnumerable<Guest> GetGuestsFromBooking(int bookingID)
    {
        throw new NotImplementedException();
    }

    public void AddGuestToBooking(int bookingID, int guestID)
    {
        throw new NotImplementedException();
    }

    public void RemoveGuestFromBooking(int bookingID, int guestID)
    {
        throw new NotImplementedException();
    }
}