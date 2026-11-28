using System.Diagnostics;

namespace Assignment7
{
    public class TraceLogger : ILogger
    {
        public void Log(string message)
        {
            Trace.WriteLine(message);
        }

        public void Log(string message, IDateTimeGenerator dateTimeGenerator)
        {
            DateTime logDateTime = dateTimeGenerator.GetLogDateTime();
            string logMessage = $"{message} at {logDateTime}";
            Trace.WriteLine(logMessage);
        }
    }
}
