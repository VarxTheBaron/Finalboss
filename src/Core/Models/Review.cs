namespace Core.Models;

public class Review : Entity
{
    public string? ReviewText { get; set; }
    public decimal Score { get; set; }

    [Obsolete("For Dapper only")]
    public Review()
    {
    }

    public Review(decimal score, string reviewText)
    {
        ReviewText = reviewText;
        Score = score;
    }

    public Review(decimal score) : this(score, "")
    {
    }


}