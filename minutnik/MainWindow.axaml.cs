using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private const string InvalidDurationMessage = "Nieprawidłowa wartość czasu (podaj liczbę dodatnią, np. 25 lub 25,5).";

    private readonly DispatcherTimer _timer;
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private bool _hasStartedCurrentPhase;
    private int _remainingSeconds = 25 * 60;
    private int _cycles;
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;
        UpdateDisplay();
    }

    private void OnDurationTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (WorkDurationInput is null || BreakDurationInput is null ||
            ValidationText is null || TimeText is null || PhaseText is null)
        {
            return;
        }

        bool workValid = TryParseMinutes(WorkDurationInput.Text, out int workSeconds);
        bool breakValid = TryParseMinutes(BreakDurationInput.Text, out _);

        if (!workValid || !breakValid)
        {
            ValidationText.Text = InvalidDurationMessage;
            return;
        }

        ValidationText.Text = string.Empty;

        if (!_isRunning && _isWorkPhase && !_hasStartedCurrentPhase)
        {
            _remainingSeconds = workSeconds;
            UpdateDisplay();
        }
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
            return;
        }

        if (!TryParseMinutes(WorkDurationInput.Text, out int workSeconds) ||
            !TryParseMinutes(BreakDurationInput.Text, out _))
        {
            ValidationText.Text = InvalidDurationMessage;
            return;
        }

        ValidationText.Text = string.Empty;

        if (!_hasStartedCurrentPhase)
        {
            _remainingSeconds = _isWorkPhase ? workSeconds : GetBreakSeconds();
            _hasStartedCurrentPhase = true;
            UpdateDisplay();
        }

        _isRunning = true;
        StartPauseButton.Content = "Pauza";
        _timer.Start();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _hasStartedCurrentPhase = false;
        StartPauseButton.Content = "Start";

        if (TryParseMinutes(WorkDurationInput.Text, out int workSeconds))
        {
            _remainingSeconds = workSeconds;
            ValidationText.Text = TryParseMinutes(BreakDurationInput.Text, out _)
                ? string.Empty
                : InvalidDurationMessage;
        }
        else
        {
            _remainingSeconds = 25 * 60;
            ValidationText.Text = InvalidDurationMessage;
        }

        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateDisplay();
        }

        if (_remainingSeconds <= 0)
        {
            if (_isWorkPhase)
            {
                _cycles++;
                _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
                HistoryList.ItemsSource = _history.ToArray();
                CyclesText.Text = $"Skończone cykle: {_cycles}";

                _isWorkPhase = false;
                _hasStartedCurrentPhase = true;
                _remainingSeconds = GetBreakSeconds();
                UpdateDisplay();
            }
            else
            {
                _timer.Stop();
                _isRunning = false;
                _isWorkPhase = true;
                _hasStartedCurrentPhase = false;
                _remainingSeconds = TryParseMinutes(WorkDurationInput.Text, out int workSeconds)
                    ? workSeconds
                    : 25 * 60;
                StartPauseButton.Content = "Start";
                UpdateDisplay();
            }
        }
    }

    private int GetBreakSeconds()
    {
        return TryParseMinutes(BreakDurationInput.Text, out int breakSeconds)
            ? breakSeconds
            : 5 * 60;
    }

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;
        TimeText.Text = $"{minutes:D2}:{seconds:D2}";
        PhaseText.Text = _isWorkPhase ? "Faza: Praca" : "Faza: Przerwa";
    }

    private static bool TryParseMinutes(string? text, out int seconds)
    {
        seconds = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out double minutes))
        {
            return false;
        }

        if (minutes <= 0 || double.IsNaN(minutes) || double.IsInfinity(minutes))
        {
            return false;
        }

        seconds = Math.Max(1, (int)Math.Round(minutes * 60));
        return true;
    }
}
