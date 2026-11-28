namespace Assignment7
{
    public class NowDateTimeGenerator : IDateTimeGenerator
    {
        public DateTime GetLogDateTime()
        {
            return DateTime.Now;
        }
    }
}
