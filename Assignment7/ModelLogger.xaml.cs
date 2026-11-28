using System.Windows;

namespace Assignment7
{
    /// <summary>
    /// Interaction logic for ModelLogger.xaml
    /// </summary>
    public partial class ModelLogger : Window
    {
        private ILogger _logger = new MainWindow()._logger;
        private IDateTimeGenerator _dateTimeGenerator = new MainWindow()._dateTimeGenerator;
        public ModelLogger()
        {
            InitializeComponent();
        }

        private void btn_suv_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("SUV button was pressed", _dateTimeGenerator);
        }
        private void btn_truck_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Truck button was pressed", _dateTimeGenerator);
        }
        private void btn_sedan_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Sedan button was pressed", _dateTimeGenerator);
        }
    }
}
