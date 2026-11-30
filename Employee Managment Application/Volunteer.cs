using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class Volunteer : StaffMember
    {
        private double amount;
        public Volunteer(int employeeID, string name, string phone, string email, Department dept, double amount)
            : base(employeeID, name, phone, email, dept)
        {
            if (amount < 0)
                throw new Exception("Amount cannot be negative!");

            this.amount = amount;
        }
        public override string Print()
        {
            return base.Print() + $" | Amount: {amount} ";
        }
        public override double Pay()
        {
            return amount;
        }
    }
}
