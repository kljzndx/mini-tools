using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace DigitalClockWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double _tickVolume = 0;

        public MainWindow()
        {
            InitializeComponent();

            this.Left = SystemParameters.WorkArea.Width - this.Width;
            this.Top = SystemParameters.WorkArea.Height - this.Height;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) =>
            {
                var now = DateTime.Now;
                string longTimeString = now.ToLongTimeString();

                Time_TextBlock.Text = longTimeString;

                if (_tickVolume > 0)
                    PlayTick(int.Parse(longTimeString.Last().ToString() ?? "0"));

                string filePath = Path.Combine(Environment.CurrentDirectory, "date-time.txt");
                File.WriteAllText(filePath, $"{now.ToShortDateString()}    {longTimeString}", Encoding.UTF8);
            };
            timer.Start();
        }

        private void PlayTick(int sec)
        {
            if (sec % 2 == 0)
                Big_Player.Play();
            else
                Small_Player.Play();
        }

        private void SetVolume(double volume)
        {
            _tickVolume = volume;
            Big_Player.Volume = volume;
            Small_Player.Volume = volume;
        }

        private void Player_MediaEnded(object sender, RoutedEventArgs e)
        {
            if (sender is not MediaElement ply)
                return;

            ply.Stop();
        }

        private void VolumeChange_MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem theItem)
                return;

            SetVolume(double.Parse((string)theItem.Tag));

            foreach (MenuItem item in Volumes_MenuItem.Items)
            {
                item.IsChecked = item == theItem;
            }
        }

        private void Exit_MenuItem_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
