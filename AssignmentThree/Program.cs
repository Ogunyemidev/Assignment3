using System;
using System.IO;
using Initials;
namespace ThirdClass
{
    class Program
    {
        static void Main(string[] args)
        {
            Names name = new Names()
            {
                Surname = "Ogunyemi",
                Firstname = "Tosin",
                Othername = "Israel"
            };
            Console.WriteLine(name.initials());
        }
    }
}