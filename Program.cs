using System;

class Student
{
    public string Name;
    public string StudentID;
    public string Programme;
    public string Level;
    public int[] Scores = new int[5];

    public int Total;
    public double Average;
    public string Grade;
    public string Status;
}

class Program
{
    static Student[] students = new Student[3];

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.Write("\nChoose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    EnterStudentResults();
                    break;

                case "2":
                    ViewStudentReport();
                    break;

                case "3":
                    Console.WriteLine("\nThank you for using the Student Results Processing System.");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    static void EnterStudentResults()
    {
        string[] courses =
        {
            "Programming with C#",
            "Database Systems",
            "Computer Networks",
            "Web Development",
            "Mathematics for Computing"
        };

        for (int i = 0; i < students.Length; i++)
        {
            Console.Clear();
            Console.WriteLine($"Enter details for Student {i + 1}");

            students[i] = new Student();

            Console.Write("Enter Full Name: ");
            students[i].Name = Console.ReadLine();

            Console.Write("Enter Student ID: ");
            students[i].StudentID = Console.ReadLine();

            Console.Write("Enter Programme: ");
            students[i].Programme = Console.ReadLine();

            Console.Write("Enter Level: ");
            students[i].Level = Console.ReadLine();

            int total = 0;

            for (int j = 0; j < courses.Length; j++)
            {
                students[i].Scores[j] = ValidateScore(courses[j]);
                total += students[i].Scores[j];
            }

            students[i].Total = total;
            students[i].Average = total / 5.0;
            students[i].Grade = CalculateGrade(students[i].Average);
            students[i].Status = students[i].Average >= 50 ? "Passed" : "Failed";
        }

        Console.WriteLine("\nStudent records saved successfully.");
        Pause();
    }

    static int ValidateScore(string course)
    {
        int score;

        while (true)
        {
            Console.Write($"Enter score for {course}: ");

            if (int.TryParse(Console.ReadLine(), out score))
            {
                if (score >= 0 && score <= 100)
                {
                    return score;
                }
            }

            Console.WriteLine("Invalid score. Score must be between 0 and 100.");
        }
    }

    static string CalculateGrade(double average)
    {
        if (average >= 80)
            return "A";
        else if (average >= 70)
            return "B";
        else if (average >= 60)
            return "C";
        else if (average >= 50)
            return "D";
        else
            return "F";
    }

    static void ViewStudentReport()
    {
        Console.Clear();

        if (students[0] == null)
        {
            Console.WriteLine("No student records available.");
            Pause();
            return;
        }

        string[] courses =
        {
            "Programming with C#",
            "Database Systems",
            "Computer Networks",
            "Web Development",
            "Mathematics for Computing"
        };

        Console.WriteLine("===== STUDENT RESULTS REPORT =====\n");

        foreach (Student student in students)
        {
            Console.WriteLine($"Student Name: {student.Name}");
            Console.WriteLine($"Student ID: {student.StudentID}");
            Console.WriteLine($"Programme: {student.Programme}");
            Console.WriteLine($"Level: {student.Level}\n");

            for (int i = 0; i < courses.Length; i++)
            {
                Console.WriteLine($"{courses[i]}: {student.Scores[i]}");
            }

            Console.WriteLine($"\nTotal Score: {student.Total}");
            Console.WriteLine($"Average Score: {student.Average:F2}");
            Console.WriteLine($"Grade: {student.Grade}");
            Console.WriteLine($"Status: {student.Status}");

            Console.WriteLine("\n----------------------------------------\n");
        }

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}
