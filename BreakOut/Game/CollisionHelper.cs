namespace BreakOut.Game;

using BreakOut.Models;

public static class CollisionHelper
{
    public static bool CircleIntersectsRect(Ball ball, RectF rectangle)
    {
        var dx = ball.PosX -
                 Math.Clamp(ball.PosX, rectangle.Left, rectangle.Right);
        var dy = ball.PosY -
                 Math.Clamp(ball.PosY, rectangle.Top, rectangle.Bottom);
        var r = ball.Radius;

        return dx * dx + dy * dy <= r * r;
    }

    public static void BounceOffRect(Ball ball, RectF rectangle)
    {
        var fromLeft = ball.Right - rectangle.Left;
        var fromRight = rectangle.Right - ball.Left;
        var fromTop = ball.Bottom - rectangle.Top;
        var fromBottom = rectangle.Bottom - ball.Top;

        var fullyLeft = ball.PrevRight <= rectangle.Left;
        var fullyRight = ball.PrevLeft >= rectangle.Right;
        var fullyTop = ball.PrevBottom <= rectangle.Top;
        var fullyBottom = ball.PrevTop >= rectangle.Bottom;
        
        var horizontalHit = fullyLeft ||  fullyRight;
        var verticalHit = fullyTop ||  fullyBottom;

        var horizontalDepth = Math.Min(fromLeft, fromRight);
        var verticalDepth = Math.Min(fromTop, fromBottom);

        bool sideHit;

        if ((horizontalHit && verticalHit) || (!horizontalHit && !verticalHit))
        {
            sideHit = horizontalDepth < verticalDepth;
        }
        else if (horizontalHit)
        {
            sideHit = true;
        }
        else
        {
            sideHit = false;
        }

        if (sideHit)
        {
            if (fromLeft < fromRight)
            {
                ball.VelX = -Math.Abs(ball.VelX);
                ball.PosX = rectangle.Left - ball.Radius;
            }
            else
            {
                ball.VelX = Math.Abs(ball.VelX);
                ball.PosX = rectangle.Right + ball.Radius;
            }
        }
        else
        {
            if (fromTop < fromBottom)
            {
                ball.VelY = -Math.Abs(ball.VelY);
                ball.PosY = rectangle.Top - ball.Radius;
            }
            else
            {
                ball.VelY = Math.Abs(ball.VelY);
                ball.PosY = rectangle.Bottom + ball.Radius;
            }
        }
    }
}