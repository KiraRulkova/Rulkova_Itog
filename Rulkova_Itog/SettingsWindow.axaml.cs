using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using System.IO;

namespace Rulkova_Itog
{
    public partial class SettingsWindow : Window
    {
        public int WidthValue { get; set; } = 700;
        // ИЗМЕНЕНО: фон по умолчанию теперь светло-зеленый
        public IBrush? BackgroundBrush { get; set; } = Brushes.LightGreen;
        public bool IsApplied { get; private set; }

        private const string SettingsFile = "settings.txt";

        public SettingsWindow()
        {
            InitializeComponent();
            LoadCurrentFromMainWindow();
        }

        private void LoadCurrentFromMainWindow()
        {
            if (Owner is MainWindow main)
            {
                WidthValue = (int)main.Width;
                if (WidthValue <= 500) RbW500.IsChecked = true;
                else if (WidthValue <= 800) RbW700.IsChecked = true;
                else RbW900.IsChecked = true;


                if (main.Background == Brushes.LightGray) RbLightGray.IsChecked = true;
                else if (main.Background == Brushes.LightBlue) RbLightBlue.IsChecked = true;
                else RbLightGreen.IsChecked = true;
            }
        }

        private void Apply_Click(object? sender, RoutedEventArgs e)
        {
            if (RbLightGreen?.IsChecked == true) BackgroundBrush = Brushes.LightGreen;
            else if (RbLightGray?.IsChecked == true) BackgroundBrush = Brushes.LightGray;
            else if (RbLightBlue?.IsChecked == true) BackgroundBrush = Brushes.LightBlue;
            else BackgroundBrush = Brushes.LightGreen;

            if (RbW500?.IsChecked == true) WidthValue = 500;
            else if (RbW900?.IsChecked == true) WidthValue = 900;
            else WidthValue = 700;

            IsApplied = true;
            SaveSettings();
            Close();
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            IsApplied = false;
            Close();
        }

        private void SaveSettings()
        {
            try
            {
                // Определяем цвет напрямую по состоянию RadioButton (самый надежный способ)
                string colorCode = "LightGreen";
                if (RbLightGray?.IsChecked == true) colorCode = "LightGray";
                else if (RbLightBlue?.IsChecked == true) colorCode = "LightBlue";

                using var writer = new StreamWriter(SettingsFile, append: false);
                writer.WriteLine(colorCode);
                writer.WriteLine(WidthValue);
            }
            catch
            {
                // игнорируем ошибки записи 
            }
        }

        public static void LoadSettings(MainWindow main)
        {
            // Если файла нет, сразу устанавливаем светло-зеленый по умолчанию
            if (!File.Exists(SettingsFile))
            {
                main.Background = Brushes.LightGreen;
                return;
            }

            try
            {
                var lines = File.ReadAllLines(SettingsFile);
                if (lines.Length < 2) return;

                string colorCode = lines[0].Trim();
                if (!int.TryParse(lines[1].Trim(), out int width)) return;

                main.Width = width;
                main.Background = colorCode switch
                {
                    "LightGray" => Brushes.LightGray,
                    "LightBlue" => Brushes.LightBlue,
                    "LightGreen" => Brushes.LightGreen,
                    _ => Brushes.LightGreen // по умолчанию светло-зеленый
                };
            }
            catch
            {
                // файл повреждён — оставляем значения по умолчанию (светло-зеленый)
                main.Background = Brushes.LightGreen;
            }
        }
    }
}