using Core.Interfaces;
using Core.Models;
using Core.Services.Validators;

namespace Core.Services;

public class ReviewServices
{
    IReviewRepository _reviewRepository;
    IBookingRepository _bookingRepository;

    public ReviewServices(IReviewRepository reviewRepository, IBookingRepository bookingRepository)
    {
        _reviewRepository = reviewRepository;
        _bookingRepository = bookingRepository;
    }

    public int AddReview(Review review)
    {
        ReviewValidator validator = new ReviewValidator(_reviewRepository, _bookingRepository);

        if (!validator.ValidateReview(review))
        {
            return -1;
        }

        return _reviewRepository.AddReview(review);
    }
}