using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class DepartmentManager
    {
        private readonly List<Department> _departments = new();
        public Department? SearchById(int id)
        {
            foreach (Department department in _departments)
            {
                if (department.DepartId == id)
                    return department;
            }
            return null;
        }

        public bool Exists(int id) => SearchById(id) != null;

        public void Add(Department department)
        {
            if (Exists(department.DepartId))
                throw new ArgumentException("Department ID is already used");

            _departments.Add(department);
        }


        public void ShowAll()
        {
            if (_departments.Count == 0)
                Console.WriteLine("No Departments found");

            foreach (Department department in _departments)
                Console.WriteLine(department.Print());
        }
    }
}
