using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace GameWPF3
{
    public partial class MainWindow : Window
    {
        private readonly List<string> _emojis = new List<string>()
        {
             "🐒", "🐨", "🐸", "🐩",
             "🐾", "🫎", "🦄", "🐔",
             "🐾", "🐘", "🦭", "🐳",
             "🐉", "🦔", "🐁", "🐫",
              "🪱", "🐑", "🐽", "🦓"
        };

        private readonly Random _random = new Random();
        private readonly DispatcherTimer _timer = new DispatcherTimer();

        private const int TotalPairs = 10;

        private TextBlock _lastTextBlockClicked;
        private bool _findingMatch = false;
        private int _tenthsOfSecondsElapsed;
        private int _matchesFound;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            SetUpGame();
        }

        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(0.1);
            _timer.Tick += Timer_Tick;
        }

        private void SetUpGame()
        {
            AssignRandomEmojis();
            _tenthsOfSecondsElapsed = 0;
            _matchesFound = 0;
            timeTextBlock.Text = "00:00";
            _timer.Start();
        }

        private void AssignRandomEmojis()
        {
            var emojis = new List<string>(_emojis);
            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timeTextBlock")
                {
                    int index = _random.Next(emojis.Count);
                    textBlock.Text = emojis[index];
                    emojis.RemoveAt(index);
                }
            }
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is TextBlock clickedTextBlock) ||
                clickedTextBlock.Visibility != Visibility.Visible ||
                clickedTextBlock == _lastTextBlockClicked)
                return;

            if (!_findingMatch)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = clickedTextBlock;
                _findingMatch = true;
                return;
            }

            if (clickedTextBlock.Text == _lastTextBlockClicked.Text)
            {
                _matchesFound++;
                clickedTextBlock.Visibility = Visibility.Hidden;
            }
            else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;
            }

            _findingMatch = false;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _tenthsOfSecondsElapsed++;
            timeTextBlock.Text = (_tenthsOfSecondsElapsed / 10F).ToString("0.0s");

            if (_matchesFound == TotalPairs)
            {
                _timer.Stop();
                timeTextBlock.Text += " - Play again?";
            }
        }

        private void TimeTextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_matchesFound == TotalPairs)
            {
                SetUpGame();
            }
        }
    }
}