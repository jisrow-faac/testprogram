using System;

namespace TestProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a first name: ");
            string firstName = Console.ReadLine();
            Console.Write("Enter a last name: ");
            string lastName = Console.ReadLine();
            DateTime now = DateTime.Now;
            Console.WriteLine(string.Format("Hello, {0} {1}! It is {2}.", firstName, lastName, now.ToLongDateString()));
        }
    }
}
