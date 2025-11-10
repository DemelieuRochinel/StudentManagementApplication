namespace StudentManagementApp.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }

        // Navigation property - one student can have many courses
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}