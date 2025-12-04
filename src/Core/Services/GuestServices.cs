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
        if (!ValidateGuest(name, ssn, phone, email) || GuestExists(ssn))
        {
            return -1;
        }
        else
        {
            return _guestRepository.RegisterGuest(name, ssn, phone, email);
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

    private bool ValidateGuest(string name, string ssn, string phone, string email)
    {
        GuestValidator validator = new GuestValidator();
        bool check = validator.ValidateGuestInformation(name, ssn, phone, email);
        return check;
    }


}