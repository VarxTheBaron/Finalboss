using Core.Models;
using Core.Services;

namespace UI.Views.GuestViews;

public class LateGuestsView : ViewGuests
{
    public LateGuestsView(string menuName, GuestServices guestServices) : base(menuName, guestServices)
    {
    }

    public override IEnumerable<Guest> GetGuests()
    {
        return _guestServices.GetLateCheckinGuests();
    }
}