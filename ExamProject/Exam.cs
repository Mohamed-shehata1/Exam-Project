namespace ExamProject
{
    public enum ExamMode { Queued, Starting, Finished }

    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public string Title { get; set; }
        public TimeSpan Time { get; set; }
        public QuestionList Questions { get; private set; }
        public ExamMode Mode { get; private set; } = ExamMode.Queued;
        public Subject Subject { get; set; }

        protected Exam(string title, TimeSpan time, string questionsLogFile, Subject subject)
        {
            Title = title;
            Time = time;
            Subject = subject;
            Questions = new QuestionList(questionsLogFile);
        }

        public Dictionary<Question, List<string>> QuestionAnswerMap { get; set; } = new Dictionary<Question, List<string>>();

        public void AddQuestion(Question q) 
        {
            Questions.Add(q);
        }
            
        // Event to notify students when exam is starting
        public event EventHandler? ExamStarted;

        // Change mode: if setting to Starting, raise event
        public void SetMode(ExamMode mode)
        {
            Mode = mode;
            if (Mode == ExamMode.Starting)
                OnExamStarted(EventArgs.Empty);
        }

        protected virtual void OnExamStarted(EventArgs e)
        {
            ExamStarted?.Invoke(this, e);
        }

        public abstract void ShowExam();

        protected void CollectAnswersFromUser()
        {
            Console.WriteLine($"\nPlease answer the following {Questions.Count} questions. Use index numbers\n");
            foreach (Question q in Questions)
            {
                q.Display();
                Console.Write("Your answer: ");
                string input = Console.ReadLine() ?? "";
                var answers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                QuestionAnswerMap[q] = answers;
                Console.WriteLine();
            }
        }

        public virtual object Clone()
        {
            var clone = (Exam)MemberwiseClone();
            clone.Questions = new QuestionList(this.Questions.LogFilePath + ".clone");
            foreach (var q in this.Questions)
                clone.Questions.Add((Question)q.Clone());
            clone.QuestionAnswerMap = new Dictionary<Question, List<string>>();
            return clone;
        }

        public int CompareTo(Exam? other)
        {
            if (other == null) return 1;
            // Order by fields that define equality to ensure CompareTo == 0 implies Equals == true
            int titleCmp = string.Compare(Title, other.Title, StringComparison.Ordinal);
            if (titleCmp != 0) return titleCmp;

            int subjNameCmp = string.Compare(Subject?.Name, other.Subject?.Name, StringComparison.Ordinal);
            if (subjNameCmp != 0) return subjNameCmp;

            int subjCodeCmp = string.Compare(Subject?.Code, other.Subject?.Code, StringComparison.Ordinal);
            if (subjCodeCmp != 0) return subjCodeCmp;

            int timeCmp = Time.CompareTo(other.Time);
            if (timeCmp != 0) return timeCmp;

            // Stable tiebreaker for sorting
            return Questions.Count.CompareTo(other.Questions.Count);
        }

        public override string ToString() => $"{Title} - Subject: {Subject} - Time: {Time} - Qs: {Questions.Count} - Mode: {Mode}";

        public override bool Equals(object? obj)
        {
            if (obj is Exam e)
                return Title == e.Title
                    && Subject?.Name == e.Subject?.Name
                    && Subject?.Code == e.Subject?.Code
                    && Time == e.Time;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Title, Subject?.Name, Subject?.Code, Time);
        }
    }
}
