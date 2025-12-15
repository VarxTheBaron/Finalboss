using Core.Models;

namespace Core.Interfaces;

public interface IGuestRepository
{
    public int RegisterGuest(string name, string ssn, string phone, string email);
    public IEnumerable<Guest> GetAllGuests();
    public IEnumerable<Guest> GetCheckedInGuests();
    public IEnumerable<Guest> GetLateCheckinGuests();
    public IEnumerable<Guest> GetLateToCheckoutGuests();
    // public Guest GetGuestByID(int id);   // Not used anywhere
    // public Guest GetGuestBySSN(string ssn);
    public bool GuestExists(int id);
    public bool GuestExists(string ssn);
}