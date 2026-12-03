namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: College Reward Points ----
            int points = 10;                 
            points += 5;                     
            points *= 2;                     
            Console.WriteLine($"Final points: {points}");

            bool atLeast25 = points >= 25;   
            Console.WriteLine($"At least 25 points: {atLeast25}");

            int afterPost = points++;        
            Console.WriteLine($"points++ returned {afterPost}; points is now {points}");

            int afterPre = ++points;         
            Console.WriteLine($"++points returned {afterPre}; points is now {points}");

            Console.WriteLine(); // Empty line to separate tasks


            // ---- Task 2: Student Exam Result ----
            int marks = 72;                  
            int attendance = 80;

            string grade = "";
            if (marks >= 80)
            {
                grade = "A";
            }
            else if (marks >= 65)
            {
                grade = "B";
            }
            else if (marks >= 50)
            {
                grade = "C";
            }
            else
            {
                grade = "Fail";
            }

            bool isEligible = marks >= 50 && attendance >= 75;

            Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Pass eligible: {isEligible}");

            Console.WriteLine(); // Empty line to separate tasks



            // ---- Task 3: Library Menu


        }
    }
}