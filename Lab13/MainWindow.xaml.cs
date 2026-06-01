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

namespace Lab13
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private BitmapImage _spriteSheet;

        private int _columns = 5;
        private int _rows = 2;
        private int _totalFrames = 10; 

        private int _currentFrame = 0;
        private int _frameWidth;
        private int _frameHeight;

        public MainWindow() {
            InitializeComponent();
            LoadSprite();
            StartAnimation();
        }

        private void LoadSprite() {
            _spriteSheet = new BitmapImage(new Uri("pack://application:,,,/Image/Sprite.jpg"));

            _frameWidth = _spriteSheet.PixelWidth / _columns;
            _frameHeight = _spriteSheet.PixelHeight / _rows;
        }

        private void StartAnimation() {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(100);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e) {
            int column = _currentFrame % 5;
            int row = _currentFrame / 5;
            int x = column * _frameWidth;
            int y = row * _frameHeight;
            Int32Rect cutArea = new Int32Rect(x, y, _frameWidth, _frameHeight);
            SpriteImage.Source = new CroppedBitmap(_spriteSheet, cutArea);

            _currentFrame++;
            if (_currentFrame == 10) {
                _currentFrame = 0;
            }
        }
    }
}