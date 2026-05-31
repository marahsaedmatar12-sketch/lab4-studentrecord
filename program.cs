using System;

namespace StudentRecord
{
    // 1. Create a class Student
    public class Student
    {
        // Private fields
        private string name;
        private string id;
        private double gpa;

        // 2. Properties to access fields with validation
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        public double Gpa
        {
            get { return gpa; }
            set
            {
                // Validation: 0 <= gpa <= 4
                if (value >= 0 && value <= 4)
                {
                    gpa = value;
                }
                else
                {
                    Console.WriteLine($"[Warning] Invalid GPA ({value}) for student {name}. GPA must be between 0 and 4. Setting default to 0.");
                    gpa = 0; 
                }
            }
        }

        // Constructor to initialize data
        public Student(string name, string id, double gpa)
        {
            this.Name = name;
            this.Id = id;
            this.Gpa = gpa; // This triggers the property validation
        }

        // 3. Method DisplayRecord() to print all student details
        public void DisplayRecord()
        {
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine($"Student Name : {Name}");
            Console.WriteLine($"Student ID   : {Id}");
            Console.WriteLine($"GPA          : {Gpa}");
            Console.WriteLine("---------------------------------------------");
        }
    }

    class Program
    {
        // 4. In Main(), create two Student objects
        static void Main(string[] args)
        {
            Console.WriteLine("=== Student Record System ===\n");

            // Object 1: One with valid GPA
            Console.WriteLine("Creating Student 1 (Valid GPA):");
            Student student1 = new Student("Marah Matar", "202320286", 3.9);
            student1.DisplayRecord();

            // Object 2: One with invalid GPA (to test validation)
            Console.WriteLine("\nCreating Student 2 (Invalid GPA to test validation):");
            Student student2 = new Student("Ahmad Ali", "202320999", 5.2); 
            student2.DisplayRecord();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}