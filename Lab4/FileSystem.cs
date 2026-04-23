using System.IO;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CSharpProgramming4
{
    public abstract class FileSystemItem 
    {
        private string? _fullPath;
        private string? _name;
        private double _size;

        #region Constructor
        public FileSystemItem(string? path = null) 
        {
            FullPath = path;
        }
        #endregion

        #region Properties
        public string? FullPath
        {
            get => _fullPath;
            set
            {
                if (File.Exists(value))
                {
                    FileInfo info = new FileInfo(value);

                    _fullPath = value;
                    Name = info.Name;
                    Size = Math.Round(BytesToMBytes(info.Length), 2);
                    
                }
                else
                {
                    throw new InvalidOperationException("Invalid path to File");
                }
            }
        }

        public string? Name
        {
            get => _name;
            private set => _name = value;
        }

        public double Size
        {
            get => _size;
            private set
            {
                if (value >= 0)
                    _size = value;
                else
                    throw new ArgumentOutOfRangeException("Invalid size of the File");
            }

        }
        #endregion

        #region Methods
        private double BytesToMBytes(long bytes)
        {
            return bytes / Math.Pow(1024, 2);
        }

        public void Delete()
        {
            File.Delete(FullPath);
        }

        public override string  ToString()
        {
            return $"\n|---------------|\nPath: {FullPath}\nSize: {Size} Mb\nName: {Name}\n|---------------|\n";
        }
        #endregion

    }

    public interface IExecutable
    {
        public void Execute();
    }

    public class ApplicationFile : FileSystemItem, IExecutable
    {
        #region Constructor
        public ApplicationFile(string? path = null) : base(path) { }
        #endregion

        #region Methods
        public void Execute()
        {
            ProcessStartInfo info = new ProcessStartInfo()
            {
                FileName = FullPath,
                UseShellExecute = true
            };

            Process.Start(info);
        }

        public override string ToString()
        {
            return $"\n|---------------|\nApplication File:\nName: {Name}\nSize: {Size} Mb\n|---------------|\n";
        }
        #endregion

    }

    public class TextDocument : FileSystemItem
    {

        #region Constructor
        public TextDocument(string? path = null) : base(path) { }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"\n|---------------|\nText Document:\nName: {Name}\nSize: {Size} Mb\n|---------------|\n";
        }
        #endregion

    }
}
