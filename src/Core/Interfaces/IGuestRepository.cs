using Core.Models;

namespace Core.Interfaces;

public interface IGuestRepository
{
    public int RegisterGuest(string name, string ssn, string phone, string email);
    public List<Guest> GetAllGuests();
    public List<Guest> GetCheckedInGuests();
    public List<Guest> GetLateCheckinGuests();
    public List<Guest> GetLateToCheckoutGuests();
    public Guest GetGuestByID(int id);
}