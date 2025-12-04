using System.Runtime.Serialization.Formatters.Binary;

namespace Core.Services;

public class GuestValidator
{
    public bool ValidateGuestInformation(string name, string ssn, string phone, string email)
    {
        if (!ValidateName(name)) return false;
        else if (!ValidateSSN(ssn)) return false;
        else if (!ValidatePhone(phone)) return false;
        else if (!ValidateEmail(email)) return false;

        return true;
    }

    private bool ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;

        return true;
    }

    private bool ValidateSSN(string ssn)
    {
        if (string.IsNullOrWhiteSpace(ssn)) return false;

        int zeroCounter = 0;
        foreach (char c in ssn)
        {
            if (c == '0') zeroCounter++;
        }

        if (zeroCounter == ssn.Length) return false;

        return true;
    }

    private bool ValidatePhone(string phone)
    {
        if (string.IsNullOrEmpty(phone)) return true;
        else
        {
            foreach (char c in phone)
            {
                if (!char.IsNumber(c) && c != '-') return false;
            }
        }

        return true;
    }

    private bool ValidateEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return true;
        else if (!email.Contains('@')) return false;

        return true;
    }
}