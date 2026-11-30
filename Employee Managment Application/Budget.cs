using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Managment_Application
{
    internal class Budget
    {

        private int id;
        private double value;



        public Budget(int id, double value)
        {
            if (value < 0)
                throw new ArgumentException("Budget value cannot be negative");

            this.Id = id;
            this.Value = value;
        }

        public int Id { get => id; set => id = value; }
        public double Value { get => value; private set => this.value = value; }

        public void IncreaseBudget(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive");

            value += amount;
        }
    }
}
