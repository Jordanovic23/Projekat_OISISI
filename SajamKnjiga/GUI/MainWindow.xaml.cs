using System.Windows;

namespace GUI
{
    public partial class MainWindow : Window
    {
        // Spec 8.5: prozor inicijalno zauzima 3/4 širine i visine ekrana
        private const double UDEO_EKRANA = 0.75;

        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * UDEO_EKRANA;
            Height = SystemParameters.PrimaryScreenHeight * UDEO_EKRANA;
            // Centriranje je podešeno u XAML-u: WindowStartupLocation="CenterScreen"
        }
    }
}