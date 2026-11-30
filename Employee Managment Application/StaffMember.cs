using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    abstract class StaffMember : IPayable,IPrintable
    {
        protected int employeeID;
        private string name = string.Empty;
        private string phone = string.Empty;
        private string email = string.Empty;

        Department Department {  get; set; }
        public int EmployeeID
        {
            get { return employeeID; }
        }
        public string Name { get => name; set => name = value; }
        public string Phone { get => phone; set => phone = value; }
        public string Email { get => email; set => email = value; }

        public StaffMember(int employeeID, string name, string phone, string email, Department dept)
        {
            this.employeeID = employeeID;
            this.Name = name;
            this.Phone = phone;
            this.Email = email;
            this.Department = dept;
        }

        public virtual string Print()
        {
            return $"ID: {employeeID} | Name: {Name} | Phone: {Phone} | Email: {Email} | Dept: {Department.DepartName}";
        }

        public abstract double Pay();
    }
}
