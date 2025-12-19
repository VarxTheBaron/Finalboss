using Core.Models;
using Core.Services;

namespace UI.Views.BookingViews;

public class MissedBookingsView : BookingOveriew
{
    public MissedBookingsView(string menuName, string header, BookingServices bookingServices, GuestServices guestServices, SuiteServices suiteServices) : base(menuName, header, bookingServices, guestServices, suiteServices)
    {
    }

    protected override List<Booking> GetBookings()
    {
        List<Booking> bookings = _bookingServices.GetLateCheckInBookings().ToList();

        TrimBookings(ref bookings);
        SortBookings(ref bookings);

        return bookings;
    }

    private void TrimBookings(ref List<Booking> bookings)
    {
        for (int i = 0; i < bookings.Count; i++)
        {
            if (bookings[i].BookingStatus == Core.Enums.BookingStatus.Booked && bookings[i].EndDate > DateTime.Now)
            {
                bookings.RemoveAt(i);
                i--;
            }
        }
    }
}