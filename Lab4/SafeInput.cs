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

        #region Date Inputs
        public static int InputMonth()
        {
            while (true)
            {
                try
                {
                    int number = InputInt();

                    if (number <= 0 || number > 12)
                    {
                        throw new ArgumentOutOfRangeException($"Invalid Month. Required [1,12]. Instead got {number}");
                    }
                    return number;
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    System.Console.WriteLine(ex);
                }
            }
        }

        public static int InputDay()
        {
            while (true)
            {
                try
                {
                    int number = InputInt();

                    if (number <= 0 || number > 31)
                    {
                        throw new ArgumentOutOfRangeException($"Invalid Day. Required [1,31]. Instead got {number}");
                    }
                    return number;
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    System.Console.WriteLine(ex);
                }
            }
        }


        public static int InputYear()
        {
            while (true)
            {
                try
                {
                    int number = InputInt();

                    if (number <= 0 || number > 9999)
                    {
                        throw new ArgumentOutOfRangeException($"Invalid Year. Required [1,9999]. Instead got {number}");
                    }
                    return number;
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    System.Console.WriteLine(ex);
                }
            }
        }

        public static int InputHour()
        {
            while (true)
            {
                try
                {
                    int number = InputInt();

                    if (number < 0 || number > 23)
                    {
                        throw new ArgumentOutOfRangeException($"Invalid Hour. Required [0,23]. Instead got {number}");
                    }
                    return number;
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    System.Console.WriteLine(ex);
                }
            }
        }

        public static int InputMinuteOrSecond()
        {
            while (true)
            {
                try
                {
                    int number = InputInt();

                    if (number < 0 || number > 59)
                    {
                        throw new ArgumentOutOfRangeException($"Invalid Minute. Required [0,59]. Instead got {number}");
                    }
                    return number;
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    System.Console.WriteLine(ex);
                }
            }
        }

        public static DateTime InputDate()
        {
            while (true)
            {
                try
                {
                    int day = InputDay();
                    int month = InputMonth();
                    int year = InputYear();
                    int hour = InputHour();
                    int minute = InputMinuteOrSecond();
                    int second = InputMinuteOrSecond();
                    DateTime date = new DateTime(year, month, day, hour, minute, second);
                    return date;
                }
                catch (ArgumentOutOfRangeException)
                {
                    System.Console.WriteLine("Invalid Date input. Try againg");
                }
            }
        }
        #endregion

    }
}
