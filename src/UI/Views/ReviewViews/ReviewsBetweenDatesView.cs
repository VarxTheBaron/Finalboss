using Core.Models;
using Core.Services;

namespace UI.Views.ReviewViews;

public class ReviewsBetweenDatesView : ListReviewsView
{
    private ReviewServices _reviewServices;

    public ReviewsBetweenDatesView(string menuName, string header, ReviewServices reviewServices) : base(menuName, header)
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

        string info = ConsoleOutput.ReviewsToString(reviews);

        return info;
    }
}