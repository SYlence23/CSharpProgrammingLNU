namespace CSharpProgramming
{
    internal static class SafeInput
    {
        public static double InputDouble()
        {
            while (true)
            {

                try
                {
                    double number = System.Convert.ToDouble(Console.ReadLine());
                    return number;
                }
                catch (FormatException)
                {
                    System.Console.WriteLine("Invalid type data. Try again");
                }
            }
        }

        public static int InputInt()
        {
            while (true)
            {

                try
                {
                    int number = System.Convert.ToInt32(Console.ReadLine());
                    return number;
                }
                catch (FormatException)
                {
                    System.Console.WriteLine("Invalid type data. Try again");
                }
            }
        }
        
        public static int InputMonth()
        {
            while (true)
            {
                try
                {
                    byte number = System.Convert.ToByte(Console.ReadLine());

                    if (number >= 1 && number <= 12)
                    {
                        return number;
                    }
                    else
                    {
                        throw new ArgumentException("Invalid value. Required to enter month (1 <= value <= 12)");
                    }
                }
                catch (ArgumentException ex)
                {
                    System.Console.WriteLine(ex);
                }
            }
        }
    }
}
