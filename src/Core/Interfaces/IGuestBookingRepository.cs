using Core.Models;

namespace Core.Interfaces;

public interface IGuestBookingRepository
{
    public IEnumerable<Guest> GetGuestsFromBooking(int bookingID);
    public void AddGuestToBooking(int bookingID, int guestID);
    public void RemoveGuestFromBooking(int bookingID, int guestID);
}