using TanksGame.Enums;

namespace TanksGame.World;

public class Map
{
    private readonly Tile[,] _tiles;

    public int Width => _tiles.GetLength(1);
    public int Height => _tiles.GetLength(0);

    public Map(Tile[,] tiles)
    {
        _tiles = tiles;
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Width && y < Height;
    }

    public bool IsWalkable(int x, int y)
    {
        return IsInside(x, y) && _tiles[y, x].IsWalkable;
    }

    public bool StopsBullet(int x, int y)
    {
        return IsInside(x, y) && _tiles[y, x].StopsBullet;
    }

    public void DamageTile(int x, int y, int damage)
    {
        if (!IsInside(x, y))
            return;

        _tiles[y, x].TakeDamage(damage);
    }

    public Tile GetTile(int x, int y)
    {
        return _tiles[y, x];
    }
}