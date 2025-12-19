using Core.Services;
using UI.Interfaces;

namespace UI.Views.ReviewViews;

public class AverageScoreView : ListReviewsView
{
    private int _maxDecimalCountInScore = 2;

    private ReviewServices _reviewServices;

    public AverageScoreView(string menuName, string header, ReviewServices reviewServices) : base(menuName, header)
    {
        _reviewServices = reviewServices;
    }

    protected override string GetReviewInfo()
    {
        double averageScore = _reviewServices.GetAverageScore();

        averageScore = Math.Round(averageScore, _maxDecimalCountInScore);

        string info = $"The average score for the hotel is: {averageScore}";

        return info;
    }
}