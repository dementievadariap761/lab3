using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace lab3
{
    public sealed class DocumentSaver
    {
        private static DocumentSaver _instance;
        private static readonly object _lock = new object();

        public static DocumentSaver Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new DocumentSaver();
                    return _instance;
                }
            }
        }

        private DocumentSaver()
        {
            Logger.Instance.Log("DocumentSaver створений.");
        }

        public void SaveDocument(string fileName, string content)
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
                File.WriteAllText(path, content);
                Logger.Instance.Log($"Документ '{fileName}' збережено за шляхом: {path}");
            }
            catch (Exception ex)
            {
                Logger.Instance.Log($"Помилка збереження документа '{fileName}': {ex.Message}");
            }
        }
    }
}
