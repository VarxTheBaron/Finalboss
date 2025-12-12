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
        return 1;
    }
}