using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly List<string> _history = new();
    private int _remainingSeconds = 25 * 60;
    private int _completedCycles;
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private bool _hasStarted;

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

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Wznów";
            return;
        }

        if (!_hasStarted)
        {
            if (!TryGetMinutes(WorkMinutesBox.Text, out int workSeconds))
            {
                StatusText.Text = "Nieprawidłowa długość pracy. Użyj liczby (np. 25 lub 25,5).";
                return;
            }

            if (!TryGetMinutes(BreakMinutesBox.Text, out _))
            {
                StatusText.Text = "Nieprawidłowa długość przerwy. Użyj liczby (np. 5 lub 5,5).";
                return;
            }

            StatusText.Text = string.Empty;
            _remainingSeconds = workSeconds;
            _hasStarted = true;
            UpdateDisplay();
        }

        _timer.Start();
        _isRunning = true;
        StartPauseButton.Content = "Pauza";
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _hasStarted = false;
        _isWorkPhase = true;
        StatusText.Text = string.Empty;

        _remainingSeconds = TryGetMinutes(WorkMinutesBox.Text, out int workSeconds)
            ? workSeconds
            : 25 * 60;

        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateDisplay();
            return;
        }

        if (_isWorkPhase)
        {
            _completedCycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _isWorkPhase = false;
            _remainingSeconds = TryGetMinutes(BreakMinutesBox.Text, out int breakSeconds)
                ? breakSeconds
                : 5 * 60;
        }
        else
        {
            _isWorkPhase = true;
            _remainingSeconds = TryGetMinutes(WorkMinutesBox.Text, out int workSeconds)
                ? workSeconds
                : 25 * 60;
        }

        UpdateDisplay();
    }

    private static bool TryGetMinutes(string? input, out int seconds)
    {
        if (double.TryParse(input?.Trim(), out double minutes) && minutes > 0)
        {
            seconds = Math.Max(1, (int)Math.Round(minutes * 60));
            return true;
        }

        seconds = 0;
        return false;
    }

    private void UpdateDisplay()
    {
        PhaseText.Text = _isWorkPhase ? "Praca" : "Przerwa";

        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;
        TimerText.Text = $"{minutes:00}:{seconds:00}";

        CyclesText.Text = $"Skończone cykle: {_completedCycles}";
    }
}
