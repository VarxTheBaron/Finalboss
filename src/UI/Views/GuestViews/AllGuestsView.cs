using Core.Models;
using Core.Services;

namespace UI.Views.GuestViews;

public class AllGuestsView : ViewGuests
{
    public AllGuestsView(string menuName, GuestServices guestServices) : base(menuName, guestServices)
    {
    }

    public override IEnumerable<Guest> GetGuests()
    {
        return _guestServices.GetAllGuests();
    }
}