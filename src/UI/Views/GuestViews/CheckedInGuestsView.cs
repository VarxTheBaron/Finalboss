using Core.Models;
using Core.Services;

namespace UI.Views.GuestViews;

public class CheckedInGuestsView : ViewGuests
{
    public CheckedInGuestsView(string menuName, GuestServices guestServices) : base(menuName, guestServices)
    {
    }

    public override IEnumerable<Guest> GetGuests()
    {
        return _guestServices.GetCheckedInGuests();
    }
}