using System;

namespace CSharpProgramming5_1
{
    public class Bitmap
    {
        public string Name { get; set; }
        public Bitmap(string name) { Name = name; }
    }

    public delegate void Effect(Bitmap b);

    public class ImageProcessor
    {
        public event EventHandler ProcessingComplete;

        public Effect Pipeline;

        public void ProcessImage(Bitmap image)
        {
            Console.WriteLine($"[ImageProcessor] Starting to process file: {image.Name}");

            if (Pipeline != null)
            {
                Pipeline(image);
                Console.WriteLine("[ImageProcessor] All effects applied successfully!");
                ProcessingComplete?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Console.WriteLine("Nothing to be executed");
                Console.WriteLine("[ImageProcessor] No effect were applied");

            }

        }
    }

    class Program
    {
        static void ApplyBlur(Bitmap b)
        {
            Console.WriteLine($"   -> Effect: Blur applied to {b.Name}");
        }

        static void ApplyGrayscale(Bitmap b)
        {
            Console.WriteLine($"   -> Effect: Grayscale filter applied to {b.Name}");
        }

        static void AddWatermark(Bitmap b)
        {
            Console.WriteLine($"   -> Effect: Watermark added to {b.Name}");
        }

        static void OnProcessFinished(object sender, EventArgs e)
        {
            Console.WriteLine(">>> EVENT: Main program received the signal.");
        }

        static void Main()
        {
            ImageProcessor processor = new ImageProcessor();
            Bitmap myPhoto = new Bitmap("cat_photo.jpg");

            processor.ProcessingComplete += OnProcessFinished;

            processor.Pipeline += ApplyBlur;
            processor.Pipeline += ApplyGrayscale;
            processor.Pipeline += AddWatermark;

            Console.WriteLine("--- START ---");
            processor.ProcessImage(myPhoto);
            Console.WriteLine("--- FINISH ---");
        }
    }
}