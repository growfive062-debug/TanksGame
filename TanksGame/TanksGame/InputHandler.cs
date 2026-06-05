namespace TanksGame;

public enum PlayerActionType
{
    None,
    MoveUp,
    MoveDown,
    MoveLeft,
    MoveRight,
    Shoot,
    Exit
}

public class InputHandler
{
    public PlayerActionType ReadAction()
    {
        if (!Console.KeyAvailable)
            return PlayerActionType.None;

        ConsoleKey key = Console.ReadKey(true).Key;

        return key switch
        {
            ConsoleKey.UpArrow => PlayerActionType.MoveUp,
            ConsoleKey.DownArrow => PlayerActionType.MoveDown,
            ConsoleKey.LeftArrow => PlayerActionType.MoveLeft,
            ConsoleKey.RightArrow => PlayerActionType.MoveRight,
            ConsoleKey.Spacebar => PlayerActionType.Shoot,
            ConsoleKey.Enter => PlayerActionType.Shoot,
            ConsoleKey.Escape => PlayerActionType.Exit,
            _ => PlayerActionType.None
        };
    }
}