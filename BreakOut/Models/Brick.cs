namespace BreakOut.Models;

public class Brick
{
    private int _hitsRemaining;
    private int _initialHits;

    public bool IsBroken => HitsRemaining <= 0;
    public bool IsUnbreakable { get; } = false;

    public Brick(float posX, float posY, float width, float height, int hits)
    {
        Bounds = new RectF(posX, posY, width, height);
        HitsRemaining = hits;
        _initialHits = hits;

        if (hits == '-')
        {
            IsUnbreakable = true;
        }
    }
    
    public int HitsRemaining
    {
        get => _hitsRemaining;
        set => _hitsRemaining = value;
    }

    public int InitialHits => _initialHits;

    public RectF Bounds { get;}
}