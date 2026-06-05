using TanksGame.Enums;
using TanksGame.World;

namespace TanksGame.Entities;

public class Projectile : Entity
{
    public Direction Direction { get; }
    public Tank Owner { get; }
    public bool IsActive { get; private set; } = true;

    public Projectile(int x, int y, Direction direction, Tank owner) : base(x, y)
    {
        Direction = direction;
        Owner = owner;
    }

    public void Update(Map map, List<Tank> tanks)
    {
        if (!IsActive)
            return;

        (int dx, int dy) = Tank.GetOffset(Direction);

        int newX = X + dx;
        int newY = Y + dy;

        if (!map.IsInside(newX, newY))
        {
            IsActive = false;
            return;
        }

        Tank? hitTank = tanks.FirstOrDefault(t =>
            t != Owner &&
            t.IsAlive &&
            t.X == newX &&
            t.Y == newY);

        if (hitTank is not null)
        {
            hitTank.TakeDamage(1);
            IsActive = false;
            return;
        }

        if (map.StopsBullet(newX, newY))
        {
            map.DamageTile(newX, newY, 1);
            IsActive = false;
            return;
        }

        X = newX;
        Y = newY;
    }
}