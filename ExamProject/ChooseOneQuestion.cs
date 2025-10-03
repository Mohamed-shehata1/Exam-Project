namespace ExamProject
{
    public class ChooseOneQuestion : Question
    {

        public ChooseOneQuestion(string body, int marks, OptionList options) : base(body, marks, options)
        {
            Header = "Select one answer:";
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
                if (index >= 1 && index <= Options.Count)
                {
                    return Options[index - 1].IsCorrect;
                }
            }
            return false;
        }
    }
}
