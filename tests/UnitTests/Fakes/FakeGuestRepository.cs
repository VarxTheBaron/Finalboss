using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeGuestRepository : IGuestRepository
{

    public List<Guest> guests = new List<Guest>();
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

    public Guest GetGuestByID(int id)
    {
        throw new NotImplementedException();
    }

    public Guest GetGuestBySSN(string ssn)
    {
        throw new NotImplementedException();
    }

}