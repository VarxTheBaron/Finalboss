using Core.Models;
using Core.Services;

namespace UI.Views.GuestViews;

public class ViewAllGuests : ViewGuests
{
    public ViewAllGuests(string menuName, GuestServices guestServices) : base(menuName, guestServices)
    {
    }

    public override IEnumerable<Guest> GetGuests()
    {
        return _guestServices.GetAllGuests();
    }
}