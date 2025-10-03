namespace ExamProject
{
    public class OptionList : List<Option>, ICloneable
    {
        public OptionList() : base() { }

        public object Clone()
        {
            OptionList clonedList = new OptionList();
            foreach (Option option in this)
            {
                clonedList.Add((Option)option.Clone());
            }
            return clonedList;
        }
        public override string ToString()
        {
            return string.Join(" | ", this.Select((a, idx) => $"{idx + 1}. {a.Text}{(a.IsCorrect ? "*" : "")}"));
        }
    }
}
