using Core.Models;

namespace Core.Interfaces;

public interface IReviewRepository
{
    public int AddReview(int bookingID, Review review);
    public bool EditReview(int reviewID, Review newReviewInfo);
    public IEnumerable<Review> GetAllReviews();
    public IEnumerable<Review> GetReviewsBetweenDates(DateTime from, DateTime to);
    public decimal GetAverageScore();
    public decimal GetAverageScoreForSuite(int suiteID);
    public bool ReviewExistsForBooking(int bookingID);
}