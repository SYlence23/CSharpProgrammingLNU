using static CSharpProgramming.SafeInput;

namespace CSharpProgramming3
{
    internal class Program
    {
        static Logger logger = new Logger();

        #region Test Methods
        static public int Add(int x, int y)
        {
            logger.Log("add(int x, int y)");
            return x + y; 
        }

        static public int Sub(int x, int y)
        {
            logger.Log("sub(int x, int y)");
            return x - y;
        }

        static public double Dev(int x, int y)
        {
            try
            {
                double result = x / y;
                logger.Log("dev(int x, int y)");
                return result;
            }
            catch (Exception ex)
            {
                logger.Log(ex);
                return 0.0;
            }
        }
        #endregion
        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                System.Console.WriteLine(
                    "1) Add function;\n" +
                    "2) Sub function;\n" +
                    "3) Dev function;\n" +
                    "4) Search log by index operator;\n" +
                    "5) Print all logs;\n" +
                    "0) Exit;\n");
                System.Console.Write("Your choice: ");

                int a = System.Random.Shared.Next(100);
                int b = System.Random.Shared.Next(100);

                #region Switch statement
                int option = InputInt();
                switch (option)
                {
                    case 1:
                        System.Console.WriteLine(Add(a, b));
                        break;

                    case 2:
                        System.Console.WriteLine(Sub(a, b));
                        break;

                    case 3:
                        int x = InputInt();
                        int y = InputInt();
                        System.Console.WriteLine(Dev(x, y));
                        break;

                    case 4:
                        if (logger.LogArr.Lenght == 0)
                        {
                            System.Console.WriteLine("Log Array is empty");
                            break;
                        }

                        System.Console.WriteLine("Enter Date (DD/MM/YYYY HH:MM:SS): ");
                        DateTime date = InputDate();

                        try
                        {
                            LogEl seekingElement = logger[date];
                            System.Console.WriteLine(seekingElement);
                        }
                        catch (Exception)
                        {
                            System.Console.WriteLine("Nothing was found");
                        }
                        break;

                    case 5:
                        logger.PrintLogs();
                        break;

                    case 0:
                        exit = true;
                        break;

                    default:
                        System.Console.WriteLine("\nInvalid choice\n");
                        break;

                }
                #endregion
            
            }
        }
    }
}
