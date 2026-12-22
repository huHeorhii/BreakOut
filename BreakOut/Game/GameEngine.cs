namespace BreakOut.Game;

using BreakOut.Models;

public class GameEngine
{
    public const float GameWidth = 450;
    public const float GameHeight = 800;

    // Paddle bounce ratios
    // MaxBounceRatio  = limits the bounce ratio, so that the ball does not bounce off
    //                   horizontally fully if coming in at an angle
    // PaddleInfluence = limits how much the paddle itself influences the x velocity of the
    //                   ball on bounce
    public const float MaxBounceRatio = 0.6f;
    public const float PaddleInfluence = 0.5f;

    public const int MaxRows = 10;
    public const int Columns = 10;
    public const float BrickHeight = 20;
    public const float BrickGap = 0;
    public const float SideMargin = 0;
    public const float TopOffset = 10;
    public const float MaxStep = 5;
    public int PointsPerBrick { get; private set; } = 100;

    private int StartingLives { get; set; } = 3;

    public List<Ball> Balls { get; } = new();
    public Paddle Paddle { get; } = new(GameWidth / 2, GameHeight - 100);
    private bool _tapArmed;

    private GameState _prevState;

    public List<Brick> Bricks { get; } = new();
    public int Lives { get; private set; }
    public int Score { get; private set; }
    private int _initialScore;
    public int LevelScore => Score - _initialScore;

    public int CurrentLevel { get; private set; }
    public string CurrentLevelName => LevelFactory.GetLevel(CurrentLevel).Name;
    public string NextLevelName => LevelFactory.GetLevel(CurrentLevel + 1).Name;
    public float SpeedMultiplier { get; private set; }
    private float StartingSpeedMultiplier { get; set; }

    public bool IsCampaign { get; private set; }

    public Difficulty GameDifficulty { get; }
    public RegisteredColors PaddleColour { get; }

    public bool LifeLost { get; private set; }
    private const int FlawlessBonus = 10000;

    private const float PowerUpChance = 0.7f;
    private const float PowerUpDuration = 8f;
    private const float PowerUpCooldown = 15f;

    public float PowerUpTimeLeft { get; private set; }
    public float PowerUpCooldownLeft { get; private set; }

    private float _paddleBaseWidth;
    private float _slowFactor = 1f;
    private bool _triggerSpawn = false;
    
    public PowerUpType CurrentPowerUp { get; private set; }

    public GameState State
    {
        get;
        private set
        {
            if (field != value)
            {
                _prevState = field;
            }

            field = value;
            _tapArmed = false;
        }
    }

    public GameEngine(GameSettings settings)
    {
        GameDifficulty = settings.Difficulty;
        PaddleColour = settings.PaddleColour;

        SetDifficultyConditions();

        NewGame();
    }

    private void SetDifficultyConditions()
    {
        switch (GameDifficulty)
        {
            case Difficulty.Easy:
                StartingLives = 5;
                PointsPerBrick = 50;
                StartingSpeedMultiplier = 0.7f;
                Paddle.Width = 200;
                break;

            case Difficulty.Hard:
                StartingLives = 1;
                PointsPerBrick = 200;
                StartingSpeedMultiplier = 1.7f;
                Paddle.Width = 100;
                break;

            default:
                StartingLives = 3;
                PointsPerBrick = 100;
                StartingSpeedMultiplier = 1f;
                Paddle.Width = Paddle.DefaultWidth;
                break;
        }

        _paddleBaseWidth = Paddle.Width;
    }

    public event EventHandler? LevelCompleted;
    public event EventHandler? GameEnded;
    public event EventHandler? BrickBreak;

    public void Update(float dt)
    {
        switch (State)
        {
            case GameState.Serving:
                Balls[0].PosX = Paddle.PosX;
                Balls[0].PosY = Paddle.Bounds.Top - Balls[0].Radius;
                break;
            case GameState.Playing:
                PowerUpCooldownLeft -= dt;
                PowerUpTimeLeft -= dt;
                if (PowerUpTimeLeft <= 0 &&
                    CurrentPowerUp != PowerUpType.None)
                    RevertPowerup();
                foreach (var ball in Balls)
                {
                    var steps = (int)MathF.Ceiling(Math.Max(1, ball.Speed * dt / MaxStep));
                    var stepDt = dt / steps;


                    for (int i = 0; i < steps; i++)
                    {
                        ball.Move(stepDt * _slowFactor);
                        WallBounce(ball);
                        PaddleBounce(ball);
                        BrickBounce(ball);
                    }
                }

                if (_triggerSpawn)
                {
                    SpawnBalls(3);
                    _triggerSpawn = false;
                }

                for (int i = Balls.Count - 1; i >= 0; i--)
                    if (Balls[i].Top > GameHeight)
                        Balls.RemoveAt(i);

                int brokenBrickCount = 0;
                foreach (var brick in Bricks)
                    if (brick.IsBroken || brick.IsUnbreakable)
                        brokenBrickCount++;

                if (brokenBrickCount == Bricks.Count)
                {
                    if (CurrentLevel < LevelFactory.LevelCount - 1 ||
                        !IsCampaign)
                    {
                        State = GameState.LevelComplete;
                        Score = LifeLost ? Score : Score + FlawlessBonus;
                        LevelCompleted?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        State = GameState.Win;
                        Score = LifeLost ? Score : Score + FlawlessBonus;
                        LevelCompleted?.Invoke(this, EventArgs.Empty);
                        GameEnded?.Invoke(this, EventArgs.Empty);
                    }

                    break;
                }

                if (Balls.Count == 0)
                {
                    Lives--;
                    LifeLost = true;
                    if (Lives != 0)
                    {
                        State = GameState.Serving;
                        Balls.Add(new Ball(Paddle.PosX, Paddle.Bounds.Top - Ball.DefaultRadius));
                    }
                    else
                    {
                        State = GameState.GameOver;
                        if (IsCampaign)
                            GameEnded?.Invoke(this, EventArgs.Empty);
                    }
                }

                break;
        }
    }

    private void WallBounce(Ball ball)
    {
        // Left wall collision
        if (ball.Left <= 0)
        {
            ball.VelX = Math.Abs(ball.VelX);
            ball.PosX = ball.Radius;
        }
        // Right wall collision
        else if (ball.Right >= GameWidth)
        {
            ball.VelX = -Math.Abs(ball.VelX);
            ball.PosX = GameWidth - ball.Radius;
        }

        // Ceiling collision
        if (ball.Top <= 0)
        {
            ball.VelY = Math.Abs(ball.VelY);
            ball.PosY = ball.Radius;
        }
        // Floor collision
        // Is not checked, as the ball should be lost beneath the floor
    }

    private void PaddleBounce(Ball ball)
    {
        if (ball.VelY > 0 &&
            CollisionHelper.CircleIntersectsRect(ball, Paddle.Bounds) &&
            ball.PosY < Paddle.PosY)
        {
            var currentSpeed = ball.Speed;
            var offset = Math.Clamp((ball.PosX - Paddle.PosX) / (Paddle.Width / 2), -1, 1);

            var targetVX = offset * MaxBounceRatio * currentSpeed;
            ball.VelX = Math.Clamp(
                ball.VelX * (1 - PaddleInfluence) + targetVX * PaddleInfluence,
                -MaxBounceRatio * currentSpeed,
                MaxBounceRatio * currentSpeed
            );

            ball.VelY = -MathF.Sqrt(currentSpeed * currentSpeed - ball.VelX * ball.VelX);
            ball.PosY = Paddle.Bounds.Top - ball.Radius;
        }
    }

    // Lives affect the score by being an extra multiplier on top of the existing scoring system
    // e.g. by having 3 lives, the player gets x3 score for each broken brick.
    // Having less lives gives less bonus
    // This may be changed in the future
    private void BrickBounce(Ball ball)
    {
        foreach (var brick in Bricks)
        {
            if (!brick.IsBroken &&
                CollisionHelper.CircleIntersectsRect(ball, brick.Bounds))
            {
                CollisionHelper.BounceOffRect(ball, brick.Bounds);

                if (!brick.IsUnbreakable) brick.HitsRemaining--;

                if (brick.HitsRemaining == 0)
                {
                    Score += CalculateScore(brick.InitialHits);
                    Trigger();
                    BrickBreak?.Invoke(this, EventArgs.Empty);
                }

                break;
            }
        }
    }

    private int CalculateScore(int initialHits)
    {
        var consideredLives = GameDifficulty == Difficulty.Hard
            ? 3
            : Math.Clamp(Lives, 1, 3);

        int endScore = PointsPerBrick * initialHits * consideredLives;
        return endScore;
    }

    public void SpawnBalls(int n)
    {
        for (int i = 0; i < n; i++)
        {
            var ball = new Ball(Paddle.PosX, Paddle.Bounds.Top - Ball.DefaultRadius);

            float dirX = Random.Shared.Next(2) == 0 ? 1 : -1;
            ball.VelX = Ball.DefaultXVel * dirX * SpeedMultiplier;
            ball.VelY = Ball.DefaultYVel * SpeedMultiplier;

            Balls.Add(ball);
        }
    }

    public void MovePaddleTo(float x)
    {
        switch (State)
        {
            case GameState.Playing:
            case GameState.Serving:
                x = Math.Clamp(x, Paddle.Width / 2, GameWidth - Paddle.Width / 2);

                Paddle.PosX = x;
                break;
        }
    }

    public void CreateBricks(LevelDefinition level)
    {
        var brickWidth = (GameWidth - 2 * SideMargin - (Columns - 1) * BrickGap) / Columns;

        for (int i = 0; i < MaxRows; i++)
        {
            if (level.Layout.Length <= i) break;

            var y = TopOffset + i * (BrickHeight + BrickGap);

            for (int j = 0; j < Columns; j++)
            {
                if (level.Layout[i].Length <= j) continue;

                var x = SideMargin + j * (brickWidth + BrickGap);

                switch (level.Layout[i][j])
                {
                    case '1':
                    case '2':
                    case '3':
                    case '4':
                    case '5':
                        Bricks.Add(new Brick(x, y, brickWidth, BrickHeight, level.Layout[i][j] - '0'));
                        break;

                    case '-':
                        Bricks.Add(new Brick(x, y, brickWidth, BrickHeight, '-'));
                        break;

                    default:
                        break;
                }
            }
        }
    }

    public void NewGame(int chosenLevel = 0, bool campaignMode = true)
    {
        CurrentLevel = Math.Clamp(chosenLevel, 0, LevelFactory.LevelCount - 1);
        IsCampaign = campaignMode;
        Score = 0;
        Lives = StartingLives;

        StartLevel();
    }

    public void StartLevel()
    {
        var level = LevelFactory.GetLevel(CurrentLevel);
        _initialScore = Score;

        RevertPowerup();
        PowerUpCooldownLeft = 0;
        PowerUpTimeLeft = 0;

        LifeLost = false;

        Balls.Clear();
        Balls.Add(new Ball(Paddle.PosX, Paddle.Bounds.Top - Ball.DefaultRadius));

        Bricks.Clear();
        CreateBricks(level);

        SpeedMultiplier = StartingSpeedMultiplier * level.SpeedMultiplier;

        Paddle.PosX = GameWidth / 2;

        State = GameState.Serving;
    }

    public void Tap()
    {
        if (!_tapArmed) return;
        _tapArmed = false;
        switch (State)
        {
            case GameState.Serving:
                float dirX = Random.Shared.Next(2) == 0 ? 1 : -1;
                Balls[0].VelX = Ball.DefaultXVel * dirX * SpeedMultiplier;
                Balls[0].VelY = Ball.DefaultYVel * SpeedMultiplier;
                State = GameState.Playing;
                break;

            case GameState.GameOver:
            case GameState.Win:
                if (!IsCampaign)
                {
                    NewGame(CurrentLevel, campaignMode: false);
                    break;
                }

                NewGame();
                break;
            case GameState.LevelComplete:
                if (IsCampaign)
                {
                    CurrentLevel++;
                    StartLevel();
                }
                else
                {
                    NewGame(CurrentLevel, campaignMode: false);
                }

                break;
        }
    }

    public void PressStarted()
    {
        _tapArmed = true;
    }

    public void TogglePause()
    {
        switch (State)
        {
            case GameState.Paused:
                State = _prevState;
                break;

            default:
                ForcePause();
                break;
        }
    }

    public void ForcePause()
    {
        switch (State)
        {
            case GameState.Playing:
            case GameState.Serving:
                State = GameState.Paused;
                break;
        }
    }

    private void Trigger()
    {
        if (
            PowerUpCooldownLeft <= 0 &&
            PowerUpTimeLeft <= 0 &&
            Random.Shared.NextDouble() < PowerUpChance)
        {
            switch (Random.Shared.Next(0, 3))
            {
                case 0:
                    _triggerSpawn = true;
                    PowerUpTimeLeft = PowerUpDuration;
                    PowerUpCooldownLeft = PowerUpCooldown;
                    CurrentPowerUp = PowerUpType.MultiBall;
                    break;

                case 1:
                    Paddle.Width = _paddleBaseWidth * 1.5f;
                    MovePaddleTo(Paddle.PosX);
                    PowerUpTimeLeft = PowerUpDuration;
                    PowerUpCooldownLeft = PowerUpCooldown;
                    CurrentPowerUp = PowerUpType.WidePaddle;
                    break;

                case 2:
                    _slowFactor = 0.7f;
                    PowerUpTimeLeft = PowerUpDuration;
                    PowerUpCooldownLeft = PowerUpCooldown;
                    CurrentPowerUp = PowerUpType.SlowMotion;
                    break;
            }
        }
    }

    private void RevertPowerup()
    {
        Paddle.Width = _paddleBaseWidth;
        MovePaddleTo(Paddle.PosX);
        _slowFactor = 1f;

        CurrentPowerUp = PowerUpType.None;
    }
}