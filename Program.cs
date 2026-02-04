using System;

namespace TestProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a name: ");
            string name = Console.ReadLine();
            Console.WriteLine(string.Format("Hello, {0}! It is {1}.", name, DateTime.Now.ToLongDateString()));
        }
    }
}
