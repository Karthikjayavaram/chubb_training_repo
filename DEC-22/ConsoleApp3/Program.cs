using ConsoleApp3;
using System.Collections;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    public static void Main(string[] args)
    {
        //Employee emp1 = new Employee(101,"Karthik","FullStack",70000);
        //emp1.DisplayDetails();

        //Employee2 e = new Employee2();
        //Console.WriteLine(e.Salary);
        //e.Salary = 70000;
        //Console.WriteLine(e.Salary);
        //e.Salary = -5000;
        //Console.WriteLine(e.Salary);

        //Encapsulation e = new Encapsulation();
        //Console.WriteLine(e.AvailableBooks);
        //e.AddBooks(50);
        //Console.WriteLine(e.AvailableBooks);
        //e.AddBooks(-50);
        //Console.WriteLine(e.AvailableBooks);
        //e.BorrowBooks(50);
        //Console.WriteLine(e.AvailableBooks);
        //e.BorrowBooks(-50);
        //Console.WriteLine(e.AvailableBooks);
        //e.BorrowBooks(3);
        //Console.WriteLine(e.AvailableBooks);

        //Developer dev = new Developer();

        //dev.Id = 101;
        //dev.Name = "Rahul";
        //dev.Salary = 60000;
        //dev.ProgrammingLanguage = "C#";

        //dev.DisplayDetails();
        //dev.WriteCode();

        //Console.WriteLine();

        //Manager mgr = new Manager();

        //mgr.Id = 102;
        //mgr.Name = "Priya";
        //mgr.Salary = 90000;
        //mgr.TeamSize = 10;

        //mgr.DisplayDetails();
        //mgr.ManageTeam();

        //Developer2 d = new Developer2("Karthik");

        //Console.WriteLine(d.Name);

        //Polymorphism p = new Polymorphism();
        //Console.WriteLine(p.Add(2, 3));
        //Console.WriteLine(p.Add(2, 3, 4));
        //Console.WriteLine(p.Add(10.5, 10.5));

        //Developer4 emp1 = new Developer4();
        //Employee4 emp2 = new Employee4();
        //Employee4 emp3 = new Developer4();
        //emp1.work();
        //emp2.work();
        //emp3.work();

        //Report rep1 = new PdfReport();
        //rep1.Title = "Employee Report";

        //rep1.DisplayTitle();
        //rep1.Generate();

        //Report rep2 = new ExcelReport();
        //rep2.Title = "Attendenance Report";

        //rep2.DisplayTitle();
        //rep2.Generate();




        //INotification notification = new EmailNotification();
        //notification.Send("Hi Karhtik");


        //EmailNotification e = new EmailNotification();
        //e.Send("Hi Karhtik");

        //Patient p1 = new Patient();
        //Patient p2 = new Patient(101,"Z",30,4,100);
        //Patient p3 = new Patient(101, "Z", 20, 4, 100);

        //p1.CalculateBill();
        //p2.CalculateBill();
        //p3.CalculateBill();

        //FileManager manager = new FileManager();

        //// Local storage
        //IFileStorage local = new LocalFileStorage();

        //manager.Upload(local, "resume.pdf");

        //string[] files = { "photo.jpg", "document.pdf", "notes.txt" };

        //manager.Upload(local, files);

        //// Azure storage
        //IFileStorage azure = new AzureFileStorage();

        //manager.Upload(azure, "report.pdf");

        //// AWS storage
        //IFileStorage aws = new AwsFileStorage();

        //manager.Upload(aws, "backup.zip");

        //// Delete a file
        //aws.Delete("backup.zip");

        //Vehicle[] vehicles =
        //{
        //    new Car("AP01AB1234", "Toyota", "Innova", 4),
        //    new Bike("AP02CD5678", "Honda", "Shine", 125),
        //    new Bus("AP03EF9012", "Volvo", "9400", 50)
        //};

        //foreach (Vehicle vehicle in vehicles)
        //{
        //    vehicle.Start();
        //}

        //Employee6 e1 = new Employee6
        //{
        //        Id = 101 ,
        //        Name = "Rahul"
        //};
        //Employee6 e2 = new Employee6
        //{
        //    Id = 101,
        //    Name = "Rahul"
        //};
        //Console.WriteLine(e1 == e2);

        //Employee6 e1 = new Employee6(101,"Rahul");
        //Employee6 e2 = new Employee6(101, "Rahul");
        //Console.WriteLine(e1 == e2);

        //Cars c = new Cars();
        //c.startCar();

        //Runnable r = new Runnable();
        //r.generate(new Pdfreport());
        ////new Addition
        //r.generate(new Csvreport());

        //ArrayList Non-Generic

        //ArrayList item = new ArrayList();

        //item.Add(1);
        //item.Add("Karhtik");

        //int first = (int) item[0];
        //string second = (string) item[1];

        //Console.WriteLine(first + " " + second);

        //List

        //List<int> numbers = new List<int>()
        //{
        //    10, 20, 30, 40, 50
        //};
        //Console.WriteLine("Capacity " + numbers.Capacity);
        //// Add
        //numbers.Add(60);

        //// Add multiple values
        //numbers.AddRange(new int[] { 70, 80 });

        //// Insert at index 2
        //numbers.Insert(2, 25);

        //// Access an element
        //Console.WriteLine(numbers[0]);

        //// Update an element
        //numbers[0] = 100;

        //// Remove by value
        //numbers.Remove(30);

        //// Remove by index
        //numbers.RemoveAt(1);

        //// Check if a value exists
        //Console.WriteLine(numbers.Contains(40));

        //// Find index
        //Console.WriteLine(numbers.IndexOf(40));

        //// Count
        //Console.WriteLine(numbers.Count);

        //// Capacity
        //Console.WriteLine("Capacity " + numbers.Capacity);

        //// Sort
        //numbers.Sort();

        //// Reverse
        //numbers.Reverse();

        //// Display all values
        //foreach (int number in numbers)
        //{
        //    Console.WriteLine(number);
        //}

        //for (int i = 2; i < numbers.Count; i++)
        //{
        //    Console.WriteLine(numbers[i]);
        //}
        //// Clear the list
        //numbers.Clear();

        //Dictionary

        //Dictionary<int, string> employees = new Dictionary<int, string>();

        //// 1. Add elements
        //employees.Add(101, "Rahul");
        //employees.Add(102, "Priya");
        //employees.Add(103, "Arjun");
        //employees.Add(104, "Sneha");

        //// 2. Access by key
        //Console.WriteLine(employees[102]);

        //// 3. Update a value
        //employees[102] = "Anjali";

        //// 4. Remove an element
        //employees.Remove(103);

        //// 5. Check if a key exists
        //Console.WriteLine(employees.ContainsKey(101));

        //// 6. Check if a value exists
        //Console.WriteLine(employees.ContainsValue("Rahul"));

        //// 7. Add without throwing a duplicate key exception
        //bool added = employees.TryAdd(101, "Kiran");
        //Console.WriteLine("Added: " + added);

        //// 8. Safely retrieve a value
        //if (employees.TryGetValue(999, out string? name))
        //{
        //    Console.WriteLine(name);
        //}
        //else
        //{
        //    Console.WriteLine("Employee not found");
        //}

        //// 9. Display all keys
        //foreach (int key in employees.Keys)
        //{
        //    Console.WriteLine(key);
        //}

        //// 10. Display all values
        //foreach (string value in employees.Values)
        //{
        //    Console.WriteLine(value);
        //}

        //// 11. Display all key-value pairs
        //foreach (var emp in employees)
        //{
        //    Console.WriteLine($"{emp.Key} - {emp.Value}");
        //}

        //// 12. Count elements
        //Console.WriteLine(employees.Count);

        //// 13. Clear all elements
        //employees.Clear();

        //Console.WriteLine(employees.Count);


        //List<string> ls = new List<string>()
        //{
        //    "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
        //};
        //ls.Add("Karthik");
        //ls.Add("Santosh");
        //ls.Insert(2, "Shyam");
        //ls.Remove("Arjun");
        //ls[ls.IndexOf("Priya")] = "Anjali";
        //bool isThere = ls.Contains("Sneha");
        //ls.Sort();
        //foreach(string name in ls){
        //    Console.WriteLine(name);
        //}
        //Console.WriteLine(ls.Count());

        //Dictionary<string, int> dict = new Dictionary<string, int>() {
        //    { "Laptop",550000},
        //    { "Mouse",800},
        //    { "Keyboard",1500},
        //    { "Monitor",12000},
        //    { "HeadPhones",2500}
        //};

        //dict.Add("Webcam",3000);
        //dict["Laptop"] = 52000;
        //dict.Remove("Mouse");
        //Console.WriteLine(dict["Monitor"]);
        //Console.WriteLine("Printer Exists ?" + dict.ContainsKey("Printer"));
        //dict.TryAdd("Keyboard",5);
        //Console.WriteLine(dict.TryGetValue("Printer",out int price));

        //foreach(var product in dict){
        //    Console.WriteLine($"{product.Key}-{product.Value}");
        //}

        //Console.WriteLine(dict.Count());

        //Dictionary<string,List<string>> dict = new Dictionary<string, List<string>>() {
        //    { "It",new List<string>() { "Rahul", "Priya", "Arjun" }},
        //    { "HR" ,new List<string>() { "Sneha,", "Kiran" }  },
        //    {"Finance" , new List<string>() { "Amit,,", "Neha" } }
        //};

        //dict["It"].Append("Vikram");
        //dict["HR"].Remove("Kiran");
        //dict.Add("Marketing", new List<string>() { "Ravi", "Pooja" });

        //foreach (string key in dict.Keys) {
        //    Console.WriteLine($"{key} - {dict[key].Count}");
        //}
        //foreach(var emp in dict)
        //{
        //    Console.WriteLine(emp.Key);
        //    foreach(string key in emp.Value) { Console.WriteLine(key); }
        //}


    }
}
    

       
    



