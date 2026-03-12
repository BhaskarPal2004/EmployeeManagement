-- Create the database
CREATE DATABASE EmployeeDB;
GO

-- Use the database
USE EmployeeDB;
GO

-- Create Employees table
CREATE TABLE Employees
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    ContactNo NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    City NVARCHAR(100) NULL,
    State NVARCHAR(100) NULL,
    Pincode NVARCHAR(10) NULL,
    Designation NVARCHAR(100) NULL
);
GO

-- Create FamilyMembers table
CREATE TABLE FamilyMembers
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId INT NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Relation NVARCHAR(50) NULL,
    Age INT NULL,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE
);
GO