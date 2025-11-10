using Microsoft.EntityFrameworkCore;
using StudentManagementApp.Data;
using StudentManagementApp.Models;

// Connection string directly in code
var connectionString = "Server=LEKEUGO_PC\\SQLEXPRESS;Database=SchoolDB;Integrated Security=true;TrustServerCertificate=true";

// Configure DbContext options
var optionsBuilder = new DbContextOptionsBuilder<SchoolContext>();
optionsBuilder.UseSqlServer(connectionString);

// Create and use the context
using (var context = new SchoolContext(optionsBuilder.Options))
{
    Console.WriteLine("=== Student Management System ===\n");
    
    // Display all students with their courses
    var students = context.Students
        .Include(s => s.Courses)
        .ToList();
    
    Console.WriteLine("Students and their courses:");
    foreach (var student in students)
    {
        Console.WriteLine($"\n{student.FirstName} {student.LastName} ({student.Email})");
        Console.WriteLine($"Enrolled: {student.EnrollmentDate:yyyy-MM-dd}");
        
        if (student.Courses.Any())
        {
            Console.WriteLine("Courses:");
            foreach (var course in student.Courses)
            {
                Console.WriteLine($"  - {course.Title} ({course.Credits} credits)");
            }
        }
        else
        {
            Console.WriteLine("  No courses enrolled");
        }
    }
    
    // Add a new student
    Console.WriteLine("\n\nAdding a new student...");
    var newStudent = new Student
    {
        FirstName = "Alice",
        LastName = "Johnson",
        Email = "alice.johnson@example.com",
        EnrollmentDate = DateTime.Now
    };
    
    context.Students.Add(newStudent);
    context.SaveChanges();
    
    Console.WriteLine($"Added: {newStudent.FirstName} {newStudent.LastName}");
    Console.WriteLine($"Total students: {context.Students.Count()}");
}