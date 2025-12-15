namespace Core.Models;

public class Guest : Entity
{
    public string Name
    {
        get;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                field = value;
            }
        }
    }

    public string SocialSecurityNumber
    {
        get;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                field = value;
            }
        }
    }

    public string? Phone
    {
        get;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                field = value;
            }
        }
    }

    public string? Email
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            if (value.Contains('@'))
            {
                field = value;
            }
        }
    }

    [Obsolete("For Dapper only")]
    public Guest()
    {
    }

    public Guest(string name, string socialSecurityNumber, string phone, string email) : this(name, socialSecurityNumber)
    {
        Phone = phone;
        Email = email;
    }

    public Guest(string name, string socialSecurityNumber)
    {
        Name = name;
        SocialSecurityNumber = socialSecurityNumber;
    }
}