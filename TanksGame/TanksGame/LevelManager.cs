using TanksGame.Entities;
using TanksGame.Enums;
using TanksGame.World;

namespace TanksGame;

public class LevelManager
{
    private readonly List<string> _levelPaths;
    private readonly Random _random = new();

    public int TotalLevels => _levelPaths.Count;

    public LevelManager()
    {
        string levelsDirectory = Path.Combine(AppContext.BaseDirectory, "Levels");

        if (!Directory.Exists(levelsDirectory))
            throw new DirectoryNotFoundException($"Папка Levels не найдена: {levelsDirectory}");

        _levelPaths = Directory
            .GetFiles(levelsDirectory, "*.txt")
            .OrderBy(path => path)
            .ToList();

        if (_levelPaths.Count == 0)
            throw new InvalidOperationException("В папке Levels нет файлов уровней.");
    }

    public LevelData LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= _levelPaths.Count)
            throw new ArgumentOutOfRangeException(nameof(levelIndex));

        string[] rawLines = File.ReadAllLines(_levelPaths[levelIndex]);
        string[] lines = rawLines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

        if (lines.Length == 0)
            throw new InvalidOperationException("Файл уровня пустой.");

        int height = lines.Length;
        int width = lines.Max(line => line.Length);

        Tile[,] tiles = new Tile[height, width];
        PlayerTank? player = null;
        List<EnemyTank> enemies = new();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char symbol = x < lines[y].Length ? lines[y][x] : '.';

                switch (symbol)
                {
                    case '#':
                        tiles[y, x] = new Tile(TileType.BrickWall);
                        break;

                    case '~':
                        tiles[y, x] = new Tile(TileType.Water);
                        break;

                    case 'P':
                        player = new PlayerTank(x, y);
                        tiles[y, x] = new Tile(TileType.Empty);
                        break;

                    case 'E':
                        enemies.Add(new EnemyTank(x, y));
                        tiles[y, x] = new Tile(TileType.Empty);
                        break;

                    default:
                        tiles[y, x] = new Tile(TileType.Empty);
                        break;
                }
            }
        }

        player ??= CreateFallbackPlayer(tiles);

        Map map = new(tiles);

        // Увеличиваем число врагов на следующих уровнях
        AddExtraEnemies(map, enemies, player, levelIndex);

        return new LevelData(map, player, enemies);
    }

    private PlayerTank CreateFallbackPlayer(Tile[,] tiles)
    {
        for (int y = 0; y < tiles.GetLength(0); y++)
        {
            for (int x = 0; x < tiles.GetLength(1); x++)
            {
                if (tiles[y, x].Type == TileType.Empty)
                    return new PlayerTank(x, y);
            }
        }

        return new PlayerTank(0, 0);
    }

    private void AddExtraEnemies(Map map, List<EnemyTank> enemies, PlayerTank player, int extraCount)
    {
        if (extraCount <= 0)
            return;

        List<(int x, int y)> freeCells = new();

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                bool isPlayerCell = player.X == x && player.Y == y;
                bool hasEnemy = enemies.Any(e => e.X == x && e.Y == y);

                if (map.IsWalkable(x, y) && !isPlayerCell && !hasEnemy)
                    freeCells.Add((x, y));
            }
        }

        for (int i = 0; i < extraCount && freeCells.Count > 0; i++)
        {
            int index = _random.Next(freeCells.Count);
            (int x, int y) = freeCells[index];

            enemies.Add(new EnemyTank(x, y));
            freeCells.RemoveAt(index);
        }
    }
}