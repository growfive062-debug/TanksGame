using TanksGame.Enums;
using TanksGame.World;

namespace TanksGame.Entities;

public class EnemyTank : Tank
{
    private static readonly Random Random = new();

    protected override int MoveCooldownMs => 280;
    protected override int ShotCooldownMs => 700;

    public EnemyTank(int x, int y) : base(x, y, 1)
    {
    }

    public Projectile? UpdateAI(Map map, PlayerTank player, List<Tank> tanks)
    {
        if (!IsAlive)
            return null;

        if (CanSeePlayer(map, player))
            return TryShoot();

        if (!CanMoveNow)
            return null;

        if (Random.NextDouble() < 0.35)
            Turn((Direction)Random.Next(0, 4));

        bool moved = TryMove(Direction, map, tanks);

        if (!moved)
        {
            Direction randomDirection = (Direction)Random.Next(0, 4);
            TryMove(randomDirection, map, tanks);
        }

        return null;
    }

    private bool CanSeePlayer(Map map, PlayerTank player)
    {
        if (!player.IsAlive)
            return false;

        if (X == player.X)
        {
            int step = player.Y > Y ? 1 : -1;
            Direction neededDirection = step > 0 ? Direction.Down : Direction.Up;

            if (Direction != neededDirection)
                return false;

            for (int y = Y + step; y != player.Y; y += step)
            {
                if (map.StopsBullet(X, y))
                    return false;
            }

            return true;
        }

        if (Y == player.Y)
        {
            int step = player.X > X ? 1 : -1;
            Direction neededDirection = step > 0 ? Direction.Right : Direction.Left;

            if (Direction != neededDirection)
                return false;

            for (int x = X + step; x != player.X; x += step)
            {
                if (map.StopsBullet(x, Y))
                    return false;
            }

            return true;
        }

        return false;
    }
}