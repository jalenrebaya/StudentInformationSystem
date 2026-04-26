public class Student
{
    public int StudentId { get; set; }
    public string? FullName { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; } 

    public ICollection<Enrollment>? Enrollments { get; set; }
}