using System.Diagnostics;
using BreakOut.Game;
using BreakOut.Models;
using BreakOut.Services;

namespace BreakOut.Views;

public partial class GamePage : ContentPage, IQueryAttributable
{
#if WINDOWS
    private const int TickIntervalMs = 8;
#else
    private const int TickIntervalMs = 16;
#endif
    private const float MaxDtS = 0.1f;
    private IDispatcherTimer _timer = null!;
    private readonly GameEngine _engine;
    private readonly Stopwatch _stopwatch = new();
    private readonly GameDrawable _drawable;
    private Window? _window;
    private readonly ProgressService _progress;
    private readonly SettingsService _settings;
    public const string QueryKey = "Level";
    private bool _notifyImageFail = false;
    private FpsLogger _logger = new();

    public GamePage(ProgressService progress, SettingsService settings, ImageService imageService)
    {
        InitializeComponent();

        InitialiseTimer();

        _settings = settings;
        _engine = new(_settings.CurrentSettings);

        var imageFileName = _settings.CurrentSettings.PaddleImageFile;
        var image = imageService.GetPaddleImage(imageFileName);
        if (image == null && !string.IsNullOrWhiteSpace(imageFileName))
        {
            _notifyImageFail = true;
            _settings.CurrentSettings.PaddleImageFile = null;
            imageService.DeleteUnusedImages(null);
        }

        _drawable = new GameDrawable(_engine, image);
        GameView.Drawable = _drawable;
        InitialiseGameView();

        InitialiseButtons();

        _progress = progress;

        _engine.LevelCompleted += OnLevelCompleted;
        _engine.GameEnded += OnGameEnd;

        if (settings.CurrentSettings.VibrationEnabled &&
            HapticFeedback.Default.IsSupported)
            _engine.BrickBreak += OnBrickBreak;
    }

    protected async override void OnAppearing()
    {
        _window = Shell.Current.Window;
        Debug.WriteLine($"[WINDOW] _window is null: {_window == null}");
        base.OnAppearing();

        if (_notifyImageFail)
        {
            _notifyImageFail = false;
            await _settings.SaveAsync();
            await DisplayAlertAsync("Error!", "Could not get custom paddle image! Using a predefined colour!", "OK");
        }

        _stopwatch.Restart();
        _timer.Start();

        if (_window == null)
        {
            Debug.WriteLine("[WARNING] Window is null! Auto-pause disabled!");
            return;
        }

        _window.Stopped += StopTick;
        _window.Deactivated += OnWindowDeactivated;
        _window.Resumed += ResumeTick;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _timer.Stop();
        _stopwatch.Stop();

        if (_window == null)
        {
            Debug.WriteLine("[WARNING] Window is null! Cannot unsubscribe!");
            return;
        }

        _window.Stopped -= StopTick;
        _window.Deactivated -= OnWindowDeactivated;
        _window.Resumed -= ResumeTick;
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

    protected override bool OnBackButtonPressed()
    {
        switch (_engine.State)
        {
            case GameState.Playing:
            case GameState.Serving:
                _engine.ForcePause();
                return true;
        }

        return false;
    }

    private async void OnGameEnd(object? sender, EventArgs e)
    {
        var result = await _progress.RecordGameEndAsync(_engine.Score);
        if (!result)
            await DisplayAlertAsync("Error!", "Could not save the game!", "OK");
    }

    private async void OnLevelCompleted(object? sender, EventArgs e)
    {
        var result = await _progress.RecordLevelCompleteAsync(_engine.CurrentLevel, _engine.LevelScore);
        if (!result)
            await DisplayAlertAsync("Error!", "Could not save the game!", "OK");
    }

    private void OnBrickBreak(object? sender, EventArgs e)
    {
        HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        Debug.WriteLine("[BREAK] Brick Break! Haptics should have fired!");
    }

    private async void ExitToMenu(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void UpdateButtons()
    {
        switch (_engine.State)
        {
            case GameState.Paused:
                PauseButton.IsVisible = true;
                MenuButton.IsVisible = true;
                PauseButton.Text = "Resume";
                break;

            case GameState.Playing:
            case GameState.Serving:
                PauseButton.IsVisible = true;
                MenuButton.IsVisible = false;
                PauseButton.Text = "Pause";
                break;

            default:
                PauseButton.IsVisible = false;
                MenuButton.IsVisible = true;
                PauseButton.Text = "Pause";
                break;
        }
    }

    private void OnWindowDeactivated(object? sender, EventArgs e)
    {
        _engine.ForcePause();
        Debug.WriteLine("[WINDOW] Window Deactivated!");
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
        GameView.SizeChanged += OnResolutionChange;
    }

    private void OnResolutionChange(object? sender, EventArgs e)
    {
        switch (_engine.State)
        {
            case GameState.Playing:
                _engine.ForcePause();
                break;

            default:
                break;
        }
    }

    private void InitialiseButtons()
    {
        PauseButton.Clicked += OnPausePressed;
        MenuButton.Clicked += ExitToMenu;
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
        if (FpsLogger.Enabled)
            Debug.WriteLine($"[FPS] FPS: {_logger.GetFPS():F0}");

        GameView.Invalidate();
        UpdateButtons();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(QueryKey, out var chosenLevel))
        {
            if (chosenLevel is int levelIndex)
            {
                if (_progress.IsUnlocked(levelIndex))
                    _engine.NewGame(levelIndex, campaignMode: false);
                else
                    ExitToMenu(new(), new());
            }
        }
    }
}