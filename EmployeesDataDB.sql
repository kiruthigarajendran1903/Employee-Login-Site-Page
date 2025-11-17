CREATE DATABASE EmployeesDataDB;
USE EmployeesDataDB;

CREATE TABLE [Users] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Username] NVARCHAR(100) NOT NULL UNIQUE,
    [Password] NVARCHAR(200) NOT NULL
    -- For demo only: storing plain password. Use hashing in production.
);

CREATE TABLE [Employees] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [EmployeeId] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [Salary] DECIMAL(18,2) NOT NULL
);

INSERT INTO [Users] ([Username], [Password])
VALUES ('admin', 'admin123');


INSERT INTO [Employees] ([EmployeeId], [Name], [Salary]) VALUES
('E001','Alice',50000.00),
('E002','Bob',45000.00),
('E003','Carol',60000.00);

SELECT * FROM Users;

SELECT * FROM Employees;