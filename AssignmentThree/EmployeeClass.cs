namespace EmployeeClass
{
    public class Employee
    {
        public string Name { get; set; }

        public string Department { get; set; }

        public double Salary { get; set; }

        public Employee(string name, string department, double salary)
        {
            Name = name;
            Department = department;
            Salary = salary;
        }

        public double GiveRaise(double percentage)
        {
            Salary += Salary * (percentage / 100);
            return Salary;
        }

        public string GetEmployeeInfo()
        {
            return $"Name: {Name}, Department: {Department}, Salary: {Salary}";
        }

    }
}