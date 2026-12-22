using Avalonia.Controls;
using System.Globalization;
using System.Text;

namespace Rulkova_Itog;

public partial class MainWindow : Window
{
    private const double StandardKmh = 15.0;
    public MainWindow()
    {
        InitializeComponent();
    }

    private void CalculateButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string? surname = SurnameInput.Text;
        if (string.IsNullOrWhiteSpace(surname))
        {
            ResultText.Text = "Введите фамилию участника.";
            return;
        }

        string? distanceText = DistanceInput.Text;
        if (string.IsNullOrWhiteSpace(distanceText))
        {
            ResultText.Text = "Введите дистанцию.";
            return;
        }
        if (!double.TryParse(distanceText, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double distance)
            || !double.IsFinite(distance))
        {
            ResultText.Text = "Дистанция должна быть корректным числом.";
            return;
        }
        if (distance <= 0)
        {
            ResultText.Text = "Дистанция должна быть больше 0.";
            return;
        }
        string? timeText = TimeInput.Text;
        if (string.IsNullOrWhiteSpace(timeText))
        {
            ResultText.Text = "Введите время.";
            return;
        }
        if (!double.TryParse(timeText, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double time)
            || !double.IsFinite(time))
        {
            ResultText.Text = "Время должно быть корректным числом.";
            return;
        }
        if (time <= 0)
        {
            ResultText.Text = "Время должно быть больше 0.";
            return;
        }

        double speedMs = distance / time;         
        double speedKmh = speedMs * 3.6;          
        double timePer100m = 100.0 / speedMs;      

        var sb = new StringBuilder();
        sb.AppendLine($"Участник: {surname.Trim()}");

        if (RbSpeedMS?.IsChecked == true)
        {
            sb.AppendLine($"Скорость: {speedMs:F2} м/с");
        }
        else if (RbSpeedKMH?.IsChecked == true)
        {
            sb.AppendLine($"Скорость: {speedKmh:F2} км/ч");
        }
        else if (RbCompare?.IsChecked == true)
        {
            sb.AppendLine($"Скорость: {speedKmh:F2} км/ч");
            if (speedKmh >= StandardKmh)
                sb.AppendLine($"Результат ВЫШЕ норматива ({StandardKmh} км/ч)");
            else
                sb.AppendLine($"Результат НИЖЕ норматива ({StandardKmh} км/ч)");
        }

        if (Show100mCheckBox?.IsChecked == true)
        {
            sb.AppendLine($"Время на 100 м: {timePer100m:F2} с");
        }

        ResultText.Text = sb.ToString();
    }
}