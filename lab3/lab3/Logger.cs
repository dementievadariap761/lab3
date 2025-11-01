using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace lab3
{
    public sealed class Logger
    {
        private static Logger _instance;
        private static readonly object _lock = new object();
        private readonly string _logFilePath;

        public static Logger Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Logger();
                    }
                    return _instance;
                }
            }
        }

        private Logger()
        {
            _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_log.txt");
            Log("Logger створений.");
        }

        public void Log(string message)
        {
            try
            {
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
                lock (_lock)
                {
                    File.AppendAllText(_logFilePath, line + Environment.NewLine);
                }
            }
            catch
            {
               
            }
        }

        public string ReadAll()
        {
            try
            {
                if (!File.Exists(_logFilePath)) return string.Empty;
                lock (_lock)
                {
                    return File.ReadAllText(_logFilePath);
                }
            }
            catch
            {
                return "Помилка читання логу.";
            }
        }

        public string LogFilePath => _logFilePath;
    }
}
