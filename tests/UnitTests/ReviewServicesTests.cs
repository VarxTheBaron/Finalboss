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
    [InlineData(1, 1,
    @"very long test string, over 500 characters, to see if the reviewText limit is set to 500 or not
    123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 100
    123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 200
    123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 300
    123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 400
    123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 123456789 500",
    false)]
    public void ReviewServices_Validates_Reviews(int bookingID, double score, string? reviewText, bool expected)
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