using System.Windows;

namespace Assignment7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ILogger _logger = new MessageBoxLogger();
        public IDateTimeGenerator _dateTimeGenerator = new NowDateTimeGenerator();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_make_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Make button was pressed", _dateTimeGenerator);
            MakeLogger makeLogger = new MakeLogger();
            bool? result = makeLogger.ShowDialog();
        }

        private void btn_model_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Model button was pressed", _dateTimeGenerator);
            ModelLogger modelLogger = new ModelLogger();
            bool? result = modelLogger.ShowDialog();
        }
        private void btn_year_Click(object sender, RoutedEventArgs e)
        {
            _logger.Log("Year button was pressed", _dateTimeGenerator);
            YearLogger yearLogger = new YearLogger();
            bool? result = yearLogger.ShowDialog();
        }
    }
}