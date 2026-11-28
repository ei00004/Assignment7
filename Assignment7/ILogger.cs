namespace Assignment7
{
    public interface ILogger
    {
        void Log(string message);
        void Log(string message, IDateTimeGenerator dateTimeGenerator);
    }
}
