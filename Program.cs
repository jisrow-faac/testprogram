using System;

namespace TestProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a name: ");
            string name = Console.ReadLine();
            DateTime now = DateTime.Now;
            Console.WriteLine(string.Format("Hello, {0}! It is {1}.", name, now.ToLongDateString()));
        }
    }
}
