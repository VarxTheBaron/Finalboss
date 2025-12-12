using Core.Interfaces;

namespace Core.Services;

public class ReviewServices
{
    IReviewRepository _reviewRepository;

    public ReviewServices(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }
}