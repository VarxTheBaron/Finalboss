namespace Core.Models;

public class BookingStatus : Entity
{
    public string Name { get; set; }

    [Obsolete("For Dapper only")]
    public BookingStatus()
    {
    }

    public BookingStatus(string name)
    {
        Name = name;
    }
}