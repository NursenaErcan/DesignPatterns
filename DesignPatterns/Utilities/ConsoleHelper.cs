using System;

namespace DesignPatterns.Utilities
{
    public static class ConsoleHelper
    {
        public static void PrintHeader(string title)
        {
            Console.WriteLine($"\n=== {title.ToUpper()} ===");
            Console.WriteLine(new string('=', title.Length + 6));
        }
        
        public static void PrintSeparator()
        {
            Console.WriteLine(new string('-', 50));
        }
        
        public static void WaitForUser()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}