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
        string query = "SELECT * FROM Review;";

        IEnumerable<Review> reviews = _dbconn.Query<Review>(query);

        return reviews;
    }

    public double GetAverageScore()
    {
        double score;

        string query = "SELECT AVG(r.Score) From Review r;";

        score = _dbconn.QuerySingle<double>(query);

        return score;
    }

    public double GetAverageScore(int suiteID)
    {
        double score;

        string query = @"
            SELECT AVG(r.Score) 
            From Review r
            JOIN Booking b ON R.BookingID = b.ID
            JOIN Suite s ON b.SuiteID = s.ID
            WHERE s.ID = @SuiteId;";

        score = _dbconn.QuerySingle<double>(query, new { SuiteId = suiteID });

        return score;
    }

    public IEnumerable<Review> GetReviewsBetweenDates(DateTime from, DateTime to)
    {
        string query = @"
        SELECT r.ID, r.BookingID, r.Score, r.ReviewText 
        FROM Review r
        JOIN Booking b ON r.BookingID = b.ID
        WHERE b.CheckoutTime >= @FromDate AND b.CheckoutTime <= @ToDate;";

        IEnumerable<Review> reviews = _dbconn.Query<Review>(query, new { FromDate = from, ToDate = to });

        return reviews;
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