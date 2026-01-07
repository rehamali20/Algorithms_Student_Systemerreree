using System;
using System.Collections.Generic;

namespace Algorithms_Student_System
{
    // المنطق الرئيسي للبرنامج
    public class ProgramLogic
    {
        private DoublyLinkedList studentList;
        private List<int> usedIds;

        public ProgramLogic()
        {
            studentList = new DoublyLinkedList();
            usedIds = new List<int>();
        }

        // تشغيل البرنامج
        public void Run()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("Algorithms Student Management System");
            Console.WriteLine(new string('=', 40));

            InputInitialStudents();

            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                int choice = GetIntInput("Please choose an option: ");

                switch (choice)
                {
                    case 1: AddStudentMenu(); break;
                    case 2: studentList.DisplayAll(); break;
                    case 3: studentList.DisplayAllDetails(); break;
                    case 4: SortMenu(); break;
                    case 5: SearchByGradeMenu(); break;
                    case 6:
                        Console.WriteLine("\nThank you for using the system. Goodbye!");
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option! Please try again.");
                        break;
                }
            }
        }

        // إدخال الطلاب الأوليين
        private void InputInitialStudents()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("Enter data for 5 initial students");
            Console.WriteLine(new string('=', 40));

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("\n--- Student " + i + " ---");

                int id = GetUniqueId();
                string name = GetStringInput("Enter full name: ");
                string governorate = GetStringInput("Enter governorate: ");
                double firstTest = GetDoubleInput("Enter first test score (0-100): ", 0, 100);
                double secondTest = GetDoubleInput("Enter second test score (0-100): ", 0, 100);

                Student student = new Student(id, name, governorate, firstTest, secondTest);
                studentList.AddAtEnd(student);
            }

            Console.WriteLine("\nAll students entered successfully!");
        }

        // عرض القائمة الرئيسية
        private void DisplayMenu()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("MAIN MENU");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("1. Add new student");
            Console.WriteLine("2. Display students list");
            Console.WriteLine("3. Display all student details");
            Console.WriteLine("4. Sort students");
            Console.WriteLine("5. Search students by average");
            Console.WriteLine("6. Exit");
        }

        // إضافة طالب جديد
        private void AddStudentMenu()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("ADD NEW STUDENT");
            Console.WriteLine(new string('=', 40));

            int id = GetUniqueId();
            string name = GetStringInput("Enter full name: ");
            string governorate = GetStringInput("Enter governorate: ");
            double firstTest = GetDoubleInput("Enter first test score (0-100): ", 0, 100);
            double secondTest = GetDoubleInput("Enter second test score (0-100): ", 0, 100);

            Student student = new Student(id, name, governorate, firstTest, secondTest);

            Console.WriteLine("\nWhere to add the student?");
            Console.WriteLine("1. At the beginning of the list");
            Console.WriteLine("2. At the end of the list");

            int choice = GetIntInput("Please choose an option: ");

            if (choice == 1)
                studentList.AddAtBeginning(student);
            else if (choice == 2)
                studentList.AddAtEnd(student);
            else
            {
                Console.WriteLine("Invalid option! Adding at the end.");
                studentList.AddAtEnd(student);
            }
        }

        // قائمة الفرز
        private void SortMenu()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("SORT STUDENTS");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("1. Sort by name (A to Z)");
            Console.WriteLine("2. Sort by average (lowest to highest)");
            Console.WriteLine("3. Return to main menu");

            int choice = GetIntInput("Please choose an option: ");

            switch (choice)
            {
                case 1:
                    studentList.SortByName();
                    studentList.DisplayAll();
                    break;
                case 2:
                    studentList.SortByAverage();
                    studentList.DisplayAll();
                    break;
                case 3:
                    Console.WriteLine("Returning to main menu...");
                    break;
                default:
                    Console.WriteLine("Invalid option! Please try again.");
                    break;
            }
        }

        // البحث عن محصلة محددة
        private void SearchByGradeMenu()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("SEARCH BY AVERAGE");
            Console.WriteLine(new string('=', 40));

            double targetGrade = GetDoubleInput("Enter target average to search (0-100): ", 0, 100);
            studentList.SearchByGradeRecursive(targetGrade);
        }

        // ========== دوال مساعدة ==========

        private string GetStringInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        private int GetIntInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                    return value;
                Console.WriteLine("Error! Please enter a valid integer.");
            }
        }

        private double GetDoubleInput(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out double value))
                {
                    if (value >= min && value <= max)
                        return value;
                }
                Console.WriteLine("Error! Value must be between " + min + " and " + max);
            }
        }

        private int GetUniqueId()
        {
            while (true)
            {
                int id = GetIntInput("Enter student ID: ");
                if (!usedIds.Contains(id))
                {
                    usedIds.Add(id);
                    return id;
                }
                Console.WriteLine("This ID is already used! Please enter a different ID.");
            }
        }
    }
}