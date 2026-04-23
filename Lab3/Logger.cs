namespace CSharpProgramming3
{
    internal class LogEl
    {

        #region Fields
        private string _message;
        private DateTime _time;
        #endregion

        #region Construcor
        public LogEl(string message)
        {
            _message = message;
            _time = DateTime.Now;
        }
        #endregion

        #region Preperties
        public string Message
        {
            get => _message;
            set => _message = value;
        }

        public DateTime Time
        {
            get => _time;
            set => _time = value;
        }
        #endregion

        #region Output stream
        public override string ToString()
        {
            return _message;
        }
        #endregion

    }
    internal class Logger
    {

        #region Fields
        private static MyList<LogEl> _logArr = new MyList<LogEl>();
        #endregion

        #region Properties
        public MyList<LogEl> LogArr
        {
            get => _logArr;
            private set => _logArr = value;
        }

        public LogEl this[DateTime date] 
        {
            get 
            {
                return LogArr.First(x => x.Time.TruncateMiliseconds() == date);
            }
        }
        #endregion

        #region Methods
        public void Log(object ?message = null)
        {
            if (message is Exception)
            {
                LogArr.Push(new LogEl( ((Exception)message ).ToString()));
                Terminate();
            }

            message ??= "Empty Message";

            LogArr.Push(new LogEl((string)message));
        }

        public void PrintLogs()
        {
            foreach (LogEl el in LogArr)
            {
                System.Console.WriteLine($"{el}, {el.Time}");
            }
        }
        public void Terminate()
        {
            PrintLogs();
            Environment.Exit(1);
        }
        #endregion

    }
}
