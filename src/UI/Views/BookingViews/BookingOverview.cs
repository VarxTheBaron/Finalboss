using Core.Models;
using Core.Services;
using UI.Interfaces;

namespace UI.Views.BookingViews;

public abstract class BookingOveriew : ISubMenu
{
    protected BookingServices _bookingServices;
    protected GuestServices _guestServices;
    protected SuiteServices _suiteServices;

    private string _header;

    public string MenuName { get; set; }

    public BookingOveriew(string menuName, string header, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices)
    {
        MenuName = menuName;
        _header = header;
        _bookingServices = bookingServices;
        _guestServices = guestServices;
        _suiteServices = suiteServices;
    }

    public void Run()
    {
        Console.Clear();
        List<Booking> bookings = _bookingServices.GetLateCheckInBookings().ToList();

        Console.WriteLine(_header);
        ShowBookings();
        Console.WriteLine(_header);

        UserInput.WaitUntilKeyPress();
    }

    private void ShowBookings()
    {
        List<Booking> bookings = GetBookings();
        for (int i = 0; i < bookings.Count; i++)
        {
            string line = $"{i + 1}) ";

            Guest guest;
            if (_guestServices.TryGetGuest(bookings[i].ResponsibleGuestID, out guest))
            {
                line += $"Booking by: {guest.Name} - {guest.SocialSecurityNumber} - {guest.Phone} - {guest.Email}";
            }

            Suite suite = _suiteServices.GetSuiteByID(bookings[i].SuiteID);
            line += $"\n\tBooked suite: {suite.SuiteNumber}";
            line += $"\n\tFrom: {bookings[i].StartDate.ToString("yyyyMMdd")}\tTo: {bookings[i].EndDate.ToString("yyyyMMdd")}";

            if (!string.IsNullOrWhiteSpace(bookings[i].Notes))
            {
                line += $"\n\tNotes: {bookings[i].Notes}";
            }


            Console.WriteLine(line);
        }
    }

    protected virtual List<Booking> GetBookings()
    {
        return [];
    }

    protected virtual void SortBookings(ref List<Booking> bookings)
    {
        for (int i = 0; i < bookings.Count; i++)
        {
            for (int u = 0; u < bookings.Count - 1; u++)
            {
                if (bookings[u].StartDate > bookings[u + 1].StartDate)
                {
                    Booking holder = bookings[u];
                    bookings[u] = bookings[u + 1];
                    bookings[u + 1] = holder;
                }
            }
        }
    }
}