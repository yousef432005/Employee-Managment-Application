using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class Staff
    {

        private List<StaffMember> staffList;
       
        public Staff()
        {
            staffList = new List<StaffMember>();
        }

        public int Count
        {
            get { return staffList.Count; }
        }

        public void CalculatePayroll()
        {
            double totalPayroll = 0;

            foreach (StaffMember member in staffList)
            {
                totalPayroll += member.Pay();
            }
            Console.WriteLine($"Total Payroll: {totalPayroll}");
        }

        public void AddMember(StaffMember member)
        {
            if (member == null)
            {
                throw new Exception("Invalid input, Input is Null");
            }

            for (int i = 0; i < staffList.Count; i++)
            {
                if (staffList[i].EmployeeID == member.EmployeeID)
                {
                    throw new Exception("A member with this ID already exists!");
                }
            }

            staffList.Add(member);
            Console.WriteLine("Member added successfully.");
        }

        public void EditMember(int memberID ,string newName, string newPhone,  string newEmail)
        {
            StaffMember memberYouWantToEdit = SearchById(memberID);

            if(memberYouWantToEdit != null)
            {
                memberYouWantToEdit.Name = newName;
                memberYouWantToEdit.Phone = newPhone;
                memberYouWantToEdit.Email = newEmail;
            }
            else
            {
                Console.WriteLine("Member not found to edit");
            }
            
        }
        public StaffMember? SearchById(int id)
        {
            foreach(StaffMember member in staffList)
            {
                if(member.EmployeeID == id)
                    return member;
            }
            return null;
        }

        public void DeleteMember(int id)
        {
            if (staffList.Count == 0)
                throw new Exception("StaffList is Empty");

            StaffMember? member = SearchById(id);

            if (member == null)
                throw new Exception("Member not Found");

            staffList.Remove(member);
            Console.WriteLine("Member deleted successfully.");
        }

        public void ShowAll()
        {
            if(staffList.Count == 0)
                Console.WriteLine("No member found!");
            
           foreach(StaffMember member in staffList)
            {
                Console.WriteLine(member.Print());
            }
        }

    }
}
