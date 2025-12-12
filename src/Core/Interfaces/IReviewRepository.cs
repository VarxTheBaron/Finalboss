using Core.Models;

namespace Core.Interfaces;

public interface IReviewRepository
{
    public int AddReview(Review review);
    public void EditReview(int reviewID, Review newReviewInfo);
    public IEnumerable<Review> GetAllReviews();
    public IEnumerable<Review> GetReviewsBetweenDates(DateTime from, DateTime to);
    public double GetAverageScore();
    public double GetAverageScoreForSuite(int suiteID);
    public bool ReviewExistsForBooking(int bookingID);
}