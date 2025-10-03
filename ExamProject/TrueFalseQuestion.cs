namespace ExamProject
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string body, int marks, OptionList options) : base(body, marks, options)
        {
            Header = "Select True or False:";
        }
        public override bool CheckAnswer(List<string> userResponses)
        {
            if (userResponses == null || userResponses.Count != 1)
            {
                return false;
            }

            string response = userResponses[0].Trim();

            if (int.TryParse(response, out int index))
            {
                // Validate index is within bounds
                if (index >= 1 && index <= Options.Count)
                {
                    return Options[index - 1].IsCorrect;
                }
            }
            return false;
        }
    }
}
