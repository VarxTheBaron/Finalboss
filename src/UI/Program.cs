using UI;

internal class Program
{
    private static void Main(string[] args)
    {
        IMenu mainMenu = new ConsoleMenu([new ConsoleMenu([], "")], "Hotel Management Program");

        mainMenu.Run();
    }
}