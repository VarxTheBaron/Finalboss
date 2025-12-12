using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class ReviewValidator
{
    IReviewRepository _reviewRepository;
    IBookingRepository _bookingRepository;

    public ReviewValidator(IReviewRepository reviewRepository, IBookingRepository bookingRepository)
    {
        _reviewRepository = reviewRepository;
        _bookingRepository = bookingRepository;
    }

    public bool ValidateReview(Review review)
    {
        if (_reviewRepository.ReviewExistsForBooking(review.BookingID)) return false;
        else if (_bookingRepository.BookingExists(review.BookingID)) return false;

        return true;
    }
}