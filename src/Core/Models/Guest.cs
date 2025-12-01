namespace Core.Models;

public class Guest : Entity
{
    public string Name { get; set; }

    public string SocialSecurityNumber { get; set; }

    public string Phone { get; set; }

    public string Email { get; set; }
}