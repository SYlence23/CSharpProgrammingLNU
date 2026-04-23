using System.Runtime.InteropServices.Java;
using static CSharpProgramming.SafeInput;

namespace CSharpProgramming4
{
    internal class Program
    {
        static void Main()
        {

            bool exit = false;
            while (!exit)
            {
                System.Console.Write(
                    "1) Application file;\n" +
                    "2) Text document;\n" +
                    "0) Exit.\n" +
                    "Your choice: ");

                int option = InputInt();
                switch (option)
                {
                    case 1:
                        System.Console.Write("Enter path to the application: ");
                        string fullPath = System.Console.ReadLine();

                        try
                        {
                            if (Path.GetExtension(fullPath) != ".exe")
                                throw new InvalidDataException();
                            ApplicationFile file1 = new(fullPath);
                            System.Console.WriteLine(file1);
                            file1.Execute();
                        }
                        catch (Exception ex)
                        {
                            System.Console.WriteLine(ex.Message);
                        }

                        break;

                    case 2:
                        System.Console.Write("Enter path to the application: ");
                        string fullPath2 = System.Console.ReadLine();

                        try
                        {
                            if (Path.GetExtension(fullPath2) != ".txt")
                                throw new InvalidDataException();
                            TextDocument file2 = new(fullPath2);
                            System.Console.WriteLine(file2);
                        }
                        catch (Exception ex)
                        {
                            System.Console.WriteLine(ex.Message);
                        }
                        break;

                    case 0:
                        exit = true;
                        break;
                    default:
                        System.Console.WriteLine("Invalid option");
                        break;
                }
            }
        
        }
    }
}
