namespace ExamProject
{
    public class PracticeExam : Exam
    {
        public PracticeExam(string title, TimeSpan time, string logFile, Subject subject) : base(title, time, logFile, subject) { }

        public override void ShowExam()
        {
            SetMode(ExamMode.Starting);
            Console.WriteLine($"--- Practice Exam: {Title} ({Subject}) ---");
            CollectAnswersFromUser();
            SetMode(ExamMode.Finished);
            
            // After finishing, show correct answers and scoring
            Console.WriteLine("\n--- Results (Practice) ---");
            double totalScore = 0;
            double maxScore = Questions.Sum(q => q.Marks);
            foreach (Question q in Questions)
            {
                var userAns = QuestionAnswerMap.ContainsKey(q) ? QuestionAnswerMap[q] : new List<string>();
                bool correct = q.CheckAnswer(userAns);
                Console.WriteLine(q.Body);
                Console.WriteLine($"Your answer: {(userAns.Count > 0 ? string.Join(", ", userAns) : "<no answer>")}");
                Console.WriteLine($"Correct: {string.Join(", ", q.Options.Where(a => a.IsCorrect).Select(a => a.Text))}");
                Console.WriteLine(correct ? $"Correct (+{q.Marks})" : $"Wrong (+0)");
                if (correct) totalScore += q.Marks;
                Console.WriteLine();
            }
            Console.WriteLine($"Total: {totalScore} / {maxScore}");
        }
    }
}
