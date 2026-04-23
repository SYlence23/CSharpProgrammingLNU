using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TaxiAggregatorApp
{
    public class NoAvailableDriversException : Exception
    {
        public NoAvailableDriversException(string message) : base(message) { }
    }

    public class InvalidTariffException : Exception
    {
        public InvalidTariffException(string message) : base(message) { }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public string ClientName { get; set; }
        public string TariffType { get; set; }

        public Order(int id, string clientName, string tariffType)
        {
            OrderId = id;
            ClientName = clientName;
            TariffType = tariffType;
        }
    }

    public class Driver
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double DistanceToClient { get; set; }
        public BitArray CarFeatures { get; set; }

        public Driver(int id, string name, double distance, bool hasChildSeat, bool hasAc, bool isActive)
        {
            Id = id;
            Name = name;
            DistanceToClient = distance;
            CarFeatures = new BitArray(new bool[] { hasChildSeat, hasAc, isActive });
        }
    }

    public class TaxiAggregator
    {
        private Dictionary<int, Driver> driversDB = new Dictionary<int, Driver>();
        private Dictionary<string, decimal> tariffs = new Dictionary<string, decimal>();
        private Queue<Order> ordersQueue = new Queue<Order>();
        private Stack<string> operationHistory = new Stack<string>();
        private LinkedList<Order> activeTrips = new LinkedList<Order>();
        private SortedList<double, Driver> nearestDrivers = new SortedList<double, Driver>();

        public void SetupSystem()
        {
            tariffs.Add("Standard", 50.0m);
            tariffs.Add("Comfort", 80.0m);

            driversDB.Add(1, new Driver(1, "Oleksandr", 3.2, false, false, true));
            driversDB.Add(2, new Driver(2, "Maria", 1.5, true, true, true));
            driversDB.Add(3, new Driver(3, "Ivan", 0.8, false, true, false));
        }

        public void AddOrder(Order order)
        {
            ordersQueue.Enqueue(order);
            operationHistory.Push($"Added new order #{order.OrderId} from {order.ClientName}");
            Console.WriteLine($"Order #{order.OrderId} added to the queue.");
        }

        public void ProcessNextOrder()
        {
            try
            {
                if (ordersQueue.Count == 0)
                {
                    Console.WriteLine("The queue is empty. No orders to process.");
                    return;
                }

                Order currentOrder = ordersQueue.Dequeue();
                operationHistory.Push($"Started processing order #{currentOrder.OrderId}");

                if (!tariffs.ContainsKey(currentOrder.TariffType))
                {
                    throw new InvalidTariffException($"Tariff '{currentOrder.TariffType}' does not exist in the system.");
                }

                nearestDrivers.Clear();
                foreach (var driver in driversDB.Values)
                {
                    if (driver.CarFeatures[2] == true)
                    {
                        double uniqueDistance = driver.DistanceToClient;
                        while (nearestDrivers.ContainsKey(uniqueDistance)) uniqueDistance += 0.0001;

                        nearestDrivers.Add(uniqueDistance, driver);
                    }
                }

                if (nearestDrivers.Count == 0)
                {
                    throw new NoAvailableDriversException("There are currently no active drivers available.");
                }

                Driver assignedDriver = nearestDrivers.Values[0];
                assignedDriver.CarFeatures[2] = false;

                activeTrips.AddLast(currentOrder);
                operationHistory.Push($"Order #{currentOrder.OrderId} assigned to driver {assignedDriver.Name}");

                Console.WriteLine($"Order #{currentOrder.OrderId} assigned to driver {assignedDriver.Name} (Distance: {assignedDriver.DistanceToClient} km).");
            }
            catch (InvalidTariffException ex)
            {
                Console.WriteLine($"{ex.Message}");
                operationHistory.Push("Processing error: Invalid tariff");
                throw;
            }
            catch (NoAvailableDriversException)
            {
                operationHistory.Push("Processing error: No available drivers");
                throw;
            }
            finally
            {
                Console.WriteLine("Finished order processing transaction attempt.\n");
            }
        }

        public void PrintUndoHistory()
        {
            Console.WriteLine("--- Operation History (Stack) ---");
            foreach (var action in operationHistory)
            {
                Console.WriteLine($"- {action}");
            }
            Console.WriteLine("--------------------------------\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TaxiAggregator aggregator = new TaxiAggregator();

            try
            {
                aggregator.SetupSystem();

                aggregator.AddOrder(new Order(101, "Olena", "Comfort"));
                aggregator.AddOrder(new Order(102, "Petro", "VIP"));

                Console.WriteLine("\n--- Processing Order 1 ---");
                aggregator.ProcessNextOrder();

                Console.WriteLine("--- Processing Order 2 ---");
                aggregator.ProcessNextOrder();
            }
            catch (InvalidTariffException ex)
            {
                Console.WriteLine($"Tariff system failure: {ex.Message}");
            }
            catch (NoAvailableDriversException ex)
            {
                Console.WriteLine($"Critical resource shortage: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unknown error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nExecuting finally block in Main method. Saving logs...");
                aggregator.PrintUndoHistory();
                Console.WriteLine("Program execution completed.");
            }

        }
    }
}