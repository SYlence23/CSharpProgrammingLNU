namespace CSharpProgramming3
{
    static internal class DateTimeExtension
    {
        static public DateTime TruncateMiliseconds(this DateTime original)
        {
            return new DateTime(original.Year, original.Month, original.Day, original.Hour, original.Minute, original.Second);
        }
    }
}
