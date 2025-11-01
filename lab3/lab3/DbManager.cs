using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public sealed class DbManager
    {
        private static DbManager _instance;
        private static readonly object _lock = new object();

        public static DbManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new DbManager();
                    return _instance;
                }
            }
        }

        private DbManager()
        {
            ConnectionString = "Data Source=MyDB;Initial Catalog=Test;Integrated Security=True";
            Logger.Instance.Log("DbManager створений.");
        }

        public string ConnectionString { get; private set; }

        public void Connect()
        {
            Logger.Instance.Log("Підключення до БД: " + ConnectionString);
        }

        public void Disconnect()
        {
            Logger.Instance.Log("Відключення від БД");
        }
    }
}
