using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace TIMER_ISRPO_lab_15_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetupTimer();
            FillComboBox();
        }
        private DispatcherTimer timer;
        private int remainingSeconds;

        private void SetupTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            if (remainingSeconds <= 0)
            {
                timer.Stop();
                Start.Content = "Старт";
                MessageBox.Show("Время вышло!");
            }

            UpdateTimerDisplay(remainingSeconds);
        }
        private void FillComboBox()
        {
            ComboBox.Items.Add("15 минут");
            ComboBox.Items.Add("25 минут");
            ComboBox.Items.Add("45 минут");
            ComboBox.SelectedIndex = 1;
        }
        private void UpdateTimerDisplay(int seconds)
        {
            int minutes = seconds / 60;
            int secs = seconds % 60;
            Label.Content = $"{minutes:D2}:{secs:D2}";
        }
        private int GetSelectedMinutes()
        {
            string selected = ComboBox.SelectedItem?.ToString();

            if (selected == "15 минут") return 15;
            if (selected == "25 минут") return 25;
            if (selected == "45 минут") return 45;

            return 25; // Значение по умолчанию
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            int minutes = GetSelectedMinutes();
            remainingSeconds = minutes * 60;

            timer.Start();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            int minutes = GetSelectedMinutes();
            remainingSeconds = minutes * 60;
            UpdateTimerDisplay(remainingSeconds);
        }
    }
}