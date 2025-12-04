using Core.Models;

namespace Core.Interfaces;

public interface IReviewRepository
{
    public decimal GetAverageScoreForSuite(int suiteID);
    public decimal GetAverageScoreOverall();
    public Review[] GetAllReviews();
    public Review[] GetReviewsBetweenDates(DateTime from, DateTime to);

}