namespace BreakOut;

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

    public List<Ball> Balls { get; } = new();
    public Paddle Paddle { get; } = new(GameWidth / 2, GameHeight - 100);

    public List<Brick> Bricks { get; } = new();
    public int Score { get; private set; }

    public GameEngine()
    {
        Balls.Add(new Ball(GameWidth / 2, GameHeight / 2));
        CreateBricks();
        Score = 0;
    }

    public void Update(float dt)
    {
        foreach (var ball in Balls)
        {
            var steps = (int) MathF.Ceiling(Math.Max(1, ball.Speed * dt / MaxStep));
            var stepDt = dt / steps;

            for (int i = 0; i < steps; i++)
            {
                ball.Move(stepDt);
                WallBounce(ball);
                PaddleBounce(ball);
                BrickBounce(ball);
            }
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
        else if (ball.Bottom >= GameHeight)
        {
            ball.VelY = -Math.Abs(ball.VelY);
            ball.PosY = GameHeight - ball.Radius;
        }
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
                Score += PointsPerBrick;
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
        x = Math.Clamp(x, Paddle.Width / 2, GameWidth - Paddle.Width / 2);

        Paddle.PosX = x;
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

                Bricks.Add(new Brick(x, y, brickWidth, BrickHeight));
            }
        }
    }
}