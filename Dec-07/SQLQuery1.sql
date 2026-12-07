create database EmployeeDB;
GO

use EmployeeDB;
GO

create table Employees(
      EmployeeID INT primary key identity(1,1),
      employeename varchar(100) not null,
      department varchar(50),
      salary decimal(10,2),
      city varchar(50),
      joiningdate DATE
      );
GO
  

insert into employees(employeename,department,salary,city,joiningdate) values('Karthik jayavaram ','IT',65000,'hyderbad','2026-02-01');

INSERT INTO Employees
(EmployeeName, Department, Salary, City, JoiningDate)
VALUES
('Priya Reddy', 'HR', 45000, 'Bangalore', '2023-06-10'),
('Arjun Kumar', 'IT', 85000, 'Hyderabad', '2022-03-12'),
('Sneha Patel', 'Finance', 55000, 'Mumbai', '2024-02-20'),
('Vikram Singh', 'Sales', 40000, 'Delhi', '2025-01-10'),
('Neha Gupta', 'IT', 75000, 'Bangalore', '2023-07-15'),
('Amit Verma', 'Finance', 60000, 'Mumbai', '2022-11-25'),
('Sara Ahmed', 'HR', 48000, 'Hyderabad', '2024-08-12'),
('Rohit Das', 'Sales', 52000, 'Delhi', '2023-09-18'),
('Anjali Rao', 'IT', 95000, 'Hyderabad', '2021-05-22');


select employeeName,Department from Employees;

select * from Employees where Department='IT';

select * from Employees where salary > 60000;


select * from Employees where department='IT' and city='Hyderabad';


update employees set salary = 70000 where EmployeeID = 1 ;


update employees set salary = 50000 , city='Hyderabad' where EmployeeID = 2;


update Employees set salary = salary * 1.10 ;

delete from employees where EmployeeID = 5;

delete from employees where city = 'delhi';



select * from employees where department = 'Finance';


select * from employees where salary > 50000;

select * from employees where department = 'IT' and city = 'Bangalore' ;