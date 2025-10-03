namespace ExamProject
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string body, int marks, OptionList options) : base(body, marks, options)
        {
            Header = "Select one or more (separated by space):";
        }

        public override bool CheckAnswer(List<string> userResponses)
        {
            if (userResponses == null || userResponses.Count == 0)
            {
                return false;
            }

            var correctIndices = new HashSet<int>();
            for (int i = 0; i < Options.Count; i++)
            {
                if (Options[i].IsCorrect)
                {
                    correctIndices.Add(i + 1); // 1 based index
                }
            }

            if (correctIndices.Count == 0)
            {
                return false;
            }

            var userIndices = new HashSet<int>();
            foreach (string response in userResponses)
            {
                string trimmedResponse = response.Trim();
                if (int.TryParse(trimmedResponse, out int index))
                {
                    if (index >= 1 && index <= Options.Count)
                    {
                        userIndices.Add(index);
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            return userIndices.SetEquals(correctIndices);
        }
    }
}
