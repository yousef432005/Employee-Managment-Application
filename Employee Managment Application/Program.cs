using Employee_Managment_Application;


DepartmentManager departmentManager = new();

Staff staffSystem = new Staff();

List<Project> projects = new List<Project>();


while (true)
{
    Console.WriteLine("\n=============== Employee Managment Application=====================");
    Console.WriteLine("1. Department");
    Console.WriteLine("2. Staff");
    Console.WriteLine("3. Project");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");
    string mainChoice = Console.ReadLine();

    if (mainChoice == "0")
        break;
    Console.Clear();
    try
    {
        switch (mainChoice)
        {
            //------------------- Department --------------------
            case "1":
                Console.WriteLine("\n--- Department Menu ---");
                Console.WriteLine("1. Add New Department");
                Console.WriteLine("2. Print All Departments");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose: ");
                string deptChoice = Console.ReadLine();
               

                if (deptChoice == "0")
                    continue;

                if (deptChoice == "1")
                {
                    Console.Write("Enter New Department ID: ");
                    int dID = int.Parse(Console.ReadLine());
                    Console.Write("Enter New Department Name: ");
                    string dName = Console.ReadLine();

                    try
                    {
                        departmentManager.Add(new Department(dID, dName));
                        Console.WriteLine("Department added successfully!");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
                else if (deptChoice == "2")
                {
                    Console.WriteLine("\n--- All Departments ---");
                    departmentManager.ShowAll();
                }
                else
                {
                    Console.WriteLine("Invalid option!");
                }
                break;

            case "2":
                //------------------- STAFF -----------------
                Console.WriteLine("\n======= Staff Menu ========");
                Console.WriteLine("1. Add New Members");
                Console.WriteLine("2. Print All Members");
                Console.WriteLine("3. Calculate Payroll");
                Console.WriteLine("4. Delete Member");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose: ");
                string staffChoice = Console.ReadLine();

                if (staffChoice == "0")
                    continue;

                switch (staffChoice)
                {
                    case "1":
                        Console.Write("Enter Member ID: ");
                        int mId = int.Parse(Console.ReadLine());
                        Console.Write("Enter Name: ");
                        string mName = Console.ReadLine();
                        Console.Write("Enter Phone: ");
                        string mPhone = Console.ReadLine();
                        Console.Write("Enter Email: ");
                        string mEmail = Console.ReadLine();

                        Console.Write("Enter Department ID: ");
                        int targetDeptId = int.Parse(Console.ReadLine());

                        Department? selectedDept = departmentManager.SearchById(targetDeptId);

                        if (selectedDept == null)
                        {
                            Console.WriteLine("Department not found! Please add the department first.");
                            break;
                        }

                        Console.WriteLine("Select Member Type:");
                        Console.WriteLine("  1. Volunteer");
                        Console.WriteLine("  2. Hourly Employee");
                        Console.WriteLine("  3. Salaried Employee");
                        Console.WriteLine("  4. Commission Employee");
                        Console.WriteLine("  5. Executive Employee");
                        Console.Write("Type: ");
                        string typeChoice = Console.ReadLine();

                        StaffMember newMember = null;

                        if (typeChoice == "1")
                        {
                            Console.Write("Enter Amount: ");
                            double Amount = double.Parse(Console.ReadLine());

                            newMember = new Volunteer(mId, mName, mPhone, mEmail, selectedDept, Amount);
                        }
                        else
                        {
                            Console.Write("Enter Social Security Number (SSN): ");
                            string ssn = Console.ReadLine();

                            if (typeChoice == "2")
                            {
                                Console.Write("Enter Hours Worked: ");
                                double hoursWorked = double.Parse(Console.ReadLine());
                                Console.Write("Enter Rate: ");
                                double rate = double.Parse(Console.ReadLine());

                                newMember = new HourlyEmployee(mId, mName, mPhone, mEmail, selectedDept, ssn, hoursWorked, rate);
                            }
                            else if (typeChoice == "3")
                            {
                                Console.Write("Enter Salary: ");
                                double salary = double.Parse(Console.ReadLine());

                                newMember = new SalariedEmployee(mId, mName, mPhone, mEmail, selectedDept, ssn, salary);
                            }
                            else if (typeChoice == "4")
                            {
                                Console.Write("Enter target: ");
                                double target = double.Parse(Console.ReadLine());

                                newMember = new CommissionEmployee(mId, mName, mPhone, mEmail, selectedDept, ssn, target);
                            }
                            else if (typeChoice == "5")
                            {
                                Console.Write("Enter Salary: ");
                                double salary = double.Parse(Console.ReadLine());
                                Console.Write("Enter Bonus: ");
                                double bonus = double.Parse(Console.ReadLine());

                                newMember = new ExecutiveEmployee(mId, mName, mPhone, mEmail, selectedDept, ssn, salary, bonus);
                            }
                        }
                        if (newMember != null)
                        {
                            staffSystem.AddMember(newMember);
                        }
                        break;

                    case "2":

                        staffSystem.ShowAll();
                        break;

                    case "3":

                        staffSystem.CalculatePayroll();
                        break;

                    case "4":
                        Console.Write("Enter Member Id: ");
                        int id = int.Parse(Console.ReadLine());

                        if(projects.Exists(p => p.Manager.EmployeeID == id))
                            Console.WriteLine("Cannot delete: this employee manages a project.");
                        else
                        staffSystem.DeleteMember(id);
                        break;

                    default:
                        Console.WriteLine("Invalid Option!");
                        break;
                }
                break;

            case "3":
                //--------------- Project ---------------
                Console.WriteLine("\n--- Project Menu ---");
                Console.WriteLine("1. Add New Project");
                Console.WriteLine("2. Print All Projects");
                Console.WriteLine("3. Add Budget to Existing Project");
                Console.WriteLine("4. Increase Budget to Existing Project");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose: ");
                string projChoice = Console.ReadLine();

                if (projChoice == "0")
                    continue;

                switch (projChoice)
                {
                    case "1":
                        Console.Write("Enter Project ID: ");
                        int pId = int.Parse(Console.ReadLine());

                        if (projects.Exists(p => p.ProjectID == pId))
                        {
                            Console.WriteLine("Project ID is already used");
                            break;
                        }
                        Console.Write("Enter Location: ");
                        string loc = Console.ReadLine();
                        Console.Write("Enter Current Cost: ");
                        double cost = double.Parse(Console.ReadLine());

                        Console.Write("Enter Manager (Employee) ID: ");
                        int mgrId = int.Parse(Console.ReadLine());

                        StaffMember? foundMember = staffSystem.SearchById(mgrId);

                        if (foundMember is Employee managerEmp)
                        {
                            projects.Add(new Project(pId, loc, managerEmp, cost));
                            Console.WriteLine("Project added successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid Manager ID! Must be an existing Employee (not a Volunteer).");
                        }
                        break;

                    case "2":
                        Console.WriteLine("\n--- All Projects ---");
                        if (projects.Count == 0) Console.WriteLine("No projects found.");
                        foreach (var project in projects)
                        {
                            project.Print();
                            Console.WriteLine();
                        }
                        break;

                    case "3":
                        Console.Write("Enter project Id: ");
                        int targetProjId = int.Parse(Console.ReadLine());
                        Project? projToAdd = projects.Find(p => p.ProjectID == targetProjId);

                        if (projToAdd != null)
                        {
                            Console.Write("Enter Budget ID: ");
                            int budgetID = int.Parse(Console.ReadLine());
                            Console.Write("Enter Budget Value: ");
                            double budgetValue = double.Parse(Console.ReadLine());

                            projToAdd.AddBudget(new Budget(budgetID, budgetValue));
                        }
                        else
                        {
                            Console.WriteLine("Project not found!");
                        }
                        break;

                    case "4":
                        Console.Write("Enter project Id: ");
                        int targetProjectId = int.Parse(Console.ReadLine());

                        Project? projectToIncreaseBudget = projects.Find(p => p.ProjectID == targetProjectId);

                        if (projectToIncreaseBudget != null)
                        {
                            Console.Write("Enter Budget ID: ");
                            int budgetId = int.Parse(Console.ReadLine());
                            Console.Write("Enter Value you want to add: ");
                            double addedValue = double.Parse(Console.ReadLine());

                            projectToIncreaseBudget.IncreaseBudgetById(budgetId, addedValue);
                        }
                        else
                        {
                            Console.WriteLine("Project not found!");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
                break;

            default:
                Console.WriteLine("Invalid choice! Please select 1, 2, 3, or 0.");
                break;
        }
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    Console.WriteLine("\nPress any key to return to the Main Menu...");
    Console.ReadKey();
    Console.Clear();
}






