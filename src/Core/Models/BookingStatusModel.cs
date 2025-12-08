namespace Core.Models;

public class BookingStatusModel : Entity
{
    public string Name { get; set; }

    [Obsolete("For Dapper only")]
    public BookingStatusModel()
    {
    }

    public BookingStatusModel(string name)
    {
        Name = name;
    }
}