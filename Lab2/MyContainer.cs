
namespace Programming2._1
{
    // 1) Створити структуру NumberContainer з масивом чисел Numbers
    internal struct NumberContainer
    {
        private double[] _numbers;
        private int _capacity;
        private int _lenght;

        #region Construcors

        // 3) Конструктор структури для ініціалізації масиву
        public NumberContainer(int initialCapacity)
        {
            Lenght = 0;
            Capacity = initialCapacity;
            Numbers = new double[Capacity];
        }
        public NumberContainer()
        {
            Lenght = 0;
            Capacity = 0;
            Numbers = new double[Capacity];
        }

        public NumberContainer(NumberContainer other)
        {
            Capacity = other.Capacity;
            Lenght = other.Lenght;
            Numbers = new double[Capacity];
            for (int i = 0; i < Lenght; i++)
            {
                Numbers[i] = other.Numbers[i];
            }
        }
        #endregion

        #region Properties
        public double[] Numbers
        {
            get => _numbers;
            set => _numbers = value;
        }

        public int Capacity
        {
            get => _capacity;
            private set
            {
                if (value >= 0)
                {
                    _capacity = GetDegreeOfTwo(value);
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Invalid Capacity input. Required (value >= 0)");
                }
            }
        }

        public int Lenght
        {
            get => _lenght;
            private set
            {
                if (value >= 0)
                {
                    _lenght = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Invalid Lenght input. Required (value >= 0)");
                }
            }
        }
        #endregion

        #region Methods

        // 2.1) Метод AddNumber(int n) — додає число до контейнера
        public void AddNumber(double obj)
        {
            if(Capacity != Lenght)
            {
                Numbers[Lenght] = obj;
                Lenght++;
            }
            else
            {
                Capacity++;
                double[] temp = new double[Capacity];
                for (int i = 0; i < Lenght; i++)
                {
                    temp[i] = Numbers[i];
                }
                temp[Lenght] = obj;

                Lenght++;
                Numbers = temp;
            }
        }

        // 2.2) Метод PrintNumbers() — виводить всі числа
        public void PrintNumbers()
        {
            System.Console.Write("[");
            for (int i = 0; i < Lenght; i++)
            {
                if ((i + 1) != Lenght)
                {
                    System.Console.Write($"{Numbers[i]}, ");
                }
                else
                {
                    System.Console.Write($"{Numbers[i]}]");
                }
            }
            System.Console.WriteLine();
        }

        // Цей метод повертає найменший степінь двійки, який не є меншим за задане число
        private int GetDegreeOfTwo(int num)
        {
            int degree = 1;
            int count = 1;
            while(degree < num)
            {
                degree <<= count;
            }
            return degree;
        }
        #endregion
    }
}
