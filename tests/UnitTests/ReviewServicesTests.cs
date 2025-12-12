using Core.Models;
using Core.Services;
using UnitTests.Fakes;

namespace UnitTests;

public class ReviewServicesTests
{
    [Theory]
    [InlineData(1, 1, "blabla", true)]
    [InlineData(1, 1, null, true)]
    [InlineData(1, 6, "blabla", false)]
    [InlineData(int.MaxValue, 1, "blabla", false)]
    public void ReviewServices_Validates_Reviews(int bookingID, decimal score, string? reviewText, bool expected)
    {
        // Arrange
        FakeReviewRepository fakeReviewRepository = new();
        FakeBookingRepository fakeBookingRepository = new();
        ReviewServices services = new ReviewServices(fakeReviewRepository, fakeBookingRepository);

        Review review;

        if (reviewText == null)
        {
            review = new Review(bookingID, score);
        }
        else
        {
            review = new Review(bookingID, score, reviewText);
        }

        // Act
        int reviewID = services.AddReview(review);
        bool actual = reviewID > 0;

        // Assert
        Assert.Equal(expected, actual);
    }
}