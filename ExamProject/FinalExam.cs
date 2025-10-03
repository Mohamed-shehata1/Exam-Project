namespace ExamProject
{
    public class FinalExam : Exam
    {
        public FinalExam(string title, TimeSpan time, string logFile, Subject subject) : base(title, time, logFile, subject) { }

        public override void ShowExam()
        {
            SetMode(ExamMode.Starting);
            Console.WriteLine($"\n=== Final Exam: {Title} ({Subject}) ===\n");
            CollectAnswersFromUser();
            SetMode(ExamMode.Finished);

            Console.WriteLine("--- Exam Submitted ---");
            Console.WriteLine("Your answers were recorded. Results will be released later.");
        }
    }
}
