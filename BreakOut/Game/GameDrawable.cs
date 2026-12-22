using System.Diagnostics;
using IImage = Microsoft.Maui.Graphics.IImage;

namespace BreakOut.Game;

using BreakOut.Models;

public class GameDrawable : IDrawable
{
    private readonly GameEngine _engine;
    private float _tX;
    private float _tY;
    private float _scale;
    private IImage? _paddleImage;
    private FpsLogger _logger = new();

    public GameDrawable(GameEngine engine, IImage? paddleImage)
    {
        _engine = engine;
        _paddleImage = paddleImage;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (dirtyRect.Height <= 0 || dirtyRect.Width <= 0) return;

        var balls = _engine.Balls;
        var bricks = _engine.Bricks;
        _scale = Math.Min(dirtyRect.Height / GameEngine.GameHeight, dirtyRect.Width / GameEngine.GameWidth);

        _tX = (dirtyRect.Width - _scale * GameEngine.GameWidth) / 2;
        _tY = (dirtyRect.Height - _scale * GameEngine.GameHeight) / 2;

        canvas.FontColor = Colors.FloralWhite;
        canvas.FontSize = 20;

        canvas.FillColor = Colors.DarkSlateGray;
        canvas.FillRectangle(0, 0, dirtyRect.Width, dirtyRect.Height);

        canvas.SaveState();

        canvas.StrokeSize = 3;
        canvas.StrokeColor = Colors.Black;

        canvas.ClipRectangle(_tX, _tY, GameEngine.GameWidth * _scale, GameEngine.GameHeight * _scale);
        canvas.FillColor = Colors.DeepSkyBlue;
        canvas.FillRectangle(_tX, _tY, GameEngine.GameWidth * _scale, GameEngine.GameHeight * _scale);

        canvas.Translate(_tX, _tY);
        canvas.Scale(_scale, _scale);

        canvas.FillColor = Colors.Red;
        foreach (var ball in balls)
        {
            canvas.FillCircle(ball.PosX, ball.PosY, ball.Radius);
            canvas.DrawCircle(ball.PosX, ball.PosY, ball.Radius);
        }

        if (_paddleImage != null)
        {
            try
            {
                canvas.DrawImage(_paddleImage,
                    _engine.Paddle.Bounds.X,
                    _engine.Paddle.Bounds.Y,
                    _engine.Paddle.Bounds.Width,
                    _engine.Paddle.Bounds.Height);
            }
            catch (Exception e)
            {
                _paddleImage = null;
                Debug.WriteLine($"[{e.GetType().Name.ToUpper()}-EXCEPTION]: Could not draw paddle image! {e.Message}");
            }
        }
        else
        {
            canvas.FillColor = GetPaddleColor();
            canvas.FillRectangle(_engine.Paddle.Bounds);
        }

        canvas.DrawRectangle(_engine.Paddle.Bounds);

        for (var i = 0; i < bricks.Count; i++)
        {
            if (bricks[i].IsBroken) continue;

            switch (bricks[i].HitsRemaining)
            {
                case 5:
                    canvas.FillColor = Colors.DarkBlue;
                    break;
                case 4:
                    canvas.FillColor = Colors.DarkGreen;
                    break;
                case 3:
                    canvas.FillColor = Colors.Orange;
                    break;
                case 2:
                    canvas.FillColor = Colors.Yellow;
                    break;
                case 1:
                    canvas.FillColor = Colors.Red;
                    break;
                default:
                    canvas.FillColor = Colors.White;
                    break;
            }

            if (bricks[i].IsUnbreakable) canvas.FillColor = Colors.DarkOrchid;

            canvas.FillRectangle(bricks[i].Bounds);
            canvas.DrawRectangle(bricks[i].Bounds);
        }

        var msgBox = new RectF(0, GameEngine.GameHeight / 3, GameEngine.GameWidth,
            GameEngine.GameHeight / 3);
        canvas.FontSize = 30;
        canvas.FontColor = Colors.FloralWhite;

        switch (_engine.State)
        {
            case GameState.GameOver:
                canvas.FillColor = Colors.Crimson;
                canvas.FillRectangle(msgBox);
                canvas.DrawString("you lost! :(", msgBox.X, msgBox.Y, msgBox.Width, msgBox.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
                canvas.FontSize = 20;
                canvas.DrawString("Tap to restart!", msgBox.X, msgBox.Y + 30, msgBox.Width, msgBox.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);

                break;

            case GameState.Win:
                canvas.FillColor = Colors.SeaGreen;
                canvas.FillRectangle(msgBox);
                if (!_engine.LifeLost)
                    canvas.DrawString("Flawless clear!", msgBox.X, msgBox.Y - 30, msgBox.Width, msgBox.Height,
                        HorizontalAlignment.Center, VerticalAlignment.Center);
                canvas.DrawString("you won! :D", msgBox.X, msgBox.Y, msgBox.Width, msgBox.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
                canvas.FontSize = 20;
                canvas.DrawString("Tap to restart!", msgBox.X, msgBox.Y + 30, msgBox.Width, msgBox.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);

                break;

            case GameState.Paused:
                canvas.FillColor = Colors.DarkSlateGrey.WithAlpha(0.5f);
                canvas.FillRectangle(msgBox);
                canvas.DrawString("you paused? :/", msgBox.X, msgBox.Y, msgBox.Width, msgBox.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
                break;

            case GameState.LevelComplete:
                canvas.FillColor = Colors.DarkGoldenrod;
                canvas.FillRectangle(msgBox);
                if (!_engine.LifeLost)
                    canvas.DrawString("Flawless clear!", msgBox.X, msgBox.Y - 30, msgBox.Width, msgBox.Height,
                        HorizontalAlignment.Center, VerticalAlignment.Center);
                canvas.DrawString($"you finished the {_engine.CurrentLevelName}‽ S:()", msgBox.X, msgBox.Y,
                    msgBox.Width, msgBox.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
                canvas.FontSize = 20;
                if (_engine.IsCampaign)
                    canvas.DrawString($"Tap to go to \"{_engine.NextLevelName}\"!", msgBox.X, msgBox.Y + 30,
                        msgBox.Width, msgBox.Height,
                        HorizontalAlignment.Center, VerticalAlignment.Center);
                else
                    canvas.DrawString($"Tap to restart!", msgBox.X, msgBox.Y + 30,
                        msgBox.Width, msgBox.Height,
                        HorizontalAlignment.Center, VerticalAlignment.Center);
                break;
        }

        canvas.RestoreState();

        canvas.FontSize = 20;
        canvas.FontColor = DifficultyToTextColor();
        canvas.DrawString($"Score: {_engine.LevelScore}", 0, 0, dirtyRect.Width, 25, HorizontalAlignment.Left,
            VerticalAlignment.Top);
        canvas.DrawString($"Lives: {_engine.Lives}", 0, 25, dirtyRect.Width, 25, HorizontalAlignment.Left,
            VerticalAlignment.Top);
        canvas.DrawString($"Level: \"{_engine.CurrentLevelName}\"", 0, 0, dirtyRect.Width, 25,
            HorizontalAlignment.Right,
            VerticalAlignment.Top);
        canvas.DrawString($"Total Score: {_engine.Score}", 0, 25, dirtyRect.Width, 25, HorizontalAlignment.Right,
            VerticalAlignment.Top);

        canvas.FontColor = Colors.FloralWhite;

        if (_engine.CurrentPowerUp != PowerUpType.None)
            canvas.DrawString($"{PowerUpTypeToString()}!", 0, dirtyRect.Height - 100, dirtyRect.Width, 25,
                HorizontalAlignment.Left,
                VerticalAlignment.Bottom);


        if (_engine.PowerUpTimeLeft <= 0)
            canvas.DrawString($"Power Up Duration: 0", 0, dirtyRect.Height - 75, dirtyRect.Width, 25,
                HorizontalAlignment.Left,
                VerticalAlignment.Bottom);
        else
            canvas.DrawString($"Power Up Duration: {_engine.PowerUpTimeLeft:F1}", 0, dirtyRect.Height - 75,
                dirtyRect.Width, 25,
                HorizontalAlignment.Left,
                VerticalAlignment.Bottom);

        if (_engine.PowerUpCooldownLeft <= 0)
            canvas.DrawString($"Ready!", 0, dirtyRect.Height - 50, dirtyRect.Width, 25,
                HorizontalAlignment.Left,
                VerticalAlignment.Bottom);
        else
            canvas.DrawString($"Power Up Cooldown: {_engine.PowerUpCooldownLeft:F1}", 0, dirtyRect.Height - 50,
                dirtyRect.Width, 25,
                HorizontalAlignment.Left,
                VerticalAlignment.Bottom);


        if (FpsLogger.Enabled)
        {
            canvas.DrawString($"Draw FPS: {_logger.GetFPS():F0}", 0, dirtyRect.Height - 25, dirtyRect.Width, 25,
                HorizontalAlignment.Left,
                VerticalAlignment.Bottom);
        }
    }

    public bool TryScreenToGame(PointF screenP, out PointF gameP)
    {
        if (_scale <= 0)
        {
            gameP = new PointF(0, 0);
            return false;
        }

        var gX = (screenP.X - _tX) / _scale;
        var gY = (screenP.Y - _tY) / _scale;

        gameP = new PointF(gX, gY);

        return true;
    }

    private Color GetPaddleColor()
    {
        switch (_engine.PaddleColour)
        {
            case RegisteredColors.Coral: return Colors.Coral;
            case RegisteredColors.CornflowerBlue: return Colors.CornflowerBlue;
            case RegisteredColors.DarkKhaki: return Colors.DarkKhaki;
            case RegisteredColors.Maroon: return Colors.Maroon;
            default: return Colors.Pink;
        }
    }

    private Color DifficultyToTextColor()
    {
        switch (_engine.GameDifficulty)
        {
            case Difficulty.Easy: return Colors.MediumSeaGreen;
            case Difficulty.Hard: return Colors.Red;
            default: return Colors.FloralWhite;
        }
    }

    private string PowerUpTypeToString()
    {
        switch (_engine.CurrentPowerUp)
        {
            case PowerUpType.MultiBall: return "Multi-Ball!";
            case PowerUpType.WidePaddle: return "Wide Paddle!";
            case PowerUpType.SlowMotion: return "Slow Motion!";
            default: return "";
        }
    }
}