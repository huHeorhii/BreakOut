namespace BreakOut;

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
}