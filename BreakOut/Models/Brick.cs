namespace BreakOut.Models;

public class Brick
{
    private int _hitsRemaining;

    public bool IsBroken => HitsRemaining <= 0;

    public Brick(float posX, float posY, float width, float height)
    {
        Bounds = new RectF(posX, posY, width, height);
        _hitsRemaining = 1;
    }
    
    public int HitsRemaining
    {
        get => _hitsRemaining;
        set => _hitsRemaining = value;
    }

    public RectF Bounds { get;}
}