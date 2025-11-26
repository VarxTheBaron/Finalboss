
namespace ui;

public static class UserInput
{
    public static ConsoleColor PromptColor { get; set; } = ConsoleColor.Red;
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

    private static void DisplayPrompt(string prompt)
    {
        Console.ForegroundColor = PromptColor;
        Console.Write(prompt);
        Console.ResetColor();
    }
}