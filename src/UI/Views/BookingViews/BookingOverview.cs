using Core.Models;
using Core.Services;

namespace UI.Views.BookingViews;

public abstract class BookingOveriew
{
    private GuestServices _guestServices;
    private SuiteServices _suiteServices;

    public BookingOveriew(GuestServices guestServices, SuiteServices suiteServices)
    {
        _guestServices = guestServices;
        _suiteServices = suiteServices;
    }

    protected void ShowBookings(List<Booking> bookings)
    {
        for (int i = 0; i < bookings.Count; i++)
        {
            string line = $"{i + 1}) ID: {bookings[i].Id}";

            Guest guest;
            if (_guestServices.TryGetGuest(bookings[i].ResponsibleGuestID, out guest))
            {
                line += $"Booking by: {guest.Name} - {guest.SocialSecurityNumber} - {guest.Phone} - {guest.Email}";
            }

            Suite suite = _suiteServices.GetSuiteByID(bookings[i].SuiteID);
            line += $"\n\tBooked suite: {suite.SuiteNumber}";
            line += $"\n\tFrom: {bookings[i].StartDate.ToString("yyyyMMdd")}\tTo: {bookings[i].EndDate.ToString("yyyyMMdd")}";


            Console.WriteLine(line);
        }
    }
}