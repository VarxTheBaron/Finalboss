using Core.Interfaces;
using Core.Models;

namespace UnitTests.Fakes;

public class FakeReviewRepository : IReviewRepository
{
    public List<Review> reviews = [];

    public int AddReview(int bookingID, Review review)
    {
        throw new NotImplementedException();
    }

    public bool EditReview(int reviewID, Review newReviewInfo)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Review> GetAllReviews()
    {
        throw new NotImplementedException();
    }

    public decimal GetAverageScore()
    {
        throw new NotImplementedException();
    }

    public decimal GetAverageScoreForSuite(int suiteID)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Review> GetReviewsBetweenDates(DateTime from, DateTime to)
    {
        throw new NotImplementedException();
    }

    public bool ReviewExistsForBooking(int bookingID)
    {
        throw new NotImplementedException();
    }
}