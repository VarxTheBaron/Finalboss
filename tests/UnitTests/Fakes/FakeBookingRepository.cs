using Core.Interfaces;
using Core.Models;
using Core.Enums;

namespace UnitTests.Fakes;

public class FakeBookingRepository : IBookingRepository, IGuestBookingRepository
{
    public List<int> guestsBookings = [];

    public List<Booking> bookings = [
        new(1, 500m, 1, DateTime.Today, DateTime.Today.AddDays(1)),
        new(1, 500m, 1, DateTime.Today.AddDays(5), DateTime.Today.AddDays(7))];

    public int AddBooking(Booking booking)
    {
        bookings.Add(booking);
        AddGuestToBooking(booking.Id, booking.ResponsibleGuestID);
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
        List<Guest> guests = [];
        foreach (int i in guestsBookings)
        {
            guests.Add(new Guest($"Johnny john", "19901010-1234", "0701234567", "abc@abc.com"));
        }

        return guests;
    }

    public void AddGuestToBooking(int bookingID, int guestID)
    {
        guestsBookings.Add(guestID);
    }

    public void RemoveGuestFromBooking(int bookingID, int guestID)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Booking> GetBookingsBySuiteID(int suiteID)
    {
        List<Booking> suiteBookings = [];

        foreach (Booking b in bookings)
        {
            suiteBookings.Add(b);
        }

        return suiteBookings;
    }

    public bool BookingExists(int bookingID)
    {
        if (bookingID > 0 && bookingID <= bookings.Count)
            return true;

        return false;
    }
}