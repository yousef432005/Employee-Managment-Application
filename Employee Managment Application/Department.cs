using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class Department : IPrintable
    {
        private int departId;
        private string departName;


        public Department(int departId,string departName)
        {
            this.departId = departId;
            this.departName = departName;
        }

        public int DepartId
        {
            get { return departId; }
            set { departId = value; }
        }

        public string DepartName
        {
            get { return departName; }
            set { departName = value; }
        }
        public string Print()
        {
            return $"Department ID: {departId} | Department Name: {departName}";
        }
       
    }
}
