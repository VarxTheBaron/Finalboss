using Core.Enums;

namespace Core.Models;

public class Suite : Entity
{
    public SuiteType SuiteType { get; set; }

    public PriceCategory PriceCategory { get; set; }

    public decimal Price { get => PriceCategory.Price; }

    public int SuiteNumber
    {
        get;
        set
        {
            if (value > 0)
            {
                field = value;
            }
        }
    }

    public int SuiteCapacity
    {
        get;
        set
        {
            if (value > 0)
            {
                field = value;
            }
        }
    }

    [Obsolete("For Dapper only")]
    public Suite()
    {
    }

    public Suite(SuiteType suiteType, PriceCategory priceCategory, int suiteNumber, int suiteCapacity)
    {
        SuiteType = suiteType;
        PriceCategory = priceCategory;
        SuiteNumber = suiteNumber;
        SuiteCapacity = suiteCapacity;
    }
}