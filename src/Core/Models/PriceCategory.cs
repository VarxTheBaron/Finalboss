namespace Core.Models;

public class PriceCategory : Entity
{
    public decimal Price
    {
        get;
        set
        {
            if (value >= 0)
                field = value;
            else
                field = 0;
        }
    }

    [Obsolete("For Dapper only")]
    public PriceCategory()
    {
    }

    public PriceCategory(decimal price)
    {
        Price = price;
    }
}