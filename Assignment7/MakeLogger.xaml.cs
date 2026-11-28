using System.Windows;

namespace Assignment7
{
    /// <summary>
    /// Interaction logic for MakeLogger.xaml
    /// </summary>
    public partial class MakeLogger : Window
    {
        private ILogger _logger = new MainWindow()._logger;
        private IDateTimeGenerator _dateTimeGenerator = new MainWindow()._dateTimeGenerator;

        public MakeLogger()
        {
            InitializeComponent();
        }

        private void btn_toyota_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Toyota button was pressed", _dateTimeGenerator);
        }
        private void btn_ford_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Ford button was pressed", _dateTimeGenerator);
        }
        private void btn_honda_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Honda button was pressed", _dateTimeGenerator);
        }
    }
}
