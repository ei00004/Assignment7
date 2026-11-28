using System.Windows;

namespace Assignment7
{
    /// <summary>
    /// Interaction logic for YearLogger.xaml
    /// </summary>
    public partial class YearLogger : Window
    {
        private ILogger _logger = new MainWindow()._logger;
        private IDateTimeGenerator _dateTimeGenerator = new MainWindow()._dateTimeGenerator;
        public YearLogger()
        {
            InitializeComponent();
        }

        private void btn_1999_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("1999 button was pressed", _dateTimeGenerator);
        }

        private void btn_2006_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("2006 button was pressed", _dateTimeGenerator);
        }
        private void btn_2025_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("2025 button was pressed", _dateTimeGenerator);
        }
    }
}
