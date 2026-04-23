using static CSharpProgramming.SafeInput;

namespace Programming2._1
{
    internal class Program
    {
        static void Main()
        {

            // 6) Продемонструвати копіювання об'єкта контейнера і використання статичного та розширювального методів.

            System.Console.Write("Input initial capacity of container: ");
            int initialCapacity = InputInt();
            #region Container1 Demo

            NumberContainer container1 = new NumberContainer(initialCapacity);

            container1.AddNumber(1);
            container1.AddNumber(2);
            container1.AddNumber(3);

            System.Console.Write("NumberContainer1: ");
            container1.PrintNumbers();
            System.Console.WriteLine($"Lenght -> {container1.Lenght};\n" +
                $"Capacity -> {container1.Capacity};\n" +
                $"Sum -> {MyContainerExtension.Sum(container1)}\n" +
                $"Average -> {container1.Average()}");
            #endregion

            #region Container2 Demo
            NumberContainer container2 = new NumberContainer(container1);
            container2.AddNumber(7);
            container2.AddNumber(8);
            container2.AddNumber(9);
            container2.AddNumber(10);

            System.Console.Write("NumberContainer2: ");
            container2.PrintNumbers();
            System.Console.WriteLine($"Lenght -> {container2.Lenght};\n" +
                            $"Capacity -> {container2.Capacity};\n" +
                            $"Sum -> {MyContainerExtension.Sum(container2)}\n" +
                            $"Average -> {container2.Average()}");
            #endregion

        }
    }
}
