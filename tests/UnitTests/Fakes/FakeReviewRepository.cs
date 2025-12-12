using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeReviewRepository : IReviewRepository
{
    public List<Review> reviews = [];
    public decimal averageSuiteScore = 2.5m;

    public int AddReview(int bookingID, Review review)
    {
        reviews.Add(review);
        return reviews.Count;
    }

    public void EditReview(int reviewID, Review newReviewInfo)
    {
        reviews[reviewID] = newReviewInfo;
    }

    public IEnumerable<Review> GetAllReviews()
    {
        return reviews;
    }

    public decimal GetAverageScore()
    {
        decimal totalScore = 0;
        foreach (Review r in reviews)
        {
            totalScore += r.Score;
        }
        return totalScore / reviews.Count;
    }

    public decimal GetAverageScoreForSuite(int suiteID)
    {
        return averageSuiteScore;
    }

    public IEnumerable<Review> GetReviewsBetweenDates(DateTime from, DateTime to)
    {
        return reviews;
    }

    public bool ReviewExistsForBooking(int bookingID)
    {
        foreach (Review r in reviews)
        {
            if (r.BookingID == bookingID) return true;
        }

        return false;
    }
}