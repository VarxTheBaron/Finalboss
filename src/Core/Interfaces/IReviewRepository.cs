using Core.Models;

namespace Core.Interfaces;

public interface IReviewRepository
{
    public bool EditReview(int reviewID, Review newReviewInfo);
    public int AddReview(int bookingID, Review review);
    public IEnumerable<Review> GetAllReviews();
    public IEnumerable<Review> GetReviewsBetweenDates(DateTime from, DateTime to);
    public decimal GetAverageScore();
    public decimal GetAverageScoreForSuite(int suiteID);
    public bool ReviewExistsForBooking(int bookingID);
}