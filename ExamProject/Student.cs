namespace ExamProject
{
    public class Student
    {
        public string Name { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        public void OnExamStarted(object? sender, EventArgs e)
        {
            if (sender is Exam ex)
            {
                Console.WriteLine($"\n[Notification] Student {Name}: The exam '{ex.Title}' for {ex.Subject} has started!\n");
            }
        }
    }
}
