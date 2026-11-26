CREATE TABLE Employees
(
	Id INT PRIMARY KEY IDENTITY(1,1),
	Name NVARCHAR(100),
	Department NVARCHAR(100),
	Salary Decimal(10,2)
);

INSERT INTO Employees(Name, Department,Salary)
Values
('Harry','IT',4000),
('Sarah','IT',4000),
('Victor','IT',4000);

SELECT * FROM Employees;