namespace BreakOut;

public class GameDrawable : IDrawable
{
    private readonly GameEngine _engine;
    private float _tX;
    private float _tY;
    private float _scale;
    
    public GameDrawable(GameEngine engine)
    {
        _engine = engine;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (dirtyRect.Height <= 0 || dirtyRect.Width <= 0) return;
        
        var balls = _engine.Balls;
        var bricks = _engine.Bricks;
        _scale = Math.Min(dirtyRect.Height/GameEngine.GameHeight, dirtyRect.Width/GameEngine.GameWidth);

        _tX = (dirtyRect.Width - _scale * GameEngine.GameWidth) / 2;
        _tY = (dirtyRect.Height - _scale * GameEngine.GameHeight) / 2;
        
        canvas.FillColor = Colors.DarkSlateGray;
        canvas.FillRectangle(0, 0, dirtyRect.Width, dirtyRect.Height);
        
        canvas.SaveState();
        
        canvas.StrokeSize = 3;
        canvas.StrokeColor = Colors.Black;
        
        canvas.ClipRectangle(_tX, _tY, GameEngine.GameWidth * _scale, GameEngine.GameHeight *  _scale);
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
        
        canvas.FillColor = Colors.Pink;
        canvas.FillRectangle(_engine.Paddle.Bounds);
        canvas.DrawRectangle(_engine.Paddle.Bounds);
        
        for (var i = 0; i < bricks.Count; i++)
        {
            if (bricks[i].IsBroken) continue;

            switch (i / GameEngine.Columns)
            {
                case 0:
                    canvas.FillColor = Colors.DarkBlue;
                    break;
                case 1: 
                    canvas.FillColor = Colors.DarkGreen;
                    break;
                case 2:
                    canvas.FillColor = Colors.Orange;
                    break;
                case 3:
                    canvas.FillColor = Colors.Yellow;
                    break;
                case 4:
                    canvas.FillColor = Colors.Red;
                    break;
                default:
                    canvas.FillColor = Colors.White;
                    break;
            }
            
            canvas.FillRectangle(bricks[i].Bounds);
            canvas.DrawRectangle(bricks[i].Bounds);
        }
        
        canvas.RestoreState();
        
        canvas.FontColor = Colors.FloralWhite;
        canvas.FontSize = 20;
        canvas.DrawString("Score: " + _engine.Score, 0, 10, dirtyRect.Width, 20, HorizontalAlignment.Left, VerticalAlignment.Top);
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
}