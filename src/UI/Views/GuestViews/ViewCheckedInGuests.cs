using Core.Models;
using Core.Services;

namespace UI.Views.GuestViews;

public class ViewCheckedInGuests : ViewGuests
{
    public ViewCheckedInGuests(string menuName, GuestServices guestServices) : base(menuName, guestServices)
    {
    }

    public override IEnumerable<Guest> GetGuests()
    {
        return _guestServices.GetCheckedInGuests();
    }
}