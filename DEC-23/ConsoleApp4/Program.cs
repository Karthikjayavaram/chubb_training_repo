using ConsoleApp4;
using System;
using System.Collections;
using System.ComponentModel;
using System.Net;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography.X509Certificates;
using System.ComponentModel.Design;
public static class StringExtension
{
    public static int WordCount(this string value)
    {
        return value.Split(" ").Length;
    }
    public static string ReverseText(this string value)
    {
        return new string(value.Reverse().ToArray());
    }

    public static bool IsPalindrome(this string value)
    {
        string reversed = new string(value.Reverse().ToArray());
        return value.Equals(reversed, StringComparison.OrdinalIgnoreCase);
    }

    public static string RemoveSpaces(this string value)
    {
        return value.Replace(" ", "");
    }
}
class InsufficientStockException : Exception
{
    public InsufficientStockException(string message)
        : base(message)
    {
    }
}
public  class ExceptionExample
{
    public static void RegisterStudent(int age)
    {
        if (age < 18)
        {
            throw new ArgumentException("Minimum age is 18");
        }

        Console.WriteLine("Registration successful");
    }

}
class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DepartmentId { get; set; }
}

class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
}

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; } = "";
//    public string Department { get; set; } = "";
//    public decimal Salary { get; set; }
//}
class OrderService
{
    public delegate void OrderHandler(string orderId);

    public event OrderHandler? OrderPlaced;

    public void PlaceOrder(string orderId)
    {
        Console.WriteLine("Order placed: " + orderId);

        OrderPlaced?.Invoke(orderId);
    }
}
public delegate float DeliveyCharge(float distance);
class Program
{
    static void SendAlert()
    {
        Console.WriteLine("Alert! Temperature exceeded 40°C");
    }

    static void LogTemperature()
    {
        Console.WriteLine("Temperature exceeded the safe limit. Logging...");
    }
    //public static float Standard(float distance)
    //{
    //    return distance * 10;
    //}
    //public static float Express(float distance)
    //{
    //    return distance * 20;
    //}
    //public static float Premium(float distance)
    //{
    //    return distance * 30;
    //}

    public static void SendEmail(string orderId)
    {
        Console.WriteLine("Email sent for: " + orderId);
    }

    public static void SendSMS(string orderId)
    {
        Console.WriteLine("SMS sent for: " + orderId);
    }

    public static void NotifyWarehouse(string orderId)
    {
        Console.WriteLine("Warehouse notified: " + orderId);
    }

    public delegate int Operation(int a, int b);

    //public static int Add(int a ,int b)
    //{
    //    return a + b;
    //}

    //public static int Sub(int a, int b)
    //{
    //    return a - b;
    //}

    //public static int Mul(int a, int b)
    //{
    //    return a * b;
    //}
    //public delegate double DeliveryCharge(double distance);

    //public static double StandardDelivery(double distance)
    //{
    //    return distance * 10;
    //}

    //public static double ExpressDelivery(double distance)
    //{
    //    return distance * 20;
    //}

    //public static void ProcessDelivery(double distance, DeliveryCharge calculate)
    //{
    //    double charge = calculate(distance);

    //    Console.WriteLine("Delivery charge: " + charge);
    //}
    //public static void RegisterStudent(int age)
    //{
    //    if (age < 18)
    //    {
    //        throw new ArgumentException("Minimum age is 18");
    //    }

    //    Console.WriteLine("Registration successful");
    //}

    public static void CalculateDelivery(float distance, DeliveyCharge method)
    {
        Console.WriteLine(method(distance));
    }

    public static void PlaceOrder(int quantity)
    {
        int availableStock = 10;

        if (quantity > availableStock)
        {
            throw new InsufficientStockException(
                "Requested quantity exceeds available stock");
        }

        Console.WriteLine("Order placed successfully");
    }
    public static void Main(string[] args)
    {
        DeliveyCharge Standard = (x) => x * 10;
        DeliveyCharge Express = (x) => x * 20;

        DeliveyCharge Premium = (x) => x * 20;
        //Operation add = (a, b) => a + b; // Lambda Expression

        //Operation subtract = (a, b) => a - b;

        //Operation multiply = (a, b) => a * b;

        //Console.WriteLine("Addition: " + add(20, 10));

        //Console.WriteLine("Subtraction: " + subtract(20, 10));

        //Console.WriteLine("Multiplication: " + multiply(20, 10));

        //Operation calculate = (a, b) =>
        //{
        //    int res = a + b;
        //    Console.WriteLine("Calculating");
        //    return res;
        //};

        //Console.WriteLine(calculate(20, 10));

        //OrderService service = new OrderService();

        // Subscribe to the event
        //service.OrderPlaced += SendEmail;
        //service.OrderPlaced += SendSMS;
        //service.OrderPlaced += NotifyWarehouse;

        //service.PlaceOrder("ORD101");

        //// Unsubscribe from the event
        //service.OrderPlaced -= SendSMS;

        //Console.WriteLine();

        //service.PlaceOrder("ORD102");

        //ProcessDelivery(15, StandardDelivery);

        //    ProcessDelivery(15, ExpressDelivery);

        //Operation op = Add;
        //Console.WriteLine($"ADD : {op(3, 4)}");
        //Operation op2 = Sub;
        //Console.WriteLine($"SUB: {op2(3, 4)}");
        //Operation op3 = Mul;
        //Console.WriteLine($"MUL : {op3(3, 4)}");

        //Same as Dictionary but store diff datatypes internally it store as object
        //Hashtable employees = new Hashtable();

        //// 1. Add elements
        //employees.Add(101, "Rahul");
        //employees.Add(102, "Priya");
        //employees.Add(103, "Arjun");

        //// 2. Add different data types
        //employees.Add("Department", "IT");
        //employees.Add("Active", true);

        //// 3. Access a value with casting
        //string name = (string)employees[101]!;
        //Console.WriteLine(name);

        //// 4. Update a value
        //employees[102] = "Anjali";

        //// 5. Remove an element
        //employees.Remove(103);

        //// 6. Check if a key exists
        //Console.WriteLine(employees.ContainsKey(101));

        //// 7. Check if a value exists
        //Console.WriteLine(employees.ContainsValue("Rahul"));

        //// 8. Safely add an element
        //if (!employees.ContainsKey(104))
        //{
        //    employees.Add(104, "Sneha");
        //}

        //// 9. Display all keys
        //foreach (var key in employees.Keys)
        //{
        //    Console.WriteLine(key);
        //}

        //// 10. Display all values
        //foreach (var value in employees.Values)
        //{
        //    Console.WriteLine(value);
        //}

        //// 11. Display key-value pairs
        //foreach (DictionaryEntry emp in employees)
        //{
        //    Console.WriteLine($"{emp.Key} - {emp.Value}");
        //}

        //// 12. Count elements
        //Console.WriteLine(employees.Count);

        //// 13. Clear all elements
        //employees.Clear();

        //HashSet

        //HashSet<int> numbers = new HashSet<int>()
        //{
        //    10, 20, 30, 40
        //};

        //// Add
        //numbers.Add(50);

        //// Add duplicate - returns False
        //Console.WriteLine(numbers.Add(20));

        //// Remove
        //numbers.Remove(30);

        //// Search
        //Console.WriteLine(numbers.Contains(40));

        //// Count
        //Console.WriteLine(numbers.Count);

        //// Display
        //foreach (int n in numbers)
        //{
        //    Console.WriteLine(n);
        //}

        //// Union
        //HashSet<int> other = new HashSet<int>()
        //{
        //    40, 50, 60, 70
        //};

        ////numbers.UnionWith(other);
        ////numbers.IntersectWith(other);
        //numbers.ExceptWith(other);

        //Console.WriteLine(string.Join(", ",numbers));


        //Stack<int> numbers = new Stack<int>();

        //numbers.Push(10);
        //numbers.Push(20);
        //numbers.Push(30);
        //numbers.Push(40);



        //Console.WriteLine("Stack: " + string.Join(", ", numbers));

        //Console.WriteLine("Peek: " + numbers.Peek()); // 40 -- read the element

        //Console.WriteLine("After Peek: " + string.Join(", ", numbers));

        //Console.WriteLine("Popped: " + numbers.Pop()); // 40 -- read the element and remove

        //Console.WriteLine("After Pop: " + string.Join(", ", numbers));

        //Console.WriteLine("Contains 20: " + numbers.Contains(20));

        //Console.WriteLine("Count: " + numbers.Count);

        //numbers.Push(50);

        //Console.WriteLine("After Push: " + string.Join(", ", numbers));

        //numbers.Clear();

        //Console.WriteLine("After Clear - Count: " + numbers.Count);

        //Queue<int> numbers = new Queue<int>();

        //// Add elements
        //numbers.Enqueue(10);
        //numbers.Enqueue(20);
        //numbers.Enqueue(30);
        //numbers.Enqueue(40);

        //Console.WriteLine("Queue: " + string.Join(", ", numbers));

        //// Read first element
        //Console.WriteLine("Peek: " + numbers.Peek());

        //// Remove first element
        //Console.WriteLine("Removed: " + numbers.Dequeue());

        //Console.WriteLine("Queue: " + string.Join(", ", numbers));

        //// Search
        //Console.WriteLine("Contains 20: " + numbers.Contains(20));

        //// Count
        //Console.WriteLine("Count: " + numbers.Count);

        //// Add another element
        //numbers.Enqueue(50);

        //Console.WriteLine("Queue: " + string.Join(", ", numbers));

        //// Clear
        //numbers.Clear();

        //Console.WriteLine("Count: " + numbers.Count);


        //SortedDictionary<int, string> employees =
        //        new SortedDictionary<int, string>();

        //// 1. Add elements in random order
        //employees.Add(104, "Sneha");
        //employees.Add(102, "Priya");
        //employees.Add(105, "Kiran");
        //employees.Add(101, "Rahul");
        //employees.Add(103, "Arjun");

        //// 2. Display all elements
        //foreach (var emp in employees)
        //{
        //    Console.WriteLine($"{emp.Key} - {emp.Value}");
        //}

        //// 3. Access by key
        //Console.WriteLine("Employee: " + employees[102]);

        //// 4. Update a value
        //employees[102] = "Anjali";

        //// 5. Remove an element
        //employees.Remove(103);

        //// 6. Search by key
        //Console.WriteLine("Key exists: " + employees.ContainsKey(101));

        //// 7. Search by value
        //Console.WriteLine("Value exists: " + employees.ContainsValue("Rahul"));

        //// 8. Safely retrieve an element
        //if (employees.TryGetValue(104, out string? name))
        //{
        //    Console.WriteLine("Found: " + name);
        //}

        //// 9. Count elements
        //Console.WriteLine("Count: " + employees.Count);

        //// 10. Display updated collection
        //Console.WriteLine("Updated collection:");

        //foreach (var emp in employees)
        //{
        //    Console.WriteLine($"{emp.Key} - {emp.Value}");
        //}

        //// 11. Clear collection
        //employees.Clear();


        //Exercise1


        //Product p1 = new Product(101, "Laptop", 55000, 10);
        //Product p2 = new Product(102, "Mouse", 800, 25);
        //Product p3 = new Product(103, "Keyboard", 1500 ,15);
        //Product p4 = new Product(104, "Monitor", 12000 ,3);
        //Product p5 = new Product(105, "Webcam", 3000 ,2);

        //List<Product> ls = new List<Product>() { 
        //   p1,p2,p3 , p4 , p5
        //};

        //bool isFound = false;
        //int id0 = 106;
        //foreach (Product pro in ls)
        //{
        //    if (pro.Id == id0)
        //    {
        //       isFound = true;
        //        break;
        //    }
        //}

        //if (!isFound)
        //{
        //    ls.Add(new Product(106, "Head Phones", 5000, 4));
        //    Console.WriteLine("Added");
        //}
        //else
        //{
        //    Console.WriteLine("Product with same id already found");
        //}




        //int id = 104;
        //foreach(Product pro in ls)
        //{
        //    if (pro.Id == id)
        //    {
        //        Console.WriteLine($"Product with {id} found");
        //    }
        //}

        //int id1 = 103;
        //foreach (Product pro in ls)
        //{
        //    if (pro.Id == id1)
        //    {
        //        pro.Quantity = 30;
        //        Console.WriteLine("updated");
        //    }
        //}


        //int id2 = 103;
        //foreach (Product pro in ls)
        //{
        //    if (pro.Id == id2)
        //    {
        //        ls.Remove(pro);
        //        break;
        //    }
        //}

        //foreach (Product pro in ls)
        //{
        //    if (pro.Quantity < 5)
        //    {
        //        Console.WriteLine($"{pro.Id} - {pro.Name} - {pro.Price} - {pro.Quantity}");
        //    }
        //}

        //float TotalInventory = 0;
        //foreach (Product pro in ls)
        //{
        //    TotalInventory += (pro.Quantity * pro.Price);
        //}
        //Console.WriteLine(TotalInventory);

        //float max = ls[0].Price;
        //string name = ls[0].Name;

        //for(int i=1; i<ls.Count; i++)
        //{
        //    if (ls[i].Price > max)
        //    {
        //        max = ls[i].Price;
        //        name = ls[i].Name;
        //    }
        //}

        //Console.WriteLine($"Expensive Product {name} - {max}");


        //Exercies-2

        //Employee e1 = new Employee(1,"Rahul","sde-1");
        //Employee e2 = new Employee(2, "Priya", "sde-1");
        //Employee e3 = new Employee(3, "Arjun", "sde-1");
        //Employee e4 = new Employee(4, "Sneha", "Hr");
        //Employee e5 = new Employee(5, "Kiran", "Hr");

        //Employee e6 = new Employee(6, "Amit", "operations");
        //Employee e7 = new Employee(7, "Neha", "operations");

        //Dictionary<string, List<Employee>> dict = new Dictionary<string, List<Employee>>() {
        //    {"It", new List<Employee>() {e1,e2,e3} },
        //    {"Hr", new List<Employee>() {e4,e5} },
        //    {"Operations", new List<Employee>() {e6,e7} }
        //};

        ////add a new department
        //dict.Add("Sales", []);

        ////add an employee to existing department
        //dict["Sales"].Add(new Employee(8,"Ramesh","Sales Manager"));

        //int tarId = 8;
        //bool isFound = false;

        //foreach( var dept  in dict.Keys)
        //{
        //    foreach(Employee e in dict[dept])
        //    {
        //        if(e.Id == tarId)
        //        {
        //            Console.WriteLine($"the employee with {tarId} found");
        //            isFound = true;
        //            break;
        //        }
        //    }
        //}

        //if (!isFound)
        //{
        //    Console.WriteLine($"the employee with {tarId} not found");
        //}


        //Employee temp = dict["It"][0];
        //dict["Hr"].Add(temp);
        //dict["It"].Remove(temp);


        //foreach(var dept in dict.Keys)
        //{
        //    Console.WriteLine($" {dept} - {dict[dept].Count}");
        //}

        //int maxCount = 0;
        //string deptName = "";

        //foreach( var dept in dict.Keys)
        //{
        //    if (dict[dept].Count > maxCount)
        //    {
        //        maxCount = dict[dept].Count;
        //        deptName = dept;
        //    }
        //}

        //Console.WriteLine($" The department with max no of employee is {deptName}");

        //int totalEmployees = 0;
        //foreach (var dept in dict.Keys)
        //{
        //    foreach (Employee e in dict[dept])
        //    {
        //        totalEmployees++;
        //    }
        //}
        //Console.WriteLine($" The total no of employees are  {totalEmployees}");

        //Exercies3

        //Ticket t1 = new Ticket(101, "Password reset ", "Pending");
        //Ticket t2 = new Ticket(102, "Network issue", "Pending");
        //Ticket t3 = new Ticket(103, "Software installation", "Pending");
        //Ticket t4 = new Ticket(104, "Printer issue", "Pending");
        //Ticket t5 = new Ticket(105, "Email configuration", "Pending");

        //Queue<Ticket> q = new Queue<Ticket>();

        //q.Enqueue(t1); q.Enqueue(t2);
        //q.Enqueue(t3); q.Enqueue(t4);
        //q.Enqueue(t5);

        //q.Enqueue(new Ticket(106, "Cors Issue", "Pending"));

        //Stack<Ticket> st = new Stack<Ticket>();

        //int count = q.Count;

        //for(int i = 0; i < count; i++)
        //{
        //    if (i % 2 == 0)
        //    {
        //        Ticket temp = q.Dequeue();
        //        temp.Status = "Resolved";
        //        st.Push(temp);
        //    }
        //    else
        //    {
        //        Ticket temp = q.Dequeue();
        //        q.Enqueue(temp);
        //    }
        //}

        //foreach(Ticket t in q)
        //{
        //    Console.WriteLine($"{t.TicketId} - {t.Description} - {t.Status} ");
        //}

        //Ticket rec = st.Peek();
        //Console.WriteLine($"Recently Solved ticket : {rec.TicketId} - {rec.Description} - {rec.Status} ");

        //Ticket recently = st.Pop();
        //recently.Status = "Pending";
        //q.Enqueue(recently);

        //Console.WriteLine($"Pending Counts - {q.Count}");
        //Console.WriteLine($"Resolved Counts - {st.Count}");


        //Exercise4

        //        Dictionary<string, HashSet<string>> courses = new Dictionary<string, HashSet<string>>()
        //{
        //    {"C#", new HashSet<string>() {"Rahul", "Priya", "Amit"}},
        //    {"Angular", new HashSet<string>() {"Priya", "Sneha", "Rahul"}},
        //    {"SQL", new HashSet<string>() {"Amit", "Kiran", "Sneha"}}
        //};

        //        courses["C#"].Add("Kiran");

        //        courses["Angular"].Add("Rahul");

        //        courses["SQL"].Remove("Kiran");

        //        courses["C#"].Remove("Rahul");

        //        HashSet<string> allParticipants = new HashSet<string>();

        //        foreach (var course in courses.Keys)
        //        {
        //            foreach (string participant in courses[course])
        //            {
        //                allParticipants.Add(participant);
        //            }
        //        }

        //        Console.WriteLine("All Unique Participants:");

        //        foreach (string participant in allParticipants)
        //        {
        //            Console.WriteLine(participant);
        //        }

        //        HashSet<string> both = new HashSet<string>(courses["C#"]);
        //        both.IntersectWith(courses["Angular"]);

        //        Console.WriteLine("Participants attending both C# and Angular:");

        //        foreach (string participant in both)
        //        {
        //            Console.WriteLine(participant);
        //        }

        //        HashSet<string> allThree = new HashSet<string>(courses["C#"]);
        //        allThree.IntersectWith(courses["Angular"]);
        //        allThree.IntersectWith(courses["SQL"]);

        //        Console.WriteLine("Participants attending all three courses:");

        //        foreach (string participant in allThree)
        //        {
        //            Console.WriteLine(participant);
        //        }

        //        Console.WriteLine("Course-wise participant count:");

        //        foreach (var course in courses.Keys)
        //        {
        //            Console.WriteLine($"{course} - {courses[course].Count}");
        //        }

        //        Console.WriteLine($"Total unique participants: {allParticipants.Count}");


        //List<int> numbers = new List<int>()
        //{
        //    10, 15, 20, 25, 30, 35, 40
        //};

        //// Find the first number greater than 25
        //int result = numbers.Find(n => n > 25);

        //Console.WriteLine("First match: " + result);

        //// Find all even numbers
        //List<int> even = numbers.FindAll(n => n % 2 == 0);

        //Console.WriteLine("Even numbers: " + string.Join(", ", even));

        //// Check whether any number is greater than 35
        //bool exists = numbers.Exists(n => n > 35);

        //Console.WriteLine("Exists: " + exists);

        //// Remove all numbers below 25
        //numbers.RemoveAll(n => n < 25);

        //Console.WriteLine("Remaining: " + string.Join(", ", numbers));

        //List<int> numbers = new List<int>()
        //{
        //    40, 10, 30, 20, 50, 20, 60
        //};

        //LINQ

        //// 1. Where - Filter elements -- Language Integrated Query -- LINQ
        //var filtered = numbers.Where(n => n > 30);
        //Console.WriteLine("Filtered: " + string.Join(", ", filtered));

        //// 2. Select - Transform elementsA
        //var squares = numbers.Select(n => n * n);
        //Console.WriteLine("Squares: " + string.Join(", ", squares));

        //// 3. OrderBy - Ascending order
        //var ascending = numbers.OrderBy(n => n);
        //Console.WriteLine("Ascending: " + string.Join(", ", ascending));

        //// 4. OrderByDescending - Descending order
        //var descending = numbers.OrderByDescending(n => n);
        //Console.WriteLine("Descending: " + string.Join(", ", descending));

        //// 5. Distinct - Remove duplicates from result
        //var unique = numbers.Distinct();
        //Console.WriteLine("Unique: " + string.Join(", ", unique));

        //// 6. Aggregate operations
        //Console.WriteLine("Count: " + numbers.Count());
        //Console.WriteLine("Sum: " + numbers.Sum());
        //Console.WriteLine("Average: " + numbers.Average());
        //Console.WriteLine("Maximum: " + numbers.Max());
        //Console.WriteLine("Minimum: " + numbers.Min());

        //// 7. First matching element
        //Console.WriteLine("First match: " + numbers.First(n => n > 25));

        //// 8. Last element
        //Console.WriteLine("Last: " + numbers.Last());

        //// 9. Any - Check if at least one element matches
        //Console.WriteLine("Any above 50: " + numbers.Any(n => n > 50));

        //// 10. All - Check if every element matches
        //Console.WriteLine("All above 0: " + numbers.All(n => n > 0));

        //// 11. Take - Retrieve first 3 elements
        //var firstThree = numbers.Take(3);
        //Console.WriteLine("Take: " + string.Join(", ", firstThree));

        //// 12. Skip - Skip first 3 elements
        //var remaining = numbers.Skip(3);
        //Console.WriteLine("Skip: " + string.Join(", ", remaining));

        //// 13. Combine multiple operations
        //var result = numbers
        //    .Where(n => n > 20)
        //    .OrderByDescending(n => n)
        //    .Take(3);

        //Console.WriteLine("Combined: " + string.Join(", ", result));

        //List<Employee> employees = new List<Employee>()
        //{
        //    new Employee { Id = 101, Name = "Rahul", Department = "IT", Salary = 60000 },
        //    new Employee { Id = 102, Name = "Priya", Department = "HR", Salary = 45000 },
        //    new Employee { Id = 103, Name = "Amit", Department = "IT", Salary = 80000 },
        //    new Employee { Id = 104, Name = "Sneha", Department = "HR", Salary = 50000 },
        //    new Employee { Id = 105, Name = "Kiran", Department = "Finance", Salary = 70000 }
        //};

        //// 1. Filtering
        //Console.WriteLine("IT Employees:");

        //var itEmployees = employees.Where(e => e.Department == "IT");

        //foreach (var emp in itEmployees)
        //{
        //    Console.WriteLine(emp.Name);
        //}

        //// 2. Projection - Retrieve only names
        //var names = employees.Select(e => e.Name);

        //Console.WriteLine("Names: " + string.Join(", ", names));

        //// 3. Sorting
        //Console.WriteLine("Sorted by Salary:");

        //var sorted = employees.OrderByDescending(e => e.Salary);

        //foreach (var emp in sorted)
        //{
        //    Console.WriteLine($"{emp.Name} - {emp.Salary}");
        //}

        //// 4. Aggregation
        //Console.WriteLine("Total Salary: " + employees.Sum(e => e.Salary));

        //Console.WriteLine("Average Salary: " + employees.Average(e => e.Salary));

        //Console.WriteLine("Maximum Salary: " + employees.Max(e => e.Salary));

        //// 5. Find a particular employee
        //var employee = employees.FirstOrDefault(e => e.Id == 103);

        //Console.WriteLine("Employee Found: " + employee?.Name);

        //// 6. Group by Department
        //var groups = employees.GroupBy(e => e.Department);

        //foreach (var group in groups)
        //{
        //    Console.WriteLine("Department: " + group.Key);

        //    foreach (var emp in group)
        //    {
        //        Console.WriteLine(emp.Name);
        //    }
        //}

        //// 7. Department-wise salary aggregation
        //foreach (var group in groups)
        //{
        //    Console.WriteLine($"{group.Key} - {group.Sum(e => e.Salary)}");
        //}

        //// 8. Top 2 highest-paid employees
        //var top = employees
        //    .OrderByDescending(e => e.Salary)
        //    .Take(2);

        //foreach (var emp in top)
        //{
        //    Console.WriteLine($"{emp.Name} - {emp.Salary}");
        //}

        //List<Employee> employees = new List<Employee>()
        //{
        //    new Employee { Id = 101, Name = "Rahul", DepartmentId = 1 },
        //    new Employee { Id = 102, Name = "Priya", DepartmentId = 2 },
        //    new Employee { Id = 103, Name = "Amit", DepartmentId = 1 },
        //    new Employee { Id = 104, Name = "Sneha", DepartmentId = 3 },
        //    new Employee { Id = 105, Name = "Kiran", DepartmentId = 5 }
        //};

        //List<Department> departments = new List<Department>()
        //{
        //    new Department { DepartmentId = 1, DepartmentName = "IT" },
        //    new Department { DepartmentId = 2, DepartmentName = "HR" },
        //    new Department { DepartmentId = 3, DepartmentName = "Finance" },
        //    new Department { DepartmentId = 4, DepartmentName = "Marketing" }
        //};

        //var result = employees.Join(
        //    departments,
        //    e => e.DepartmentId,
        //    d => d.DepartmentId,
        //    (e, d) => new
        //    {
        //        e.Name,
        //        d.DepartmentName
        //    }
        //);

        //var result = from e in employees
        //             join d in departments on e.DepartmentId equals d.DepartmentId
        //             select new
        //             {
        //                 e.Name,
        //                 d.DepartmentName
        //             };

        //foreach (var item in result)
        //{
        //    Console.WriteLine($"{item.Name} - {item.DepartmentName}");
        //}

        //string name = "Hi iam karthik jayavaram";
        //Console.WriteLine(name.WordCount());

        //int number = 4;
        //Console.WriteLine(number.IsEven());
        //Console.WriteLine("Square: " + number.Square());

        //Console.WriteLine("Positive: " + number.IsPositive());


        //Pattern Matching

        //OrderService o = new OrderService();

        //object[] values = { 23, "kar", 32.5, true , o  };

        //foreach(var item in values)
        //{
        //    switch (item)
        //    {
        //        case  int number:
        //            Console.WriteLine($"number {number}");
        //            break;
        //        case string str:
        //            Console.WriteLine($"string {str}");
        //            break;
        //        case double amount:
        //            Console.WriteLine($"double {amount}");
        //            break;
        //        case bool status:
        //            Console.WriteLine($"boolean {status}");
        //            break;
        //        default:
        //            Console.WriteLine($"Unknown datatype {item}");
        //            break;

        //    }
        //}

        //    try
        //    {
        //        int a = 100;
        //        int b = 0;

        //        int result = a / b;
        //        // 1000 records -- they are in memory
        //        // some LINQ Statements
        //        // Exception

        //        Console.WriteLine(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error: " + ex.Message);
        //    }
        //    finally
        //    {
        //        // Freeing up your memory
        //        Console.WriteLine("Execution completed");
        //    }

        //    Console.WriteLine("Application continues...");

        //try
        //{
        //    Console.Write("Enter a number: ");

        //    int number = int.Parse(Console.ReadLine()!);

        //    int result = 100 / number;

        //    Console.WriteLine("Result: " + result);
        //}
        //catch (FormatException)
        //{
        //    Console.WriteLine("Please enter a valid integer");
        //}
        //catch (DivideByZeroException)
        //{
        //    Console.WriteLine("Cannot divide by zero");
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine("Unexpected error: " + ex.Message);
        //}
        //finally
        //{
        //    Console.WriteLine("Operation completed");
        //}


        // try
        //    {
        //        ExceptionExample.RegisterStudent(15);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }

        //    Console.WriteLine("Application continues");

        //    public static void RegisterStudent(int age)
        //{
        //    if (age < 18)
        //    {
        //        throw new ArgumentException("Minimum age is 18");
        //    }

        //    Console.WriteLine("Registration successful");
        //}


        //try
        //{
        //    PlaceOrder(15);
        //}
        //catch (InsufficientStockException ex)
        //{
        //    Console.WriteLine(ex.Message);


        //}


        //Products p1 = new Products { ID = 101, Name = "Laptop", Category = "Electronics", Price = 55000, Quantity = 10 };
        //Products p2 = new Products { ID = 102, Name = "Mouse", Category = "Accessories", Price = 800, Quantity = 20 };
        //Products p3 = new Products { ID = 103, Name = "Keyboard", Category = "Accessories", Price = 1500, Quantity = 15 };
        //Products p4 = new Products { ID = 104, Name = "Monitor", Category = "Electronics", Price = 12000, Quantity = 5 };
        //Products p5 = new Products { ID = 105, Name = "Webcam", Category = "Accessories", Price = 3000, Quantity = 3 };
        //Products p6 = new Products { ID = 106, Name = "Tablet", Category = "Electronics", Price = 25000, Quantity = 8 };


        //List<Products> ls = new List<Products>()
        //{
        //    p1 , p2 , p3 , p4 , p5 , p6

        //};

        //var rs = ls.Where(p => p.Price > 5000);
        //foreach(var pro in rs)
        //{
        //    Console.WriteLine(pro.Name);
        //}

        //var res = ls.Select(p => p.Name) ;
        //foreach (var pro in res)
        //{
        //    Console.WriteLine(pro);
        //}
        //var res2 = ls.OrderByDescending(e => e.Price) ;
        //foreach (var pro in res2)
        //{
        //    Console.WriteLine($"{pro.Name} - {pro.Price}");
        //}
        //var res3 = ls.OrderByDescending(e => e.Price).Take(3);
        //foreach (var pro in res3)
        //{
        //    Console.WriteLine($"{pro.Name} - {pro.Price}");
        //}

        //var result = ls.GroupBy( p => p.Category);

        //foreach (var group in result)
        //{
        //    Console.WriteLine("Category: " + group.Key);

        //    foreach (var product in group)
        //    {
        //        Console.WriteLine(product.Name);
        //    }
        //}

        //var avg = ls.Average(p => p.Price);
        //Console.WriteLine(avg);

        //var total = ls.Sum(p => p.Price * p.Quantity);
        //Console.WriteLine(total);

        //var r = ls.Where(p => p.Quantity < 5);
        //foreach(var p in r)
        //{
        //    Console.WriteLine(p.Name);
        //}



        //CalculateDelivery(25, Standard);
        //CalculateDelivery(25, Express);
        //CalculateDelivery(25, Premium);


        //TemeperatureSensor sensor = new TemeperatureSensor();

        //sensor.TemperatureExceeded += SendAlert;
        //sensor.TemperatureExceeded += LogTemperature;


        //sensor.UpdateTemperature(30);
        //sensor.UpdateTemperature(38);
        //sensor.UpdateTemperature(42);
        //sensor.UpdateTemperature(45);


        //sensor.TemperatureExceeded -= SendAlert;

        //Console.WriteLine("\nAfter unsubscribing SendAlert:");

        //sensor.UpdateTemperature(50);


        List<Student> students = new List<Student>
        {
            new Student { StudentId = 101, Name = "Rahul", CourseId = 1 },
            new Student { StudentId = 102, Name = "Priya", CourseId = 2 },
            new Student { StudentId = 103, Name = "Amit", CourseId = 1 },
            new Student { StudentId = 104, Name = "Sneha", CourseId = 3 },
            new Student { StudentId = 105, Name = "Kiran", CourseId = 5 }
        };

        List<Course> courses = new List<Course>
        {
            new Course { CourseId = 1, CourseName = "C#" },
            new Course { CourseId = 2, CourseName = "Angular" },
            new Course { CourseId = 3, CourseName = "SQL" },
            new Course { CourseId = 4, CourseName = "Python" }
        };

        //var res = students.Join(
        //    courses, 
        //    s => s.CourseId,
        //    c => c.CourseId,
        //    (s,c) => new 
        //    {
        //        s.Name ,
        //        c.CourseName
        //    }
        //    );

        //foreach(var r in res)
        //{
        //    Console.WriteLine($"{r.Name} - {r.CourseName}");
        //}

        //var res2 = students.LeftJoin(
        //    courses,
        //    s => s.CourseId,
        //    c => c.CourseId,
        //    (s, c) => new
        //    {
        //        s.Name,

        //    }
        //    );
        //foreach (var r in res2)
        //{
        //    Console.WriteLine($"{r.Name} ");
        //}

        //        var res4 = students.LeftJoin(
        //    courses,
        //    s => s.CourseId,
        //    c => c.CourseId,
        //    (s, c) => new
        //    {
        //        s.StudentId,
        //        s.Name,
        //        CourseName = c == null ? "Not Assigned" : c.CourseName
        //    }
        //);

        //        foreach (var item in res4)
        //        {
        //          if(item.CourseName== "Not Assigned")
        //            {
        //                Console.WriteLine($"{item.StudentId} {item.Name} ");
        //            }
        //        }
        //        var res = students.GroupBy(s => s.CourseId);

        //        foreach (var group in res)
        //        {
        //            Console.WriteLine($"CourseId: {group.Key}, Student Count: {group.Count()}");
        //        }



        //string s = "Hi iam k s";
        //Console.WriteLine(s.WordCount());

        //List<SupportTicket> tickets = new List<SupportTicket>
        //{
        //    new SupportTicket { TicketId = 101, Description = "Server Down", Priority = 1, Status = "Open" },
        //    new SupportTicket { TicketId = 102, Description = "Login Issue", Priority = 2, Status = "Closed" },
        //    new SupportTicket { TicketId = 103, Description = "UI Bug", Priority = 3, Status = "Open" },
        //    new SupportTicket { TicketId = 104, Description = "Update Profile", Priority = 4, Status = "Pending" },
        //    new SupportTicket { TicketId = 105, Description = "Database Error", Priority = 1, Status = "Closed" }
        //};

        //foreach (var ticket in tickets)
        //{
        //    switch (ticket.Priority)
        //    {
        //        case 1:
        //            Console.WriteLine($"{ticket.TicketId} - Critical");
        //            break;

        //        case 2:
        //            Console.WriteLine($"{ticket.TicketId} - High");
        //            break;

        //        case 3:
        //            Console.WriteLine($"{ticket.TicketId} - Medium");
        //            break;

        //        case 4:
        //            Console.WriteLine($"{ticket.TicketId} - Low");
        //            break;

        //        default:
        //            Console.WriteLine($"{ticket.TicketId} - Invalid");
        //            break;
        //    }
        //}

        //foreach (var ticket in tickets)
        //{
        //    if (ticket is { Priority: 1, Status: "Open" })
        //    {
        //        Console.WriteLine($"Critical Open Ticket: {ticket.Description}");
        //    }
        //}

        //SupportTicket? missingTicket = tickets.FirstOrDefault(t => t.TicketId == 999);

        //if (missingTicket is null)
        //{
        //    Console.WriteLine("Ticket not found");
        //}
        Products1 obj = new Products1();
        try
        {
            int input = int.Parse(Console.ReadLine());
            obj.GetStock(input);

        }
        catch(FormatException e){
            Console.WriteLine(e.Message);
        }
        finally
        {
            Console.WriteLine("Order Process completed");
        }




    }
}





    




