using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    abstract class Employee : StaffMember
    {
        protected string SSN;
        public Employee(int employeeID, string name, string phone, string email, Department dept,string ssn)
            : base(employeeID, name, phone, email, dept)
        {
            this.SSN = ssn;
        }

        public override string Print()
        {
                return base.Print() + $"| SSN: {SSN}";
        }
    }
}
