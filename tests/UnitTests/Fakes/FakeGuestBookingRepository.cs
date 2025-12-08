using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeGuestBookingRepository : IGuestBookingRepository
{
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