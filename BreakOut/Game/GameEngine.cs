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

    public const int Rows = 5;
    public const int Columns = 10;
    public const float BrickHeight = 20;
    public const float BrickGap = 0;
    public const float SideMargin = 0;
    public const float TopOffset = 10;
    public const float MaxStep = 5;
    public const int PointsPerBrick = 100;

    public const int StartingLives = 3;

    public List<Ball> Balls { get; } = new();
    public Paddle Paddle { get; } = new(GameWidth / 2, GameHeight - 100);
    private bool _tapArmed;

    private GameState _prevState;

    public List<Brick> Bricks { get; } = new();
    public int Lives { get; private set; }
    public int Score { get; private set; }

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

    public GameEngine()
    {
        NewGame();
    }

    public void Update(float dt)
    {
        switch (State)
        {
            case GameState.Serving:
                Balls[0].PosX = Paddle.PosX;
                Balls[0].PosY = Paddle.Bounds.Top - Balls[0].Radius;
                break;
            case GameState.Playing:
                foreach (var ball in Balls)
                {
                    var steps = (int)MathF.Ceiling(Math.Max(1, ball.Speed * dt / MaxStep));
                    var stepDt = dt / steps;

                    for (int i = 0; i < steps; i++)
                    {
                        ball.Move(stepDt);
                        WallBounce(ball);
                        PaddleBounce(ball);
                        BrickBounce(ball);
                    }
                }

                for (int i = Balls.Count - 1; i >= 0; i--)
                    if (Balls[i].Top > GameHeight)
                        Balls.RemoveAt(i);

                int brokenBrickCount = 0;
                foreach (var brick in Bricks)
                    if (brick.IsBroken)
                        brokenBrickCount++;

                if (brokenBrickCount == Bricks.Count)
                {
                    State = GameState.Win;
                    break;
                }

                if (Balls.Count == 0)
                {
                    Lives--;
                    if (Lives != 0)
                    {
                        State = GameState.Serving;
                        Balls.Add(new Ball(Paddle.PosX, Paddle.Bounds.Top - Ball.DefaultRadius));
                    }
                    else
                    {
                        State = GameState.GameOver;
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

    private void BrickBounce(Ball ball)
    {
        foreach (var brick in Bricks)
        {
            if (!brick.IsBroken &&
                CollisionHelper.CircleIntersectsRect(ball, brick.Bounds))
            {
                CollisionHelper.BounceOffRect(ball, brick.Bounds);

                brick.HitsRemaining--;
                if (brick.HitsRemaining == 0)
                {
                    Score += PointsPerBrick * brick.InitialHits;
                }

                break;
            }
        }
    }

    public void SpawnBalls(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Ball ball = new(
                Random.Shared.NextSingle() * GameWidth,
                Random.Shared.NextSingle() * GameHeight
            );

            float dirX = Random.Shared.Next(-5, 5) >= 0 ? 1 : -1;
            float dirY = Random.Shared.Next(-5, 5) >= 0 ? 1 : -1;

            ball.VelX = (Random.Shared.NextSingle() + 1) * 100 * dirX;
            ball.VelY = (Random.Shared.NextSingle() + 1) * 100 * dirY;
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

    public void CreateBricks()
    {
        var brickWidth = (GameWidth - 2 * SideMargin - (Columns - 1) * BrickGap) / Columns;

        for (int i = 0; i < Rows; i++)
        {
            var y = TopOffset + i * (BrickHeight + BrickGap);

            for (int j = 0; j < Columns; j++)
            {
                var x = SideMargin + j * (brickWidth + BrickGap);

                Bricks.Add(new Brick(x, y, brickWidth, BrickHeight, 1));
            }
        }
    }

    public void NewGame()
    {
        Balls.Clear();
        Balls.Add(new Ball(Paddle.PosX, Paddle.Bounds.Top - Ball.DefaultRadius));

        Bricks.Clear();
        CreateBricks();

        Paddle.PosX = GameWidth / 2;

        Score = 0;
        Lives = StartingLives;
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
                Balls[0].VelX = Ball.DefaultXVel * dirX;
                Balls[0].VelY = Ball.DefaultYVel;
                State = GameState.Playing;
                break;

            case GameState.GameOver:
            case GameState.Win:
                NewGame();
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
}