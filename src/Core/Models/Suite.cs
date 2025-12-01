using Core.Enums;

namespace Core.Models;

public class Suite : Entity
{
    public SuiteType SuiteType { get; set; }

    public decimal Price { get; set; }

    public int SuiteNumber { get; set; }

    public int SuiteCapacity { get; set; }

    [Obsolete("For Dapper only")]
    public Suite()
    {
    }
}