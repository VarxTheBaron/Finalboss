using Core.Models;
using Core.Services;

namespace UI.Views.ReviewViews;

public class AverageScoreBetweenDatesView : ListReviewsView
{
    private int _maxDecimalCountInScore = 2;

    private ReviewServices _reviewServices;

    public AverageScoreBetweenDatesView(string menuName, string header, ReviewServices reviewServices) : base(menuName, header)
    {
        _reviewServices = reviewServices;
    }

    protected override string GetReviewInfo()
    {
        DateTime toDate;
        DateTime fromDate;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Type to and from dates to get all the reviews between said dates.");

            fromDate = UserInput.GetDateTime("From date (yyyyMMdd) >");
            toDate = UserInput.GetDateTime("To date (yyyyMMdd) >");

            if (toDate > fromDate)
            {
                break;
            }

            Console.WriteLine("From date must be before to date!");
            UserInput.WaitUntilKeyPress();
        }

        List<Review> reviews = _reviewServices.GetReviewsBetweenDates(fromDate, toDate).ToList();

        if (reviews.Count < 1)
        {
            return $"No reviews found between {fromDate.ToString(UserInput.DateFormat)} and {toDate.ToString(UserInput.DateFormat)}.";
        }

        double averageScore = Math.Round(GetAverageScore(reviews), _maxDecimalCountInScore);

        string info = $"The average score between {fromDate.ToString(UserInput.DateFormat)} and {toDate.ToString(UserInput.DateFormat)} is: {averageScore}";

        return info;
    }

    private double GetAverageScore(List<Review> reviews)
    {
        double averageScore = 0;

        foreach (Review review in reviews)
        {
            averageScore += review.Score;
        }

        if (reviews.Count > 0)
        {
            averageScore = averageScore / reviews.Count;
        }

        return averageScore;
    }
}