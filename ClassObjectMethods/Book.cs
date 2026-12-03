namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            RunTask1();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void RunTask1()
        {
            Console.WriteLine("---- Task 1 ----");

            Student s1 = new Student();
            s1.Name = "Anita";
            s1.Age = 19;
            s1.Course = "Computing";

            Student s2 = new();
            s2.Name = "Bikash";
            s2.Age = 22;
            s2.Course = "Networking";

            Console.WriteLine($"Student 1: {s1.Name}, {s1.Age}, {s1.Course}");
            Console.WriteLine($"Student 2: {s2.Name}, {s2.Age}, {s2.Course}");
            Console.WriteLine($"Static field Student.CollegeName: {Student.CollegeName}");
            Console.WriteLine();
        }
    }
}