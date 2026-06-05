using System.Text;

namespace TanksGame;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;
        Console.Title = "Tanks";

        Game game = new();
        game.Run();
    }
}