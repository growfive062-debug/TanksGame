using System.Text;
using TanksGame.Entities;
using TanksGame.Enums;
using TanksGame.World;

namespace TanksGame;

public class Renderer
{
    private const int CellWidth = 2;
    private const int CellHeight = 2;

    public void Draw(
        int levelNumber,
        int totalLevels,
        Map map,
        PlayerTank player,
        List<EnemyTank> enemies,
        List<Projectile> projectiles)
    {
        Console.SetCursorPosition(0, 0);

        StringBuilder builder = new();

        builder.AppendLine($"Уровень: {levelNumber}/{totalLevels}   HP: {player.CurrentHealth}   Враги: {enemies.Count}");
        builder.AppendLine("Управление: стрелки - движение, Space/Enter - выстрел, Esc - выход");

        for (int y = 0; y < map.Height; y++)
        {
            string row = BuildRow(map, player, enemies, projectiles, y);

            for (int i = 0; i < CellHeight; i++)
                builder.AppendLine(row);
        }

        Console.Write(builder.ToString());
    }

    private string BuildRow(
        Map map,
        PlayerTank player,
        List<EnemyTank> enemies,
        List<Projectile> projectiles,
        int y)
    {
        StringBuilder row = new();

        for (int x = 0; x < map.Width; x++)
        {
            char symbol = GetSymbol(map, player, enemies, projectiles, x, y);
            row.Append(symbol, CellWidth);
        }

        return row.ToString();
    }

    private char GetSymbol(
        Map map,
        PlayerTank player,
        List<EnemyTank> enemies,
        List<Projectile> projectiles,
        int x,
        int y)
    {
        Projectile? projectile = projectiles.FirstOrDefault(p => p.IsActive && p.X == x && p.Y == y);
        if (projectile is not null)
            return '*';

        if (player.IsAlive && player.X == x && player.Y == y)
            return GetPlayerSymbol(player.Direction);

        EnemyTank? enemy = enemies.FirstOrDefault(e => e.IsAlive && e.X == x && e.Y == y);
        if (enemy is not null)
            return 'E';

        Tile tile = map.GetTile(x, y);

        return tile.Type switch
        {
            TileType.BrickWall when tile.Health == 2 => '#',
            TileType.BrickWall when tile.Health == 1 => '+',
            TileType.Water => '~',
            _ => '.'
        };
    }

    private char GetPlayerSymbol(Direction direction)
    {
        return direction switch
        {
            Direction.Up => '^',
            Direction.Down => 'v',
            Direction.Left => '<',
            Direction.Right => '>',
            _ => 'P'
        };
    }
}