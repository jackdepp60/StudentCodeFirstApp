using System;
using System.Threading;

namespace StudentCodeFirstApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                using (var context = new School())
                {
                    Console.WriteLine("Adding student to the database...");

                    // Ensure database is created
                    context.Database.EnsureCreated();

                    // New student object
                    var student = new Student
                    {
                        Name = "Gray-em Erezo",
                        Age = 37
                    };

                    //Adding method
                    context.Students.Add(student);
                    context.SaveChanges();

                    Console.WriteLine("A new student named, " + student.Name + " has been added successfully!"); //Confirms addition of new student
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
