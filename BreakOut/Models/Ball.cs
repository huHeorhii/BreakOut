namespace BreakOut.Models;

public class Ball
{
    // Responsible for the centre x and y coordinates of the circle
    private float _posX;
    private float _posY;
    private float _prevX;
    private float _prevY;
    
    public const float DefaultXVel = 200;
    public const float DefaultYVel = -200;
    
    public const float DefaultRadius = 10;
    
    public Ball(float posX, float posY)
    {
        PosX = posX;
        PosY = posY;
        
        PrevX = posX;
        PrevY = posY;
    }
    
    public float PosX
    {
        get => _posX;
        set => _posX = value;
    }

    public float PosY
    {
        get => _posY;
        set => _posY = value;
    }

    public float PrevX
    {
        get =>  _prevX;
        private set => _prevX = value;
    }
    
    public float PrevY
    {
        get =>  _prevY;
        private set => _prevY = value;
    }

    public float VelX { get; set; } = DefaultXVel;

    public float VelY { get; set; } = DefaultYVel;

    public float Radius { get; set; } = DefaultRadius;

    public float Speed => MathF.Sqrt(VelX * VelX + VelY * VelY);
    
    public float Left => PosX - Radius;
    
    public float Right => PosX + Radius;
    
    public float Top => PosY - Radius;
    
    public float Bottom => PosY + Radius;
    
    public float PrevLeft => PrevX - Radius;
    
    public float PrevRight => PrevX + Radius;
    
    public float PrevTop => PrevY - Radius;
    
    public float PrevBottom => PrevY + Radius;
    
    public void Move(float dt)
    {
        PrevX = PosX;
        PrevY = PosY;
        
        PosX += VelX * dt;
        PosY += VelY * dt;
    }
}