using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Rulkova_Itog;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private const double StandardKmh = 15.0;

    private string _surname = string.Empty;
    private string _distanceText = string.Empty;
    private string _timeText = string.Empty;
    private string _result = "";

    private bool _isSpeedMS = true;
    private bool _isSpeedKMH;
    private bool _isCompare;
    private bool _show100m;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public string Surname
    {
        get => _surname;
        set { _surname = value; OnPropertyChanged(); Recalculate(); }
    }

    public string DistanceText
    {
        get => _distanceText;
        set { _distanceText = value; OnPropertyChanged(); Recalculate(); }
    }

    public string TimeText
    {
        get => _timeText;
        set { _timeText = value; OnPropertyChanged(); Recalculate(); }
    }

    public bool IsSpeedMS
    {
        get => _isSpeedMS;
        set { _isSpeedMS = value; OnPropertyChanged(); Recalculate(); }
    }

    public bool IsSpeedKMH
    {
        get => _isSpeedKMH;
        set { _isSpeedKMH = value; OnPropertyChanged(); Recalculate(); }
    }

    public bool IsCompare
    {
        get => _isCompare;
        set { _isCompare = value; OnPropertyChanged(); Recalculate(); }
    }

    public bool Show100m
    {
        get => _show100m;
        set { _show100m = value; OnPropertyChanged(); Recalculate(); }
    }

    public string Result
    {
        get => _result;
        private set { _result = value; OnPropertyChanged(); }
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        SettingsWindow.LoadSettings(this);
    }

    private void Recalculate()
    {
        if (string.IsNullOrWhiteSpace(Surname) ||
            string.IsNullOrWhiteSpace(DistanceText) ||
            string.IsNullOrWhiteSpace(TimeText))
        {
            Result = "Заполните все поля для расчёта.";
            return;
        }

        if (!double.TryParse(DistanceText, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double distance) ||
            !double.IsFinite(distance))
        {
            Result = "Дистанция должна быть корректным числом.";
            return;
        }
        if (distance <= 0)
        {
            Result = "Дистанция должна быть больше 0.";
            return;
        }

        if (!double.TryParse(TimeText, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double time) ||
            !double.IsFinite(time))
        {
            Result = "Время должно быть корректным числом.";
            return;
        }
        if (time <= 0)
        {
            Result = "Время должно быть больше 0.";
            return;
        }

        double speedMs = distance / time;
        double speedKmh = speedMs * 3.6;
        double timePer100m = 100.0 / speedMs;

        var sb = new StringBuilder();
        sb.AppendLine($"Участник: {Surname.Trim()}");

        if (IsSpeedMS)
        {
            sb.AppendLine($"Скорость: {speedMs:F2} м/с");
        }
        else if (IsSpeedKMH)
        {
            sb.AppendLine($"Скорость: {speedKmh:F2} км/ч");
        }
        else if (IsCompare)
        {
            sb.AppendLine($"Скорость: {speedKmh:F2} км/ч");
            if (speedKmh >= StandardKmh)
                sb.AppendLine($"Результат ВЫШЕ норматива ({StandardKmh} км/ч). ✓");
            else
                sb.AppendLine($"Результат НИЖЕ норматива ({StandardKmh} км/ч). ✗");
        }

        if (Show100m)
        {
            sb.AppendLine($"Время на 100 м: {timePer100m:F2} с");
        }

        Result = sb.ToString();
    }

    private void SpeedMtSc_Click(object? sender, RoutedEventArgs e)
    {
        IsSpeedMS = true;
        IsSpeedKMH = false;
        IsCompare = false;
    }

    private void SpeedKmH_Click(object? sender, RoutedEventArgs e)
    {
        IsSpeedMS = false;
        IsSpeedKMH = true;
        IsCompare = false;
    }

    private void SravSNormativ_Click(object? sender, RoutedEventArgs e)
    {
        IsSpeedMS = false;
        IsSpeedKMH = false;
        IsCompare = true;
    }

    private void Time100m_Click(object? sender, RoutedEventArgs e)
    {
        Show100m = !Show100m;
    }

    private async void MenuSettings_Click(object? sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow();

        await settings.ShowDialog(this);


        if (settings.IsApplied)
        {
            this.Width = settings.WidthValue;
            this.Background = settings.BackgroundBrush;
        }
    }
}