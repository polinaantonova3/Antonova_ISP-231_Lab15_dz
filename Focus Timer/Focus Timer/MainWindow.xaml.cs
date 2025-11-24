using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Focus_Timer
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private int seconds;
        private bool running = false;
        private const int DEFAULT_DURATION = 25;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            ResetTimer(DEFAULT_DURATION);
        }
        private void InitializeTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }
        private void ResetTimer(int minutes)
        {
            seconds = minutes * 60;
            UpdateTimeDisplay();
            running = false;
            StartButton.Content = "Старт";
            DurationComboBox.IsEnabled = true;
        }
        private void UpdateTimeDisplay()
        {
            int minutes = seconds / 60;
            int secunds = seconds % 60;
            TimeDisplay.Text = $"{minutes:D2}:{secunds:D2}";
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            seconds--;

            if (seconds <= 0)
            {
                timer.Stop();
                running = false;
                StartButton.Content = "Старт";
                TimeDisplay.Text = "00:00";
                MessageBox.Show("Время вышло! Фокус-сессия завершена.", "Focus Timer",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                ResetTimer(GetSelectedDuration());
            }
            else
            {
                UpdateTimeDisplay();
            }
        }
        private int GetSelectedDuration()
        {
            if (DurationComboBox.SelectedItem is ComboBoxItem item &&
                int.TryParse(item.Content.ToString(), out int minutes))
            {
                return minutes;
            }
            return DEFAULT_DURATION;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!running)
            {
                timer.Start();
                running = true;
                StartButton.Content = "Пауза";
                DurationComboBox.IsEnabled = false;
            }
            else
            {
                timer.Stop();
                running = false;
                StartButton.Content = "Старт";
                DurationComboBox.IsEnabled = true;
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            ResetTimer(GetSelectedDuration());
        }
        private void DurationComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (!running)
            {
                ResetTimer(GetSelectedDuration());
            }
        }
    }
}