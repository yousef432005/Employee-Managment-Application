using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
     class Project
    {
        private int projectID;
        private string location;
        private Employee manager;
        private double currentCost;

        private List<Budget> budgetList;

        public int ProjectID { get => projectID; set => projectID = value; }
        public string Location { get => location; set => location = value; }
        public Employee Manager { get => manager; set => manager = value; }
        public double CurrentCost { get => currentCost; set => currentCost = value; }

        public Project(int project_id,string location,Employee manager,double currentcost)
        {

            this.projectID = project_id;
            this.location = location;
            this.manager = manager;
            if (currentcost < 0)
                throw new Exception("Currentcost cannot be nagative!");

            this.currentCost = currentcost;

            budgetList = new List<Budget>();

        }

        public void AddBudget(Budget budget)
        {
            if(budgetList.Exists(b => b.Id == budget.Id))
                throw new ArgumentException("Budget ID is already used");

            budgetList.Add(budget);
            Console.WriteLine("Budget Added Successfully!");

        }

        public void IncreaseBudgetById(int budgetId, double addedValue)
        {
            foreach(var  budget in budgetList)
            {
                if(budget.Id == budgetId)
                {
                    budget.IncreaseBudget(addedValue);
                    Console.WriteLine("Budget increased successfully!");
                    return;
                }
            }
            Console.WriteLine("Budget ID not found in this project!");
        }

        public double GetTotalBudget()
        {
            double totalBudget = 0;
            foreach(var budget in budgetList)
            {
                totalBudget += budget.Value;
            }
            return totalBudget;
        }
        public void Print()
        {
            Console.WriteLine($"Project ID: {projectID} | Location: {location} | Current Cost: {currentCost}");
            Console.WriteLine($"Manager -> {manager?.Print()}");
            Console.WriteLine($"Total Budget: {GetTotalBudget()}");
            foreach (var budget in budgetList)
            {
                Console.WriteLine($" - Budget ID: {budget.Id} | Value: {budget.Value}");
            }
        }
    }
}
