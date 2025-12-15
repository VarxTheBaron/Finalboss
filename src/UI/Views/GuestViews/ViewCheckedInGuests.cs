using Core.Models;
using Core.Services;

namespace UI.Views.GuestViews;

public class ViewCheeckedInGuests : ViewGuests
{
    public ViewCheeckedInGuests(string menuName, GuestServices guestServices) : base(menuName, guestServices)
    {
    }

    public override IEnumerable<Guest> GetGuests()
    {
        return _guestServices.GetCheckedInGuests();
    }
}