using System;

namespace Assignment01
{
    // Q1

    class StudentClass
    {
        public int Id;
    }

    struct StudentStruct
    {
        public int Id;
    }

    // Q2

    // Public: Accessible from anywhere.
    // Private: Accessible only within the same class.
    class Employee
    {
        public string Name;
        private double Salary;

        public void SetSalary(double s)
        {
            if (s > 0)
                Salary = s;
        }

        public void GetSalary()
        {
            Console.WriteLine("Salary: " + Salary);
        }
    }

    // Q3
    /*
     * Steps to create and use a class library:
     * 1. Create a new project in Visual Studio.
     * 2. Select "Class Library" template.
     * 3. Define public classes inside the library.
     * 4. Build the project to get the .dll file.
     * 5. In your main project, right-click "Dependencies" and select "Add Project Reference".
     * 6. Use the "using" keyword to access the namespace.
     */

    // Q4
    /*
     * A class library is a separate project that contains reusable classes but no Main method.
     * We use it to:
     * 1. Reuse code across multiple projects.
     * 2. Organize large systems into smaller parts.
     */

    // Part 02

    // Q1 - Representing ticket types
    enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }

    // Q2 - Representing seat location
    struct Seat
    {
        public char Row;
        public int Number;
    }

    // Q3 & Q4 - Ticket class
    class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;

        private double Price;

        // Constructor with all info
        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        // Constructor with only movie name
        // Default: Standard, A1, 50
        public Ticket(string movieName)
            : this(movieName, TicketType.Standard, new Seat { Row = 'A', Number = 1 }, 50)
        {
        }

        // Q4 - Task a
        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * taxPercent / 100);
        }

        // Q4 - Task b
        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        // Q4 - Task c
        public void PrintTicket()
        {
            Console.WriteLine("Movie   : " + MovieName);
            Console.WriteLine("Type    : " + Type);
            Console.WriteLine("Seat    : " + Seat.Row + Seat.Number);
            Console.WriteLine("Price   : " + Price.ToString("F2"));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // --- Part 01 Test ---

            // Q1 Example

            StudentClass c1 = new StudentClass();
            c1.Id = 10;

            StudentClass c2 = c1;
            c2.Id = 20;

            StudentStruct s1 = new StudentStruct();
            s1.Id = 10;

            StudentStruct s2 = s1;
            s2.Id = 20;

            // --- Part 02 - Movie Ticket Booking System ---

            Console.Write("Enter Movie Name: ");
            string movie = Console.ReadLine();

            Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            int typeNum = int.Parse(Console.ReadLine());

            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Enter Seat Number: ");
            int num = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discount = double.Parse(Console.ReadLine());

            // Create Seat object
            Seat mySeat;
            mySeat.Row = row;
            mySeat.Number = num;

            // Create Ticket object
            Ticket myTicket = new Ticket(movie, (TicketType)typeNum, mySeat, price);

            Console.WriteLine("\n===== Ticket Info =====");

            myTicket.PrintTicket();

            Console.WriteLine("Total (14% tax) : " + myTicket.CalcTotal(14).ToString("F2"));

            Console.WriteLine("\n===== After Discount =====");

            Console.WriteLine("Discount Before : " + discount.ToString("F2"));

            myTicket.ApplyDiscount(ref discount);

            Console.WriteLine("Discount After  : " + discount.ToString("F2"));

            myTicket.PrintTicket();

            Console.WriteLine("Total (14% tax) : " + myTicket.CalcTotal(14).ToString("F2"));
        }
    }
}