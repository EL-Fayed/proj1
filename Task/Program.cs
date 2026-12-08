using P01_StudentSystem.Data;
using P01_StudentSystem.Models;

namespace P01_StudentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new StudentSystemContext();
            context.Database.EnsureCreated(); 

            Console.WriteLine("Student System is ready!");
            Console.WriteLine("1. Add Student | 2. Add Course | 0. Exit");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter Student Name: ");
                var name = Console.ReadLine() ?? "Unknown";

                Console.Write("Enter PhoneNumber (10 chars max): ");
                var phone = Console.ReadLine();

                context.Students.Add(new Student
                {
                    Name = name,
                    PhoneNumber = phone,
                    RegisteredOn = DateTime.Now
                });
                context.SaveChanges();
                Console.WriteLine("Student saved successfully!");
            }
            else if (choice == "2")
            {
                Console.Write("Enter Course Name: ");
                var name = Console.ReadLine() ?? "New Course";

                Console.Write("Enter Price: ");
                decimal.TryParse(Console.ReadLine(), out var price);

                context.Courses.Add(new Course
                {
                    Name = name,
                    Price = price,
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddMonths(1)
                });
                context.SaveChanges();
                Console.WriteLine("Course saved successfully!");
            }
        }
    }
}