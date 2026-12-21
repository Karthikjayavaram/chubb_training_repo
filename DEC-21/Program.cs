using ConsoleApp2;

public class Program
{
    public static void Main()
    {
        //Employee emp = new Employee();

        //emp.ID = 101;
        //emp.Name = "Karthik";
        //emp.Salary = 70000;
        //emp.Department = "Full Stack";

        //emp.DisplayDetails();

        //Calculator c = new Calculator();
        //c.add(4, 2);
        //c.sub(4, 2);
        //c.mul(4, 2);
        //c.div(4, 2);

        //HotelRoom room1 = new HotelRoom(101,"Single Bed Room",300);
        //HotelRoom room2 = new HotelRoom(102,"Double Bed Room",600);

        //room1.checkIn();
        //room2.checkIn();
      
        //Console.WriteLine($"Your Total Bill : {room1.calculateBill(3)}");
        //room1.checkOut();
        //room1.checkOut();
    
        //Console.WriteLine($"Your Total Bill : {room2.calculateBill(3)}");
        //room2.checkOut();

        //Student student1 = new Student(101, "Karthik", 85, 90, 95);
        //Student student2 = new Student(102, "Rahul", 75, 80, 70);

        //student1.DisplayDetails();
        //student2.DisplayDetails();

        Rectangle rectangle1 = new Rectangle(10, 5);
        Rectangle rectangle2 = new Rectangle(8, 4);

       
        rectangle1.DisplayDetails();
        rectangle2.DisplayDetails();

        VehicleManagement vehicle1 = new VehicleManagement("AP01AB1234", "Toyota", "Fortuner");
        VehicleManagement vehicle2 = new VehicleManagement("AP02CD5678", "Hyundai", "Creta");

        
        vehicle1.Accelerate(60);
        vehicle1.Accelerate(20);
        vehicle1.Brake(30);

        vehicle2.Accelerate(100);
        vehicle2.Brake(40);
        vehicle2.Brake(100);

        vehicle1.DisplayDetails();
        vehicle2.DisplayDetails();

        LibraryManagement book1 = new LibraryManagement(101, "Atomic Habits", "James Clear");
        LibraryManagement book2 = new LibraryManagement(102, "Rich Dad Poor Dad", "Robert Kiyosaki");

       
        book1.DisplayDetails();
        book2.DisplayDetails();

      
        book1.BorrowBook();
        book1.BorrowBook();

        book2.BorrowBook();

        book1.ReturnBook();

        book1.DisplayDetails();
        book2.DisplayDetails();
    }
}