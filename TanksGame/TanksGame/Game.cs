using TanksGame.Entities;
using TanksGame.Enums;
using TanksGame.World;

namespace TanksGame;

public class Game
{
    private readonly LevelManager _levelManager;
    private readonly Renderer _renderer;
    private readonly InputHandler _inputHandler;

    private readonly List<Projectile> _projectiles = new();

    private LevelData? _currentLevel;
    private int _currentLevelIndex;
    private GameState _state;

    public Game()
    {
        _levelManager = new LevelManager();
        _renderer = new Renderer();
        _inputHandler = new InputHandler();
        _state = GameState.Playing;
        _currentLevelIndex = 0;
    }

    public void Run()
    {
        while (true)
        {
            LoadLevel(_currentLevelIndex);
            RunLevelLoop();

            switch (_state)
            {
                case GameState.LevelCompleted:
                    ShowMessage($"Уровень {_currentLevelIndex + 1} пройден!");
                    Console.ReadKey(true);
                    _currentLevelIndex++;
                    break;

                case GameState.Victory:
                    ShowMessage("Поздравляю! Ты прошёл все уровни!");
                    Console.ReadKey(true);
                    return;

                case GameState.Defeat:
                    ShowMessage("Твой танк уничтожен. Поражение.");
                    Console.ReadKey(true);
                    return;

                case GameState.Exiting:
                    return;
            }
        }
    }

    private void LoadLevel(int levelIndex)
    {
        _currentLevel = _levelManager.LoadLevel(levelIndex);
        _projectiles.Clear();
        _state = GameState.Playing;

        Console.Clear();
        Render();
    }

    private void RunLevelLoop()
    {
        while (_state == GameState.Playing)
        {
            HandleInput();

            if (_state != GameState.Playing)
                break;

            UpdateEnemies();
            UpdateProjectiles();
            CleanupDestroyedEntities();
            CheckLevelState();
            Render();

            Thread.Sleep(80);
        }
    }

    private void HandleInput()
    {
        if (_currentLevel is null)
            return;

        PlayerActionType action = _inputHandler.ReadAction();
        List<Tank> tanks = GetAllTanks();

        switch (action)
        {
            case PlayerActionType.MoveUp:
                _currentLevel.Player.TryMove(Direction.Up, _currentLevel.Map, tanks);
                break;

            case PlayerActionType.MoveDown:
                _currentLevel.Player.TryMove(Direction.Down, _currentLevel.Map, tanks);
                break;

            case PlayerActionType.MoveLeft:
                _currentLevel.Player.TryMove(Direction.Left, _currentLevel.Map, tanks);
                break;

            case PlayerActionType.MoveRight:
                _currentLevel.Player.TryMove(Direction.Right, _currentLevel.Map, tanks);
                break;

            case PlayerActionType.Shoot:
                Projectile? projectile = _currentLevel.Player.TryShoot();
                if (projectile is not null)
                    _projectiles.Add(projectile);
                break;

            case PlayerActionType.Exit:
                _state = GameState.Exiting;
                break;
        }
    }

    private void UpdateEnemies()
    {
        if (_currentLevel is null)
            return;

        List<Tank> tanks = GetAllTanks();

        foreach (EnemyTank enemy in _currentLevel.Enemies.Where(e => e.IsAlive))
        {
            Projectile? projectile = enemy.UpdateAI(_currentLevel.Map, _currentLevel.Player, tanks);

            if (projectile is not null)
                _projectiles.Add(projectile);
        }
    }

    private void UpdateProjectiles()
    {
        if (_currentLevel is null)
            return;

        List<Tank> tanks = GetAllTanks();

        foreach (Projectile projectile in _projectiles.Where(p => p.IsActive).ToList())
        {
            projectile.Update(_currentLevel.Map, tanks);
        }
    }

    private void CleanupDestroyedEntities()
    {
        if (_currentLevel is null)
            return;

        _currentLevel.Enemies.RemoveAll(enemy => !enemy.IsAlive);
        _projectiles.RemoveAll(projectile => !projectile.IsActive);
    }

    private void CheckLevelState()
    {
        if (_currentLevel is null)
            return;

        if (!_currentLevel.Player.IsAlive)
        {
            _state = GameState.Defeat;
            return;
        }

        if (_currentLevel.Enemies.Count == 0)
        {
            _state = _currentLevelIndex == _levelManager.TotalLevels - 1
                ? GameState.Victory
                : GameState.LevelCompleted;
        }
    }

    private void Render()
    {
        if (_currentLevel is null)
            return;

        _renderer.Draw(
            _currentLevelIndex + 1,
            _levelManager.TotalLevels,
            _currentLevel.Map,
            _currentLevel.Player,
            _currentLevel.Enemies,
            _projectiles);
    }

    private List<Tank> GetAllTanks()
    {
        if (_currentLevel is null)
            return new List<Tank>();

        List<Tank> tanks = new() { _currentLevel.Player };
        tanks.AddRange(_currentLevel.Enemies);

        return tanks;
    }

    private static void ShowMessage(string text)
    {
        Console.Clear();
        Console.WriteLine(text);
        Console.WriteLine();
        Console.WriteLine("Нажми любую клавишу...");
    }
}