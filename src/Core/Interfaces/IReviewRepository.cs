using Core.Models;

namespace Core.Interfaces;

public interface IReviewRepository
{
    public int AddReview(int bookingID, Review review);
    public decimal GetAverageScoreForSuite(int suiteID);
    public decimal GetAverageScoreOverall();
    public IEnumerable<Review> GetAllReviews();
    public IEnumerable<Review> GetReviewsBetweenDates(DateTime from, DateTime to);

}