namespace Oops_Private_Constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Employee emp1 = new Employee(101, "John", 50000); ❌ Not Allowed

            Employee emp1 = Employee.CreateEmployee(101, "John", 50000);
            emp1.Display();
            Console.ReadKey();
        }
    }
}
