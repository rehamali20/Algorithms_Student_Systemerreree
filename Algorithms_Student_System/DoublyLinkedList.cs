using System;

namespace Algorithms_Student_System
{
    // القائمة المزدوجة الارتباط
    public class DoublyLinkedList
    {
        private Student head;
        private Student tail;
        private int size;

        public int Size
        {
            get { return size; }
        }

        public DoublyLinkedList()
        {
            head = null;
            tail = null;
            size = 0;
        }

        // إضافة طالب في النهاية
        public void AddAtEnd(Student student)
        {
            if (head == null)
            {
                head = student;
                tail = student;
            }
            else
            {
                tail.Next = student;
                student.Previous = tail;
                tail = student;
            }
            size++;
            Console.WriteLine("Student added successfully at the end!");
        }

        // إضافة طالب في البداية
        public void AddAtBeginning(Student student)
        {
            if (head == null)
            {
                head = student;
                tail = student;
            }
            else
            {
                student.Next = head;
                head.Previous = student;
                head = student;
            }
            size++;
            Console.WriteLine("Student added successfully at the beginning!");
        }

        // عرض جميع الطلاب
        public void DisplayAll()
        {
            if (head == null)
            {
                Console.WriteLine("List is empty!");
                return;
            }

            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("All Students List");
            Console.WriteLine(new string('=', 40));

            Student current = head;
            int count = 1;

            while (current != null)
            {
                Console.WriteLine("\n[" + count + "] " + current.FullName);
                Console.WriteLine("   Average: " + current.Average.ToString("F2"));
                Console.WriteLine("   Grade: " + GetGradeText(current.Grade));
                current = current.Next;
                count++;
            }
            Console.WriteLine("\nTotal students: " + size);
        }

        // عرض تفاصيل جميع الطلاب
        public void DisplayAllDetails()
        {
            if (head == null)
            {
                Console.WriteLine("List is empty!");
                return;
            }

            Student current = head;
            while (current != null)
            {
                current.Display();
                current = current.Next;
            }
        }

        // فرز حسب الاسم
        public void SortByName()
        {
            if (head == null || head.Next == null)
            {
                Console.WriteLine("Nothing to sort!");
                return;
            }

            bool swapped;
            do
            {
                swapped = false;
                Student current = head;

                while (current.Next != null)
                {
                    if (string.Compare(current.FullName, current.Next.FullName,
                        StringComparison.Ordinal) > 0)
                    {
                        SwapData(current, current.Next);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);

            Console.WriteLine("Students sorted by name successfully!");
        }

        // فرز حسب المحصلة
        public void SortByAverage()
        {
            if (head == null || head.Next == null)
            {
                Console.WriteLine("Nothing to sort!");
                return;
            }

            bool swapped;
            do
            {
                swapped = false;
                Student current = head;

                while (current.Next != null)
                {
                    if (current.Average > current.Next.Average)
                    {
                        SwapData(current, current.Next);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);

            Console.WriteLine("Students sorted by average successfully!");
        }

        // تبديل البيانات بين طالبين
        private void SwapData(Student a, Student b)
        {
            // حفظ بيانات الطالب أ
            int tempId = a.Id;
            string tempName = a.FullName;
            string tempGov = a.Governorate;
            double tempFirst = a.FirstTest;
            double tempSecond = a.SecondTest;

            // نسخ بيانات الطالب ب إلى أ
            a.Id = b.Id;
            a.FullName = b.FullName;
            a.Governorate = b.Governorate;
            a.FirstTest = b.FirstTest;
            a.SecondTest = b.SecondTest;

            // نسخ البيانات المحفوظة إلى ب
            b.Id = tempId;
            b.FullName = tempName;
            b.Governorate = tempGov;
            b.FirstTest = tempFirst;
            b.SecondTest = tempSecond;
        }

        // البحث العودي عن محصلة محددة
        public void SearchByGradeRecursive(double targetGrade)
        {
            if (head == null)
            {
                Console.WriteLine("List is empty!");
                return;
            }

            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("Search results for average: " + targetGrade);
            Console.WriteLine(new string('=', 40));

            int count = RecursiveSearchHelper(head, targetGrade, 0);

            if (count == 0)
            {
                Console.WriteLine("No students found with average " + targetGrade);
            }
            else
            {
                Console.WriteLine("\nFound " + count + " student(s) with average " + targetGrade);
            }
        }

        // المساعد للبحث العودي
        private int RecursiveSearchHelper(Student current, double targetGrade, int count)
        {
            if (current == null)
                return count;

            if (Math.Abs(current.Average - targetGrade) < 0.001)
            {
                Console.WriteLine("\n[" + (count + 1) + "]");
                Console.WriteLine("   Name: " + current.FullName);
                Console.WriteLine("   Average: " + current.Average.ToString("F2"));
                Console.WriteLine("   Grade: " + GetGradeText(current.Grade));
                count++;
            }

            return RecursiveSearchHelper(current.Next, targetGrade, count);
        }

        // دالة لتحويل التقدير إلى نص
        private string GetGradeText(GradeType grade)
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