using System.Data;
using Core.Interfaces;
using Core.Models;

namespace InfraStructure.DB;

public class SqlReviewRepository : IReviewRepository
{
    private IDbConnection _dbconn;

    public SqlReviewRepository(IDbConnection dbconn)
    {
        _dbconn = dbconn;
    }

    public int AddReview(Review review)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Review> GetAllReviews()
    {
        throw new NotImplementedException();
    }

    public double GetAverageScore()
    {
        throw new NotImplementedException();
    }

    public double GetAverageScore(int suiteID)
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