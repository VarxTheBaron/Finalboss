using System.Data;
using Core.Interfaces;
using Core.Models;
using Dapper;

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
        string query;

        if (review.ReviewText != null) query = "INSERT INTO Review (BookingID, Score, ReviewText) VALUES (@BookingID, @Score, @ReviewText);";
        else query = "INSERT INTO Review (BookingID, Score) VALUES (@BookingID, @Score);";

        query += " SELECT LAST_INSERT_ID();";
        int newID;

        if (review.ReviewText != null) newID = _dbconn.ExecuteScalar<int>(query, new { BookingID = review.BookingID, Score = review.Score, ReviewText = review.ReviewText });
        else newID = _dbconn.ExecuteScalar<int>(query, new { BookingID = review.BookingID, Score = review.Score });

        return newID;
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
        string query = "SELECT * FROM Review r WHERE r.BookingID = @BookingId;";

        try
        {
            Review review = _dbconn.QuerySingle<Review>(query, new { BookingId = bookingID });
            return true;
        }
        catch
        {
            return false;
        }
    }
}