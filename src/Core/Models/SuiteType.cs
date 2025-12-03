namespace Core.Models;

public class SuiteType : Entity
{
    public string Name { get; set; }

    [Obsolete("For Dapper only")]
    public SuiteType()
    {
    }

    public SuiteType(string name)
    {
        Name = name;
    }
}