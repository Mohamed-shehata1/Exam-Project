namespace ExamProject
{
    public class Option : ICloneable
    {
        public string Text { get; set; }
        public bool IsCorrect { get; set; }

        public Option(string text, bool isCorrect = false)
        {
            Text = text;
            IsCorrect = isCorrect;
        }

        public object Clone() 
        {
            return new Option(Text, IsCorrect);
        }

        public override string ToString() => $"{Text}{(IsCorrect ? " (Correct)" : "")}";
    }
}
