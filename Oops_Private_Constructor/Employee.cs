using System;
using System.Collections.Generic;
using System.Text;

namespace Oops_Private_Constructor
{
    internal class Employee
    {
        public int EmpId { get; private set; }
        public string EmpName { get; private set; }
        public double EmpSalary { get; private set; }

        // Private Constructor
        private Employee(int empId, string empName, double empSalary)
        {
            EmpId = empId;
            EmpName = empName;
            EmpSalary = empSalary;
        }

        // Public Static Factory Method
        public static Employee CreateEmployee(int empId, string empName, double empSalary)
        {
            return new Employee(empId, empName, empSalary);
        }

        // Method to display employee details
        public void Display()
        {
            Console.WriteLine("Employee ID: " + EmpId);
            Console.WriteLine("Employee Name: " + EmpName);
            Console.WriteLine("Employee Salary: " + EmpSalary);
        }
    }
}
