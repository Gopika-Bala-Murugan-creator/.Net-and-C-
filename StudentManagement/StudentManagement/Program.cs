using System;
using System.Collections.Generic;

namespace StudentManagement
{
    public class Program
    {
        static void Main()
        {
            List<Student> students = new List<Student>();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("Student Management System");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Display Students");
                Console.WriteLine("3. Search student by ID");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option: ");

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddStudent(students);
                        break;
                    case 2:
                        DisplayStudents(students);
                        break;
                    case 3:
                        SearchStudentById(students);
                        break;
                    case 4:
                        isRunning = false;
                        Console.WriteLine("Exiting the program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please select a valid option.");
                        break;
                }
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        static void AddStudent(List<Student> students)
        {
            Console.Write("Enter Student ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Student Age: ");
            int age = int.Parse(Console.ReadLine());
            students.Add(new Student(id, name, age));
            Console.WriteLine("Student added successfully!");
        }

        static void DisplayStudents(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students to display.");
                return;
            }
            foreach (var student in students)
            {
                student.Display();
            }
        }

        static void SearchStudentById(List<Student> students)
        {
            Console.Write("Enter Student ID to search: ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            foreach (Student student in students)
            {
                if (student.Id == searchId)
                {
                    student.Display();
                    return;
                }

            }

            Console.WriteLine("Student not found.");
        }
    }
}
