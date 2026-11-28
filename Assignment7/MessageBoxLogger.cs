using System.Windows;

namespace Assignment7
{
    public class MessageBoxLogger : ILogger
    {
        public void Log(string message)
        {
            MessageBox.Show(message, "Application Logger");
        }

        public void Log(string message, IDateTimeGenerator dateTimeGenerator)
        {
            DateTime logDateTime = dateTimeGenerator.GetLogDateTime();
            string logMessage = $"{message} at {logDateTime}";
            MessageBox.Show(logMessage, "Application Logger");
        }
    }
}
