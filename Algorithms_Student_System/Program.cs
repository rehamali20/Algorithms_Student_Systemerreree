using System;

namespace Algorithms_Student_System
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting Algorithms Student System...");

            // إنشاء كائن من المنطق الرئيسي وتشغيله
            ProgramLogic program = new ProgramLogic();
            program.Run();

            Console.WriteLine("\nProgram ended. Press Enter to exit...");
            Console.ReadLine();
        }
    }
}