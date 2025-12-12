using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeReviewRepository : IReviewRepository
{
    public List<Review> reviews = [];

    public int AddReview(Review review)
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

    public double GetAverageScore()
    {
        double totalScore = 0;
        foreach (Review r in reviews)
        {
            totalScore += r.Score;
        }
        return totalScore / reviews.Count;
    }

    public double GetAverageScoreForSuite(int suiteID)
    {
        double averageSuiteScore = Random.Shared.NextDouble();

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