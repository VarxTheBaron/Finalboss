namespace Core.Models;

public class PriceCategory : Entity
{
    public decimal Price { get; }

    [Obsolete("For Dapper only")]
    public PriceCategory()
    {
    }

    public PriceCategory(decimal price)
    {
        if (price >= 0)
            Price = price;
    }
}