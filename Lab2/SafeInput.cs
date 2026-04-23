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
    }
}
