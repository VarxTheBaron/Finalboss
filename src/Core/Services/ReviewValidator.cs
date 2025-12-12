using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class ReviewValidator
{
    IReviewRepository _reviewRepository;

    public ReviewValidator(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public bool ValidateReview(Review review)
    {
        return true;
    }
}