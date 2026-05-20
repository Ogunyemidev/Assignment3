using System;
using System.IO;
using System.Runtime.InteropServices.Swift;
using Initials;
using EmployeeClass;
namespace ThirdClass
{
    class Program
    // Question 1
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

            // Question 2

            Console.WriteLine($"please enter your password");
            string password = Console.ReadLine();
            int digitCount = 0;
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                {
                    digitCount++;
                }
            }
            if (password.Length < 8)
            {
                Console.WriteLine("Password must be at least 8 characters long.");
            }

            else if (digitCount < 3)
            {
                Console.WriteLine("Password is weak.");
            }

            else
            {
                Console.WriteLine("Password is strong.");
            }
            // Question 3
            Console.WriteLine("Please enter a word");
            string input = Console.ReadLine();

            string reversedWord = WordReverse(input);
            Console.WriteLine($"Reversed word is {reversedWord}");
            // Question 4
            {
                Employee employee3 = new Employee("Tosin Ogunyemi", "IT", 50000.3);
                var newSalary = employee3.GiveRaise(10);
                Console.WriteLine($"Tosin Ogunyemi's new salary after raise: {newSalary}");
                Console.WriteLine(employee3.GetEmployeeInfo());
            }
            {
                Employee employee2 = new Employee("John Doe", "Admin", 50000.3);
                var newSalary = employee2.GiveRaise(15);
                Console.WriteLine($"John Doe's new salary after raise: {newSalary}");
                Console.WriteLine(employee2.GetEmployeeInfo());
            }
            {
                Employee employee1 = new Employee("Abike Dabira", "HR", 50000.3);
                var newSalary = employee1.GiveRaise(20);
                Console.WriteLine($"Abike Dabira's new salary after raise: {newSalary}");
                Console.WriteLine(employee1.GetEmployeeInfo());
            }
        }
        static string WordReverse(string input)
        {

            var ReversedWord = "";
            for (int i = input.Length - 1; i >= 0; i--)
            {
                ReversedWord += input[i];
            }
            return ReversedWord;
        }
    }
}