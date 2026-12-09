using System.Diagnostics;

using BreakOut.Game;
using BreakOut.Models;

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

        InitialisePauseButton();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Window?.Stopped += StopTick;
        Window?.Deactivated += OnWindowDeactivated;
        Window?.Resumed += ResumeTick;
        _stopwatch.Restart();
        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Window?.Stopped -= StopTick;
        Window?.Deactivated -= OnWindowDeactivated;
        Window?.Resumed -= ResumeTick;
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

    private void OnPausePressed(object? sender, EventArgs e)
    {
        _engine.TogglePause();
    }

    private void UpdatePauseButton()
    {
        switch (_engine.State)
        {
            case GameState.Paused:
                PauseButton.IsVisible = true;
                PauseButton.Text = "Resume";
                break;

            case GameState.Playing:
            case GameState.Serving:
                PauseButton.IsVisible = true;
                PauseButton.Text = "Pause";
                break;

            default:
                PauseButton.IsVisible = false;
                PauseButton.Text = "Pause";
                break;
        }
    }

    private void OnWindowDeactivated(object? sender, EventArgs e)
    {
        _engine.ForcePause();
    }

    private void StopTick(object? sender, EventArgs e)
    {
        _timer.Stop();
        _stopwatch.Stop();
    }

    private void ResumeTick(object? sender, EventArgs e)
    {
        _stopwatch.Restart();
        _timer.Start();
    }

    private void InitialiseGameView()
    {
        GameView.StartInteraction += OnPointerMove;
        GameView.StartInteraction += OnTapStarted;
        GameView.DragInteraction += OnPointerMove;
        GameView.MoveHoverInteraction += OnPointerMove;
        GameView.EndInteraction += OnPointerTap;
    }

    private void InitialisePauseButton()
    {
        PauseButton.Clicked += OnPausePressed;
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
        UpdatePauseButton();
    }
}