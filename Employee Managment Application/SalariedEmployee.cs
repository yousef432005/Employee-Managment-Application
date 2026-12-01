using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class SalariedEmployee : Employee
    {
        public double Salary { get; set; }
        public SalariedEmployee(int employeeID, string name, string phone, string email, Department dept, string SSN,double salary)
            : base(employeeID, name, phone, email, dept, SSN)
        {
            if (salary < 0)
                throw new Exception("Salary cannot be negative!");

            Salary = salary;
        }

        public override string Print()
        {
            return base.Print() + $"| Salary: {Salary}";
        }

        public override double Pay()
        {
            return Salary;
        }
    }
}
