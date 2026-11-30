using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class ExecutiveEmployee : SalariedEmployee
    {

        private double bonus;
        public ExecutiveEmployee(int employeeID, string name, string phone, string email, Department dept, string SSN, double salary, double bonus)
            : base(employeeID, name, phone, email, dept, SSN, salary)
        {
            if (bonus < 0)
                throw new Exception("Bonus cannot be nagative!");
            this.bonus = bonus;
        }

        public void AddBonus(double moreBonus)
        {
            if(moreBonus > 0)
            {
                bonus += moreBonus;
            }
        }

        public override string Print()
        {
                return base.Print() + $"| Bonus: {bonus}";
        }

        public override double Pay()
        {
            return Salary + bonus;
        }
    }
}
