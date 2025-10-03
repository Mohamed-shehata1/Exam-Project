namespace ExamProject
{
    public class QuestionList : List<Question>
    {
        public string LogFilePath { get; private set; }
        private bool disposed = false;
        private StreamWriter? writer;

        public QuestionList(string logFilePath)
        {
            LogFilePath = logFilePath ?? throw new ArgumentNullException(nameof(logFilePath));
            
            // Ensure the directory exists for relative paths
            string? directory = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            // open append writer
            writer = new StreamWriter(new FileStream(LogFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
            {
                AutoFlush = true
            };
        }
        
        public new void Add(Question q)
        {
            base.Add(q); 
            LogQuestion(q); 
        }

        private void LogQuestion(Question q)
        {
            if (q == null) return;
            writer?.WriteLine($"[{DateTime.Now:O}] {q}");
        }

        public IEnumerable<string> ReadLog()
        {
            writer?.Flush();
            using (var reader = new StreamReader(new FileStream(LogFilePath, FileMode.OpenOrCreate, FileAccess.Read, FileShare.ReadWrite)))
            {
                string? line;
                while ((line = reader.ReadLine()) is not null)
                    yield return line;
            }
        }

        public void Dispose()
        {
            if (!disposed)
            {
                writer?.Dispose();
                writer = null;
                disposed = true;
            }
        }
    }
}
