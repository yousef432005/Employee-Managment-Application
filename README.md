# Employee Management Application

A C# console application for managing departments, staff members, projects and budgets. Built as the final project of an OOP course.

## Features

**Departments**
- Add and list departments, with unique IDs.

**Staff**
- Add, list and delete staff members.
- Five member types, each with its own pay calculation.
- Calculate the total payroll.

**Projects**
- Create projects and assign an employee as manager (volunteers cannot be managers).
- Add budgets to a project and increase them.
- View each project with its manager and total budget.

**Validation**
- Duplicate department, member, project and budget IDs are rejected.
- Negative amounts are rejected.
- An employee who manages a project cannot be deleted.
- Invalid input shows an error message instead of crashing the app.

## Pay Rules

| Member type | Pay |
|---|---|
| Volunteer | Fixed amount |
| Hourly Employee | Hours worked × rate |
| Salaried Employee | Salary |
| Commission Employee | 5% of target |
| Executive Employee | Salary + bonus |

## OOP Concepts

| Concept | Where it is applied |
|---|---|
| Abstraction | `StaffMember` and `Employee` are abstract classes |
| Inheritance | `ExecutiveEmployee` → `SalariedEmployee` → `Employee` → `StaffMember` |
| Polymorphism | `Staff.CalculatePayroll()` calls `Pay()` on every `StaffMember` without checking its type |
| Interfaces | `IPayable` and `IPrintable` |
| Encapsulation | Private fields, read-only `EmployeeID`, validated budget updates |
| Object relationships | `Project` contains `Budget` objects and references an `Employee` manager |
| Exception handling | Domain rules throw exceptions that the main menu catches |

## UML Class Diagram

![UML Class Diagram](docs/Employee_Management_UML.png)

## Getting Started

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/yousef432005/Employee-Managment-Application.git
cd Employee-Managment-Application
dotnet run --project "Employee Managment Application"
```

Or open `Employee Managment Application.slnx` in Visual Studio and press `Ctrl+F5`.

**Usage:** start by adding a department, then add staff members, then create projects.

## Project Structure

```text
├── Employee Managment Application/   # Source code
├── docs/                             # UML diagram
└── Employee Managment Application.slnx
```

## Future Improvements

- Save data to a file or database.
- Add menu options for editing members, adding hours and adding bonuses.
- Use `decimal` for money values.
- Mask sensitive data such as the SSN.
- Move console input and output out of the domain classes.
- Add unit tests.
