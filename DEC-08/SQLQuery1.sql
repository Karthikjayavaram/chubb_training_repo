create database companyDB;
GO

use companyDB;
GO

create table departments(
  DepartmentID int primary key identity(1,1),
  DepartmentName varchar(100) not null unique,
  manager varchar(100)
  );

create table employees(
    employeeID int primary key identity(1,1),
    employeeName varchar(100) not null,
    salary decimal(10,2),
    DepartmentID int not null,
    foreign key (departmentID) references departments(DepartmentID)
    );

create table skills(
   skillID int primary key identity(1,1),
   skillName varchar(100) not null unique
   );


create table employeeSkills(
    employeeID int,
    skillID int,
    primary key(employeeID,skillID),
    foreign key(employeeID) references employees(employeeID),
    foreign key(skillID) references skills(skillID)
    );

INSERT INTO Departments (DepartmentName, Manager)
VALUES
('IT', 'Suresh'),
('HR', 'Ramesh'),
('Finance', 'Rajesh'),
('Sales', 'Mahesh');

INSERT INTO Employees
(EmployeeName, Salary, DepartmentID)
VALUES
('Rahul', 65000, 1),
('Priya', 45000, 2),
('Arjun', 85000, 1),
('Sneha', 55000, 3),
('Neha', 75000, 1),
('Vikram', 40000, 4),
('Amit', 60000, 3),
('Sara', 48000, 2);

INSERT INTO Skills (SkillName)
VALUES
('C#'),
('SQL'),
('Java'),
('Python'),
('Excel'),
('Accounting'),
('Recruitment');

INSERT INTO EmployeeSkills
(EmployeeID, SkillID)
VALUES
(1, 1),
(1, 2),
(2, 5),
(2, 7),
(3, 3),
(3, 2),
(4, 5),
(4, 6),
(5, 4),
(5, 2);

select * from departments;
select * from employees;
select * from Skills;
select * from EmployeeSkills;

 -- task 


create database shoppingDB;

use shoppingDB;

create table customers(
    customerID int primary key identity(1,1),
    customerName varchar(100) not null,
    email varchar(150) unique,
    city varchar(100)
    );
create table orders(
    orderID int primary key identity(101,1),
    customerID int not null,
    orderDate date not null,
    amount decimal(8,2),
    foreign key(customerID) references customers(customerID)
    );

insert into customers(customerName,email,city) 

values
('Kiran','kiran@example.com','Hyderabad'),
('Meera','meera@example.com','Mumbai'),
('David','david@example.com','Bangalore'),
('Farhan','farhan@example.com','Delhi'),
('Kavya','kavya@example.com','Chennai')

insert into orders(customerID,orderDate,amount)

values
(1,'2026-12-01',15000),
(2,'2026-12-02',8500),
(1,'2026-12-03',22000),
(3,'2026-12-04',4500),
(4,'2026-12-05',15000),
(2,'2026-12-06',7500)

select * from customers;

select * from orders;

update customers set city='Hyderabad' where customerID=2 ;


-- joins 

create database joinsDB;

use joinsDB;


CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary DECIMAL(10,2)
);

CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(100)
);

INSERT INTO Employees VALUES
(1, 'Rahul', 101, 60000),
(2, 'Priya', 102, 55000),
(3, 'Arjun', 101, 75000),
(4, 'Sneha', 103, 45000),
(5, 'David', NULL, 50000),
(6, 'Kiran', 999, 65000);

INSERT INTO Departments VALUES
(101, 'IT'),
(102, 'HR'),
(103, 'Finance'),
(104, 'Marketing'),
(105, 'Sales');


select e.EmployeeName,d.DepartmentID from Employees e inner join Departments d on e.DepartmentID = d.DepartmentID;

select e.EmployeeName,d.DepartmentID from Employees e left join Departments d on e.DepartmentID = d.DepartmentID;

select e.EmployeeName,d.DepartmentID,d.DepartmentName from Employees e right join Departments d on e.DepartmentID = d.DepartmentID;

select e.EmployeeName,d.DepartmentName from Employees e full outer  join Departments d on e.DepartmentID = d.DepartmentID;

--cte

with HighSalaryEmployees as(
    select employeeID,employeeName,salary from Employees where salary>60000
    )
select * from HighSalaryEmployees;

use joinsDB;
with EmployeeDetails as(
   select e.EmployeeName,e.salary,d.DepartmentName from Employees e inner join Departments d on e.DepartmentID = d.DepartmentID 
   )
select * from EmployeeDetails where DepartmentName='It';
go
-- procedures
create procedure getAllEmployees
as
Begin
    select * from employees;
End;
go

exec getAllEmployees

go

-- procedures with parameters
create procedure GetEmployeesByDepartment @DepartmentID int
as
begin
    select * from employees where DepartmentID = @DepartmentID ;
end;

go

exec GetEmployeesByDepartment 101 ;
  
go

-- procedures with parameters
create procedure GetEmployeesBySalary @minSalary decimal(8,2),@maxSalary decimal(8,2)

as

begin
    
    select * from Employees where salary between @minSalary and @maxSalary 

end;

go

exec GetEmployeesBySalary 45000,75000


go

--default parameters

create procedure GetMaxSalary @minSalary decimal(8,2) = 50000 
as

begin
    select * from Employees where Salary>@minSalary ;
end;

go

exec GetMaxSalary 75000;

go

-- procedures with output parameters
create procedure AddEmployee 
    @employeeID int ,
    @employeeName varchar(150),
    @salary decimal(8,2),
    @departmentID int
as
begin
  insert into Employees values(@employeeID,@employeeName,@salary,@departmentID)
end
go

exec AddEmployee 7,'karhtik',100000,1 ;

go
-- procedures with output parameters
create procedure FindEmployee 
   @EmployeeId int 
as
begin
    if EXISTS (
       select 1 from Employees where EmployeeID = @EmployeeId
    )
    Begin
       select * from Employees where EmployeeID = @EmployeeId;
    end
    ELSE
    begin
       print 'employees not found'
    end
end 
go 

exec FindEmployee 11;

go 

CREATE DATABASE BankingDB;
GO

USE BankingDB;
GO

CREATE TABLE Accounts (
    AccountID INT PRIMARY KEY,
    AccountHolder VARCHAR(100),
    Balance DECIMAL(12,2)
);

INSERT INTO Accounts VALUES
(101, 'Rahul', 50000),
(102, 'Priya', 30000),
(103, 'Arjun', 75000);

SELECT * FROM Accounts;

begin transaction

update Accounts set Balance = Balance - 10000 where AccountID = 101 ;

update Accounts set Balance = Balance + 10000 where AccountID = 102 ;

commit transaction 


