using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class ReviewServices
{
    IReviewRepository _reviewRepository;

    public ReviewServices(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public int AddReview(Review review)
    {
        ReviewValidator validator = new ReviewValidator(_reviewRepository);

        if (!validator.ValidateReview(review))
        {
            return -1;
        }

        return _reviewRepository.AddReview(review);
    }
}