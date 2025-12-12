namespace Core.Models;

public class Review : Entity
{
    public int BookingID { get; set; }
    public string? ReviewText { get; set; }
    public decimal Score { get; set; }

    [Obsolete("For Dapper only")]
    public Review()
    {
    }

    public Review(int bookingID, decimal score, string reviewText) : this(bookingID, score)
    {
        ReviewText = reviewText;
    }

    public Review(int bookingID, decimal score)
    {
        BookingID = bookingID;
        Score = score;
    }


}