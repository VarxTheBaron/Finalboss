
namespace UI;

public static class UserInput
{
    public static ConsoleColor PromptColor { get; set; } = ConsoleColor.Yellow;
    public static ConsoleColor ErrorTextColor { get; set; } = ConsoleColor.White;
    public static ConsoleColor ErrorBackground { get; set; } = ConsoleColor.Red;

    public static string DateFormat { get; } = "yyyyMMdd";

    public static string GetString(string prompt)
    {
        DisplayPrompt(prompt);
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            return "";
        }

        return input;
    }

    public static string GetStringKey(string prompt)
    {
        DisplayPrompt(prompt);
        char input = Console.ReadKey().KeyChar;
        Console.WriteLine();

        return input.ToString();
    }

    public static int GetInt(string prompt)
    {
        while (true)
        {
            int input;
            if (int.TryParse(GetString(prompt), out input))
            {
                return input;
            }
            else
            {
                DisplayWarning("Type only numbers");
            }
        }
    }

    public static int GetIntKey(string prompt)
    {
        while (true)
        {
            int input;
            if (int.TryParse(GetStringKey(prompt), out input))
            {
                return input;
            }
            else
            {
                Console.WriteLine();
                DisplayWarning("Type only numbers");
            }
        }
    }

    public static bool GetConfirmation(string prompt)
    {
        while (true)
        {
            string input = GetStringKey(prompt + " (y/n)").ToLower();

            if (input == "y") return true;
            else if (input == "n") return false;

            DisplayWarning("Press only 'y' or 'n' to continue.");
        }
    }

    public static void WaitUntilKeyPress()
    {
        GetStringKey("Press any button to continue...");
    }

    public static DateTime GetDateTime(string prompt)
    {
        while (true)
        {
            string input = GetString(prompt);
            DateTime dateTime;

            if (DateTime.TryParseExact(input, DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dateTime))
                return dateTime;
            else
                DisplayWarning("Could not convert your input to a valid date, try again.");
        }
    }

    private static void DisplayPrompt(string prompt)
    {
        Console.ForegroundColor = PromptColor;
        Console.Write(prompt);
        Console.ResetColor();
    }

    private static void DisplayWarning(string prompt)
    {
        Console.ForegroundColor = ErrorTextColor;
        Console.BackgroundColor = ErrorBackground;
        Console.Write(prompt);
        Console.ResetColor();
        Console.WriteLine();
    }
}