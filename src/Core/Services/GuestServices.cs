using Core.Interfaces;
using Core.Services.Validators;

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
        if (!ValidateGuest(name, ssn, phone, email) || _guestRepository.GuestExists(ssn))
        {
            return -1;
        }
        else
        {
            return _guestRepository.RegisterGuest(name, ssn, phone, email);
        }

    }

    private bool ValidateGuest(string name, string ssn, string phone, string email)
    {
        GuestValidator validator = new GuestValidator();
        bool check = validator.ValidateGuestInformation(name, ssn, phone, email);
        return check;
    }


}