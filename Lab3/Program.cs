namespace Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.DisplayStudent();
            Student s2 = new Student(2, "Jane", "Smith", new DateTime(2000, 5, 15));
            s2.DisplayStudent();
            Console.WriteLine(Student.TotalStudents);
        }
    }
}
