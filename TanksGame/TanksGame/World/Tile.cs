using TanksGame.Enums;

namespace TanksGame.World;

public class Tile
{
    public TileType Type { get; private set; }
    public int Health { get; private set; }

    public Tile(TileType type)
    {
        Type = type;
        Health = type == TileType.BrickWall ? 2 : 0;
    }

    public bool IsWalkable => Type == TileType.Empty;
    public bool StopsBullet => Type == TileType.BrickWall;
    public bool CanBeDestroyed => Type == TileType.BrickWall;

    public void TakeDamage(int damage)
    {
        if (!CanBeDestroyed)
            return;

        Health -= damage;

        if (Health <= 0)
        {
            Health = 0;
            Type = TileType.Empty;
        }
    }
}