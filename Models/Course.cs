namespace StudentManagementApp.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Credits { get; set; }
        
        // Foreign key
        public int StudentId { get; set; }

        // Navigation property - each course belongs to one student
        public Student Student { get; set; } = null!;
    }
}
