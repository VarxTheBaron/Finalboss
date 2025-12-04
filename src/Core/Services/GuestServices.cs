using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class GuestServices
{
    private IGuestRepository _guestRepository;
    public GuestServices(IGuestRepository guestRepository)
    {
        _guestRepository = guestRepository;
    }

    public int RegisterGuest(string name, string ssn, string phone, string email)
    {
        if (!GuestExists(ssn))
        {
            return _guestRepository.RegisterGuest(name, ssn, phone, email);
        }
        else
        {
            return -1;
        }

    }

    private bool GuestExists(string ssn)
    {
        IEnumerable<Guest> guests = _guestRepository.GetAllGuests();

        foreach (Guest g in guests)
        {
            if (g.SocialSecurityNumber == ssn)
            {
                return true;
            }
        }

        return false;
    }


}