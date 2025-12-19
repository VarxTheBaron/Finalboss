using Core.Models;
using Core.Services;

namespace UI;

public static class ConsoleOutput
{
    public static void ShowBookings(List<Booking> bookings, GuestServices guestServices, SuiteServices suiteServices)
    {
        for (int i = 0; i < bookings.Count; i++)
        {
            string line = $"{i + 1}) ";

            Guest guest;
            if (guestServices.TryGetGuest(bookings[i].ResponsibleGuestID, out guest))
            {
                line += $"Booking by: {guest.Name} - {guest.SocialSecurityNumber} - {guest.Phone} - {guest.Email}";
            }

            Suite suite = suiteServices.GetSuiteByID(bookings[i].SuiteID);
            line += $"\n\tBooked suite: {suite.SuiteNumber}";
            line += $"\n\tFrom: {bookings[i].StartDate.ToString("yyyyMMdd")}\tTo: {bookings[i].EndDate.ToString("yyyyMMdd")}";
            line += $"\n\tCurrent booking Status: " + bookings[i].BookingStatus;

            if (!string.IsNullOrWhiteSpace(bookings[i].Notes))
            {
                line += $"\n\tNotes: {bookings[i].Notes}";
            }


            Console.WriteLine(line);
        }
    }

    public static void ShowSuites(List<Suite> suites)
    {
        for (int i = 0; i < suites.Count; i++)
        {
            Console.WriteLine($"{i + 1}) {suites[i].SuiteNumber}");
            Console.WriteLine($"\tPrice: {suites[i].Price}\n\tCapacity: {suites[i].SuiteCapacity}\n\tSuite type: {suites[i].SuiteType.Name}");
        }
    }
}