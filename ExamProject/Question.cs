namespace ExamProject
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; } = string.Empty;
        public string Body { get; set; }
        public int Marks { get; set; }
        public OptionList Options { get; set; }

        protected Question(string body, int marks, OptionList options)
        {
            Body = body;
            Marks = marks;
            Options = (OptionList)options.Clone();
        }

        public abstract bool CheckAnswer(List<string> userResponses);

        public virtual void Display()
        {
            Console.WriteLine($"{Header} ({Marks} marks)");
            Console.WriteLine(Body);
            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i].Text}");
            }
        }

        public override string ToString()
        {
            return $"{GetType().Name}: Header={Header}; Body={Body}; Marks={Marks}; Options=[{Options}]";
        }

        public object Clone()
        {
            var clone = (Question)MemberwiseClone();
            clone.Options = (OptionList)Options.Clone();
            return clone;
        }

        public int CompareTo(Question? other)
        {
            if (other == null) return 1;
            int marksComparison = Marks.CompareTo(other.Marks);
            if (marksComparison != 0) return marksComparison;
            return string.Compare(Body, other.Body, StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Question q)
                return Header == q.Header && Body == q.Body && Marks == q.Marks;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Header, Body, Marks);
        }
    }
}
