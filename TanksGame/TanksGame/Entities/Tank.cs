using TanksGame.Enums;
using TanksGame.World;

namespace TanksGame.Entities;

public abstract class Tank : Entity
{
    private DateTime _nextMoveAt = DateTime.MinValue;
    private DateTime _nextShotAt = DateTime.MinValue;

    protected virtual int MoveCooldownMs => 180;
    protected virtual int ShotCooldownMs => 350;

    public Direction Direction { get; protected set; }
    public int CurrentHealth { get; private set; }
    public bool IsAlive => CurrentHealth > 0;

    protected Tank(int x, int y, int health) : base(x, y)
    {
        CurrentHealth = health;
        Direction = Direction.Up;
    }

    public bool CanMoveNow => DateTime.UtcNow >= _nextMoveAt;
    public bool CanShootNow => DateTime.UtcNow >= _nextShotAt;

    public void Turn(Direction direction)
    {
        Direction = direction;
    }

    public void TakeDamage(int damage)
    {
        if (!IsAlive)
            return;

        CurrentHealth -= damage;

        if (CurrentHealth < 0)
            CurrentHealth = 0;
    }

    public bool TryMove(Direction direction, Map map, IEnumerable<Tank> tanks)
    {
        Direction = direction;

        if (!CanMoveNow)
            return false;

        (int dx, int dy) = GetOffset(direction);

        int newX = X + dx;
        int newY = Y + dy;

        if (!map.IsWalkable(newX, newY))
            return false;

        bool occupied = tanks.Any(t => t != this && t.IsAlive && t.X == newX && t.Y == newY);
        if (occupied)
            return false;

        X = newX;
        Y = newY;
        _nextMoveAt = DateTime.UtcNow.AddMilliseconds(MoveCooldownMs);

        return true;
    }

    public Projectile? TryShoot()
    {
        if (!CanShootNow)
            return null;

        _nextShotAt = DateTime.UtcNow.AddMilliseconds(ShotCooldownMs);
        return new Projectile(X, Y, Direction, this);
    }

    public static (int dx, int dy) GetOffset(Direction direction)
    {
        return direction switch
        {
            Direction.Up => (0, -1),
            Direction.Down => (0, 1),
            Direction.Left => (-1, 0),
            Direction.Right => (1, 0),
            _ => (0, 0)
        };
    }
}