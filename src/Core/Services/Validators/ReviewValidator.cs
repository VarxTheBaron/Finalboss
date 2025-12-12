using Core.Interfaces;
using Core.Models;

namespace Core.Services.Validators;

public class ReviewValidator
{
    IReviewRepository _reviewRepository;
    IBookingRepository _bookingRepository;

    public static int ScoreLowerLimit { get; } = 1;
    public static int ScoreHigherLimit { get; } = 5;
    public static int ReviewTextMaxLength { get; } = 500;

    public ReviewValidator(IReviewRepository reviewRepository, IBookingRepository bookingRepository)
    {
        _reviewRepository = reviewRepository;
        _bookingRepository = bookingRepository;
    }

    public bool ValidateReview(Review review)
    {
        if (_reviewRepository.ReviewExistsForBooking(review.BookingID)) return false;
        else if (!_bookingRepository.BookingExists(review.BookingID)) return false;
        else if (!ScoreLimitCheck(review.Score)) return false;

        if (review.ReviewText != null)
        {
            if (review.ReviewText.Length > ReviewTextMaxLength)
            {
                return false;
            }
        }

        return true;
    }

    public bool ScoreLimitCheck(double score)
    {
        if (score < ScoreLowerLimit) return false;
        else if (score > ScoreHigherLimit) return false;

        return true;
    }
}