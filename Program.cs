using System;

namespace MyString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string a = "Hello World";
            Console.WriteLine(a.Substring(4));
            Console.WriteLine(a.Substring(6, 4));
        }
    }
}