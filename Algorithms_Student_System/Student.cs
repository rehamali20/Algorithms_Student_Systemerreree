using System;

namespace Algorithms_Student_System
{
    // تعداد التقديرات
    public enum GradeType
    {
        Failed,
        Good,
        VeryGood,
        Excellent
    }

    // صنف الطالب
    public class Student
    {
        // الخصائص
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Governorate { get; set; }
        public double FirstTest { get; set; }
        public double SecondTest { get; set; }

        // الخصائ المحسوبة
        private double _average;
        public double Average
        {
            get { return _average; }
        }

        private GradeType _grade;
        public GradeType Grade
        {
            get { return _grade; }
        }

        // مؤشرات القائمة المزدوجة
        public Student Next { get; set; }
        public Student Previous { get; set; }

        // المنشئ
        public Student(int id, string fullName, string governorate,
                      double firstTest, double secondTest)
        {
            Id = id;
            FullName = fullName;
            Governorate = governorate;
            FirstTest = firstTest;
            SecondTest = secondTest;

            CalculateAverage();
            CalculateGrade();

            Next = null;
            Previous = null;
        }

        // حساب المحصلة
        private void CalculateAverage()
        {
            _average = (FirstTest + SecondTest) / 2.0;
        }

        // حساب التقدير
        private void CalculateGrade()
        {
            if (_average < 50)
                _grade = GradeType.Failed;
            else if (_average < 70)
                _grade = GradeType.Good;
            else if (_average < 85)
                _grade = GradeType.VeryGood;
            else
                _grade = GradeType.Excellent;
        }

        // عرض بيانات الطالب
        public void Display()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("Student ID: " + Id);
            Console.WriteLine("Full Name: " + FullName);
            Console.WriteLine("Governorate: " + Governorate);
            Console.WriteLine("First Test: " + FirstTest);
            Console.WriteLine("Second Test: " + SecondTest);
            Console.WriteLine("Average: " + _average.ToString("F2"));
            Console.WriteLine("Grade: " + ConvertGradeToText(_grade));
            Console.WriteLine(new string('=', 40) + "\n");
        }

        // تحويل التقدير إلى نص
        private string ConvertGradeToText(GradeType grade)
        {
            switch (grade)
            {
                case GradeType.Failed: return "Failed";
                case GradeType.Good: return "Good";
                case GradeType.VeryGood: return "Very Good";
                case GradeType.Excellent: return "Excellent";
                default: return "Unknown";
            }
        }
    }
}