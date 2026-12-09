using System.Diagnostics;

namespace BreakOut;

public partial class MainPage : ContentPage
{
    private const int TickIntervalMs = 16;
    private const float MaxDtS = 0.1f;
    private IDispatcherTimer _timer = null!;
    private readonly GameEngine _engine = new();
    private readonly Stopwatch _stopwatch = new();
    private readonly GameDrawable _drawable;

    public MainPage()
    {
        InitializeComponent();

        InitialiseTimer();

        _drawable = new GameDrawable(_engine);
        GameView.Drawable = _drawable;
        InitialiseGameView();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _stopwatch.Restart();
        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer.Stop();
        _stopwatch.Stop();
    }

    private void OnPointerMove(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length == 0) return;
        if (_drawable.TryScreenToGame(e.Touches[0], out PointF position))
            _engine.MovePaddleTo(position.X);
    }

    private void OnPointerTap(object? sender, TouchEventArgs e)
    {
        _engine.Tap();
    }

    private void OnTapStarted(object? sender, TouchEventArgs e)
    {
        _engine.PressStarted();
    }

    private void InitialiseGameView()
    {
        GameView.StartInteraction += OnPointerMove;
        GameView.StartInteraction += OnTapStarted;
        GameView.DragInteraction += OnPointerMove;
        GameView.MoveHoverInteraction += OnPointerMove;
        GameView.EndInteraction += OnPointerTap;
    }

    private void InitialiseTimer()
    {
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(TickIntervalMs);
        _timer.Tick += Tick;
    }

    private void Tick(object? sender, EventArgs e)
    {
        var dt = (float)_stopwatch.Elapsed.TotalSeconds;
        if (dt > MaxDtS) dt = MaxDtS;
        _stopwatch.Restart();

        _engine.Update(dt);

        GameView.Invalidate();
    }
}