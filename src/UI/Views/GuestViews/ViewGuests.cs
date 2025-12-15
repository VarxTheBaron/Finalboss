using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.GuestViews;

public abstract class ViewGuests(string menuName, GuestServices guestServices) : ISubMenu
{
    protected GuestServices _guestServices = guestServices;

    public string MenuName { get; set; } = menuName;

    public void Run()
    {
        Console.Clear();

        List<Guest> guests = GetGuests().ToList();
        RemoveDuplicateGuests(ref guests);

        foreach (Guest g in guests)
        {
            if (g.Phone != null && g.Email != null)
                Console.WriteLine($"(ID {g.Id}) {g.Name} - {g.SocialSecurityNumber} - {g.Phone} - {g.Email}\n");
            else
                Console.WriteLine($"(ID {g.Id}) {g.Name} - {g.SocialSecurityNumber}\n");
        }

        UserInput.WaitUntilKeyPress();
    }

    public virtual IEnumerable<Guest> GetGuests()
    {
        IEnumerable<Guest> guests = [];

        return guests;
    }

    private void RemoveDuplicateGuests(ref List<Guest> guests)
    {
        for (int i = 0; i < guests.Count; i++)
        {
            for (int u = 0; u < guests.Count; u++)
            {
                if (i == u)
                    continue;

                if (guests[i].Id == guests[u].Id)
                {
                    guests.RemoveAt(u);
                }
            }
        }
    }
}