using static CSharpProgramming.SafeInput;

namespace CSharpProgramming2
{
    internal class MeterAccounting
    {

        const int DATA_CAPACITY = 3;
        const int RESOURCES_CAPACITY = 3;

        private int _month;
        private double _limit;
        private double _totalConsumption;
        private double[] _consuptionArray;
        private double[,] _reportMatrix;
        private double[][] _resourcesJagged;
        public MeterAccounting(int monthsCount)
        {
            Month = monthsCount;
            Limit = 0;
            _consuptionArray = new double[monthsCount];
            _reportMatrix = new double[monthsCount, DATA_CAPACITY];
            _resourcesJagged = new double[RESOURCES_CAPACITY][];

            Initialize();
        }

        private void Initialize()
        {
            System.Console.WriteLine("Input limit:");
            Limit = InputInt();

            for (int i = 0; i < Month; i++)
            {
                System.Console.WriteLine($"Input consumption for {i + 1} month:");
                ConsumptionArray[i] = InputDouble();
            }

            for (int i = 0; i < Month; i++)
            {
                ReportMatrix[i, (int)DataItems.Month] = i + 1;
                ReportMatrix[i, (int)DataItems.Consumption] = ConsumptionArray[i];
                ReportMatrix[i, (int)DataItems.Difference] = Limit - ConsumptionArray[i];
            }

            ResourcesJagged[(int)ResourceItems.Electricity] = ConsumptionArray;
            ResourcesJagged[(int)ResourceItems.Water] = new double[] { 11.5, 13.7, 12.6, 7.5 };
            ResourcesJagged[(int)ResourceItems.Gas] = new double[] { 100.5, 146.7 };

            TotalConsumption = ConsumptionArray.Sum();

            System.Console.WriteLine("----Cunsumpiton Report----");
            for (int i = 0; i < Month; i++)
            {
                string status = (ReportMatrix[i, (int)DataItems.Difference] > 0) ? "Ok" : "Overconsumpted";

                System.Console.WriteLine($"{ReportMatrix[i,(int)DataItems.Month]} month: Current Usage: {ReportMatrix[i,(int)DataItems.Consumption]};" +
                    $"Difference: {ReportMatrix[i, (int)DataItems.Difference]}; Status: {status}");
            }

            System.Console.WriteLine($"Overall consumption: {TotalConsumption}");

            for (int i = 0; i < RESOURCES_CAPACITY; i++)
            {
                System.Console.Write($"{((ResourceItems)i).ToString()}: ");
                for (int j = 0; j < ResourcesJagged[i].Length; j++)
                {
                    System.Console.Write($"{ResourcesJagged[i][j]} ");
                }
                System.Console.WriteLine();
            }
        }

        public int Month
        {
            get => _month;
            set 
            {
                if (value > 0)
                {
                    _month = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Invalid value. Expected (value > 0)");
                }
            }
        }

        public double Limit
        {
            get => _limit;
            set
            {
                if (value >= 0)
                {
                    _limit = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Invalid value. Expected (value > 0)");
                }
            }
        }

        public double TotalConsumption
        {
            get => _totalConsumption;
            set
            {
                if (value > 0)
                {
                    _totalConsumption = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Invalid value. Expected (value > 0)");
                }
            }
        }
        public double[] ConsumptionArray
        {
            get => _consuptionArray;
            private set { _consuptionArray = value; }
        }

        public double[,] ReportMatrix
        {
            get => _reportMatrix;
            private set {  _reportMatrix = value; }
        }

        public double[][] ResourcesJagged
        {
            get => _resourcesJagged;
            private set { _resourcesJagged = value; }
        }

        internal enum DataItems
        {
            Month,
            Consumption,
            Difference
        }

        internal enum ResourceItems
        {
            Electricity,
            Water,
            Gas
        }
    }
}
