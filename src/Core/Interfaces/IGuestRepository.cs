using Core.Models;

namespace Core.Interfaces;

public interface IGuestRepository
{
    public int RegisterGuest(string name, string ssn, string phone, string email);
    public Guest[] GetAllGuests();
    public Guest[] GetCheckedInGuests();
    public Guest[] GetLateCheckinGuests();
    public Guest[] GetLateToCheckoutGuests();
    public Guest GetGuestByID(int id);
}