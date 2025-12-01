using Core.Enums;

namespace Core.Models;

public class Suite : Entity
{
    public SuiteType SuiteType { get; set; }

    public decimal Price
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

    public Suite(SuiteType suiteType, decimal price, int suiteNumber, int suiteCapacity)
    {
        SuiteType = suiteType;
        Price = price;
        SuiteNumber = suiteNumber;
        SuiteCapacity = suiteCapacity;
    }
}