using TanksGame.Entities;

namespace TanksGame.World;

public class LevelData
{
    public Map Map { get; }
    public PlayerTank Player { get; }
    public List<EnemyTank> Enemies { get; }

    public LevelData(Map map, PlayerTank player, List<EnemyTank> enemies)
    {
        Map = map;
        Player = player;
        Enemies = enemies;
    }
}