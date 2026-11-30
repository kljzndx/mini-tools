using NAudio.Wave;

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
        private WaveOut _player;

        public MainWindow()
        {
            string path = Path.Join(Path.GetDirectoryName(Environment.ProcessPath), "Assets/ding.mp3");
            _player = new WaveOut();
            _player.Init(new AudioFileReader(path).ToWaveProvider());
            _player.Volume = 0.5f;
            _player.PlaybackStopped += (s, e) => _player.Init(new AudioFileReader(path).ToWaveProvider());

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

                PlayDing(now.Minute);

                string filePath = Path.Combine(Environment.CurrentDirectory, "date-time.txt");
                File.WriteAllText(filePath, $"{now.ToShortDateString()}    {longTimeString}", Encoding.UTF8);
            };
            timer.Start();
        }

        private int _dingPlayedMinute = -1;

        private void PlayDing(int minute)
        {
            if (_player.Volume > 0 && _dingPlayedMinute != minute &&
                minute % 5 == 0)
            {
                _player.Play();
                _dingPlayedMinute = minute;
            }
        }

        private void SetVolume(double volume)
        {
            _player.Volume = (float)volume;
            _player.Play();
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
