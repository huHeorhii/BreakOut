using System.Diagnostics;

namespace BreakOut.Game;

public class FpsLogger
{
    public static bool Enabled { get; } = false;
    private readonly Stopwatch _fpsWatch = Stopwatch.StartNew();
    private int _frameCount;
    private float _framesPerSecond;

    public float GetFPS()
    {
        _frameCount++;
        var elapsed = _fpsWatch.ElapsedMilliseconds;
        if (elapsed >= 1000)
        {
            _framesPerSecond = _frameCount * 1000f / elapsed;
            _frameCount = 0;
            _fpsWatch.Restart();
        }

        return _framesPerSecond;
    }
}