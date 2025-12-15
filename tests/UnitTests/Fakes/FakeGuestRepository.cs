using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeGuestRepository : IGuestRepository
{

    public List<Guest> guests = [
        new("Johnny JohnJohn", "19901010-1337", "0701234567", "johnny@abc.com"),
        new("Johnny boy", "19901010-1010", "0701234569", "dragonslayer@abc.com")];
    public int RegisterGuest(string name, string ssn, string phone, string email)
    {
        Guest guest = new Guest(name, ssn, phone, email);
        guests.Add(guest);
        return guests.Count;
    }

    public IEnumerable<Guest> GetAllGuests()
    {
        return guests;
    }

    public IEnumerable<Guest> GetCheckedInGuests()
    {
        throw new NotImplementedException();
    }


    public IEnumerable<Guest> GetLateCheckinGuests()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Guest> GetLateToCheckoutGuests()
    {
        throw new NotImplementedException();
    }

    // public Guest GetGuestByID(int id)
    // {
    //     return guests[id - 1];
    // }

    // public Guest GetGuestBySSN(string ssn)
    // {
    //     throw new NotImplementedException();
    // }

    public bool GuestExists(int id)
    {
        if (id > 0 && id <= guests.Count)
            return true;
        else
            return false;
    }

    public bool GuestExists(string ssn)
    {
        IEnumerable<Guest> guests = GetAllGuests();

        foreach (Guest g in guests)
        {
            if (g.SocialSecurityNumber == ssn) return true;
        }

        return false;
    }
}