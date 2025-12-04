namespace Core.Models;

public class PriceCategory : Entity
{
    public decimal Price { get; set; }

    [Obsolete("For Dapper only")]
    public PriceCategory()
    {
    }

    public PriceCategory(decimal price)
    {
        Price = price;
    }
}