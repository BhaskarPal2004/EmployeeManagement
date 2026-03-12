Employee Management Project
----------------------------

Project Name: Employee Management System
Framework: ASP.NET Core MVC
Language: C#
Database: SQL Server (LocalDB)
Frontend: Bootstrap 5, jQuery

Project Description:
This is a dynamic employee management system where you can:
1. Add new employees and their family members.
2. Edit, Delete & Save employee data.
3. Export employee list to Excel or PDF.
4. Search employees by name.

How to Run:
1. Open the solution file (.sln) in Visual Studio 2022.
2. Restore NuGet packages.
3. Update the connection string in appsettings.json if needed:
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EmployeeDB;Trusted_Connection=True;TrustServerCertificate=True;"
4. Run DatabaseScript.sql to create EmployeeDB.
5. Build and run the project (F5 or Ctrl+F5).

Notes:
- Validation prevents duplicate emails and contact numbers.
- Family members are dynamically added and saved with the employee.
- Export buttons allow Excel/PDF export of employee list.
