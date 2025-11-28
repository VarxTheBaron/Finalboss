using UI;

internal class Program
{
    private static void Main(string[] args)
    {
        IMenu mainMenu = new ConsoleMenu([new CheckInMenu("Check in")], "Hotel Management Program");

        mainMenu.Run();
    }
}