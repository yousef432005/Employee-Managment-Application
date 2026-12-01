using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class CommissionEmployee : Employee
    {

        private double target;
        private const double CommissionRate = 0.05;
        public double Target
        {
            get => target;
        }

        public CommissionEmployee(int employeeID, string name, string phone, string email, Department dept, string socialSecurityNumber, double target)
            : base(employeeID, name, phone, email, dept, socialSecurityNumber)
        {
            if (target < 0)
                throw new Exception("Target cannot be negative!");

            this.target = target;
        }

        public override string Print()
        {
            return base.Print() + $"| Target: {target}";
        }

        public override double Pay()
        {
            return CommissionRate * target;
        }
    }
}
