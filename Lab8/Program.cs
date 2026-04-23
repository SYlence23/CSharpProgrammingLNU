using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Xml.Serialization;

namespace SmartArchivistApp
{
    [AttributeUsage(AttributeTargets.Method)]
    public class ProcessStepAttribute : Attribute
    {
        public int Order { get; set; }
        public ProcessStepAttribute(int order)
        {
            Order = order;
        }
    }

    public class DataHandler
    {
        private string _secretWatermark = "[DEFAULT_WATERMARK]";

        private void LogInternal(string message)
        {
            Console.WriteLine($"   [Internal Log]: {message}");
        }

        [ProcessStep(order: 1)]
        public string CleanData(string input)
        {
            return input.Trim().Replace("\r\n", " ").Replace("\n", " ");
        }

        [ProcessStep(order: 2)]
        public string ToUpperCase(string input)
        {
            return input.ToUpper();
        }

        [ProcessStep(order: 3)]
        public string AddWatermark(string input)
        {
            return $"{input} | {_secretWatermark}";
        }
    }

    public class ArchiveResult
    {
        public string OriginalText { get; set; }
        public string ProcessedText { get; set; }
        public DateTime ProcessedAt { get; set; }
    }

    class Program
    {
        static void Main()
        {

            string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "ArchiveSystem");
            string inputDir = Path.Combine(baseDir, "Input");
            string outputDir = Path.Combine(baseDir, "Output");

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            string inputFilePath = Path.Combine(inputDir, "data.txt");
            string outputJsonPath = Path.Combine(outputDir, "result.json");
            string outputXmlPath = Path.Combine(outputDir, "result.xml");

            File.WriteAllText(inputFilePath, "   This is a test text.\nIt should be formatted and saved.   ");

            Console.WriteLine("=== 10. Smart Stream Archivist ===");

            string inputData;
            using (FileStream fs = new FileStream(inputFilePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs))
            {
                inputData = reader.ReadToEnd();
            }
            Console.WriteLine($"\n[Reading] Input data: '{inputData}'");

            DataHandler handler = new DataHandler();
            Type handlerType = typeof(DataHandler);

            Console.WriteLine("\n--- Private Access Demonstration ---");

            FieldInfo secretField = handlerType.GetField("_secretWatermark", BindingFlags.NonPublic | BindingFlags.Instance);
            if (secretField != null)
            {
                string originalValue = (string)secretField.GetValue(handler);
                Console.WriteLine($"Original private field: {originalValue}");

                secretField.SetValue(handler, "[CONFIDENTIAL_DATA_2026]");
                Console.WriteLine($"Private field changed to: {(string)secretField.GetValue(handler)}");
            }

            MethodInfo privateLogMethod = handlerType.GetMethod("LogInternal", BindingFlags.NonPublic | BindingFlags.Instance);
            privateLogMethod?.Invoke(handler, new object[] { "Starting processing pipeline..." });

            Console.WriteLine("\n--- Processing via Reflection and Attributes ---");
            var processingSteps = handlerType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.GetCustomAttribute<ProcessStepAttribute>() != null)
                .Select(m => new
                {
                    Method = m,
                    Order = m.GetCustomAttribute<ProcessStepAttribute>().Order
                })
                .OrderBy(x => x.Order)
                .ToList();

            string currentData = inputData;

            foreach (var step in processingSteps)
            {
                Console.WriteLine($"Executing step {step.Order}: {step.Method.Name}");
                currentData = (string)step.Method.Invoke(handler, new object[] { currentData });
            }

            Console.WriteLine($"\n[Processing result]: {currentData}");

            ArchiveResult finalResult = new ArchiveResult
            {
                OriginalText = inputData,
                ProcessedText = currentData,
                ProcessedAt = DateTime.Now
            };

            Console.WriteLine("\n--- Serialization and Saving ---");

            string jsonOutput = JsonSerializer.Serialize(finalResult, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputJsonPath, jsonOutput);
            Console.WriteLine($"1. JSON saved to: {outputJsonPath}");

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(ArchiveResult));
            using (FileStream fs = new FileStream(outputXmlPath, FileMode.Create, FileAccess.Write))
            {
                xmlSerializer.Serialize(fs, finalResult);
            }
            Console.WriteLine($"2. XML saved to:  {outputXmlPath}");

            Console.WriteLine("\nProgram finished successfully!");
        }
    }
}