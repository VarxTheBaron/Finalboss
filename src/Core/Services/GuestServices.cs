using Core.Interfaces;

namespace Core.Services;

public class GuestServices
{
    private IGuestRepository _guestRepository;
    public GuestServices(IGuestRepository guestRepository)
    {
        _guestRepository = guestRepository;
    }


}