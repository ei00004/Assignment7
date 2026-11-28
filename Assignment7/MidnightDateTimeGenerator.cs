namespace Assignment7
{
    public class MidnightDateTimeGenerator : IDateTimeGenerator
    {
        public DateTime GetLogDateTime()
        {
            return DateTime.Today;
        }
    }
}
