using Core.Models;
using Core.Services;
using Core.Services.Validators;
using UI.Interfaces;

namespace UI.Views.ReviewViews;

public class MakeReviewView : ISubMenu
{
    public string MenuName { get; set; }

    private ReviewServices _reviewServices;

    private int _bookingID;
    private double _minScore, _maxScore;
    private int _reviewTextMaxLength;

    public MakeReviewView(string menuName, int bookingID, ReviewServices reviewServices)
    {
        MenuName = menuName;
        _reviewServices = reviewServices;
        _minScore = ReviewValidator.ScoreLowerLimit;
        _maxScore = ReviewValidator.ScoreHigherLimit;
        _reviewTextMaxLength = ReviewValidator.ReviewTextMaxLength;
        _bookingID = bookingID;
    }

    public void Run()
    {
        Review? review = GetReview();
        if (review == null) return;

        int newReviewID = _reviewServices.AddReview(review);

        if (newReviewID > 0)
        {
            Console.WriteLine("Adding review succeeded!");
        }
        else
        {
            Console.WriteLine("Failed to add review...");
        }

        UserInput.WaitUntilKeyPress();
    }

    private Review? GetReview()
    {
        while (true)
        {
            double score = GetScore();
            if (score == 0) return null;

            string? reviewText = GetReviewText();

            Review review;

            if (reviewText == null)
            {
                review = new Review(_bookingID, score);
            }
            else
            {
                review = new Review(_bookingID, score, reviewText);
            }

            return review;
        }
    }

    private double GetScore()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"What score did the guest leave? {_minScore} to {_maxScore}.");
            double score = UserInput.GetIntKey("Score (0 to cancel) >");
            if (score == 0 || (score >= _minScore && score <= _maxScore))
                return score;
        }
    }

    private string? GetReviewText()
    {
        while (true)
        {
            Console.WriteLine($"Did the guest leave any feedback? ({_reviewTextMaxLength} character limit)");
            string? reviewText = UserInput.GetString("Guest feedback (0 to skip this step) >");

            if (reviewText == "0") return null;

            return reviewText;
        }
    }
}