
using System.ComponentModel.DataAnnotations;
using System.Collections;

namespace CSharpProgramming3
{
    internal class MyList<T> : IEnumerable<T>
    {

        #region Fields
        private T[] _numbers;
        private int _capacity;
        private int _lenght;
        #endregion

        #region Construcors

        public MyList(int initialCapacity)
        {
            Lenght = 0;
            Capacity = initialCapacity;
            Numbers = new T[Capacity];
        }
        public MyList()
        {
            Lenght = 0;
            Capacity = 0;
            Numbers = new T[Capacity];
        }

        public MyList(MyList<T> other)
        {
            Capacity = other.Capacity;
            Lenght = other.Lenght;
            Numbers = new T[Capacity];
            for (int i = 0; i < Lenght; i++)
            {
                Numbers[i] = other.Numbers[i];
            }
        }
        #endregion

        #region Properties
        public T[] Numbers
        {
            get => _numbers;
            set => _numbers = value;
        }

        public T this[int index]
        {
            get => (index >= 0) ? _numbers[index] : throw new ArgumentOutOfRangeException($"Invalid index in overloaded operator[]. Required (index >= 0)." +
                $" Instead got {index}");
            set 
            {
                if (index >= 0)
                {
                    _numbers[index] = value;  
                }
                else
                {
                    throw new ArgumentOutOfRangeException($"Invalid index in overloaded operator[]. Required (index >= 0)." +
                $" Instead got {index}");
                }
            }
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

        public void Push(T obj)
        {
            if(Capacity != Lenght)
            {
                Numbers[Lenght] = obj;
                Lenght++;
            }
            else
            {
                Capacity++;
                T[] temp = new T[Capacity];
                for (int i = 0; i < Lenght; i++)
                {
                    temp[i] = Numbers[i];
                }
                temp[Lenght] = obj;

                Lenght++;
                Numbers = temp;
            }
        }

        public T Pop()
        {
            if (Lenght != 0)
                return Numbers[--Lenght];
            else
                throw new ArgumentNullException("Invalid pop. There is nothin to be popped");
        }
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

        #region IEnumerator
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = Lenght - 1;  i >= 0; i--)
            {
                yield return Numbers[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        #endregion

    }
}
