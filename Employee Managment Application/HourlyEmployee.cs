using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class HourlyEmployee : Employee
    {
        private double hoursWorked;
        private double rate;
        public HourlyEmployee(int employeeID, string name, string phone, string email, Department dept, string SSN, double hoursWorked, double rate)
            : base(employeeID, name, phone, email, dept, SSN)
        {
            if (hoursWorked < 0)
                throw new Exception("Hours worked cannot be negative!");

            this.hoursWorked = hoursWorked;

            if (rate < 0)
                throw new Exception("Rate cannot be nagative!");
            this.rate = rate;
        }

        public void AddHours(int moreHours)
        {
            hoursWorked += moreHours;   
        }
        public override string Print()
        {
              return  base.Print() + $"| HoursWorked: {hoursWorked} | Rate: {rate}";
        }

        public override double Pay()
        {
            return rate * hoursWorked;
        }
    }
}
