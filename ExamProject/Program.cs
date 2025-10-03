namespace ExamProject
{   
    class Program
    {
        static void Main(string[] args)
        {
            Subject subj = new Subject("Software Engineering", "SE101");

            string PracticeQuestionsFile = "Logs\\practice_questions.log";
            string FinalQuestionsFile = "Logs\\final_questions.log";

            Exam practice = new PracticeExam("Practice Exam 1", TimeSpan.FromMinutes(30), PracticeQuestionsFile, subj);
            Exam final = new FinalExam("Final Exam 1", TimeSpan.FromHours(2), FinalQuestionsFile, subj);

            final.AddQuestion(new TrueFalseQuestion("C# is statically typed.", 2, [new("True", true), new("False")]));
            final.AddQuestion(new ChooseOneQuestion("Which is not a primitive type in C#?", 3, [new("int"), new("string", true), new("double")]));
            final.AddQuestion(new ChooseAllQuestion("Select strongly typed languages", 5, [new("C#", true), new("Python"), new("JavaScript"), new("Java", true)]));

            foreach (var q in final.Questions)
               practice.AddQuestion((Question)q.Clone());

            Student s1 = new Student("Ali");
            Student s2 = new Student("Mohamed");
            final.ExamStarted += s1.OnExamStarted;
            practice.ExamStarted += s1.OnExamStarted;
            practice.ExamStarted += s2.OnExamStarted;


            Console.WriteLine("Select exam to take: 1) Practice  2) Final");
            string? choice = Console.ReadLine();
            switch (choice) 
            {
                case "1":
                    practice.ShowExam();
                    break;
                case "2":
                    final.ShowExam();
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
            
            final.Questions.Dispose();
            practice.Questions.Dispose();

            // Print logged questions
            // Console.WriteLine("\nLogged questions for final exam (from file):");
            // printLog(final);
            // printLog(practice);

            Console.WriteLine("\nPress Enter to exit.");
            Console.ReadLine();
        }
        void printLog(Exam exam)
        {
            Console.WriteLine("\nLogged questions for final exam (from file):");
            foreach (var line in exam.Questions.ReadLog().Take(10))
               Console.WriteLine(line);
        }
    }
}
