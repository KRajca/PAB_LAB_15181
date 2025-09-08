namespace Application.DTOs;

public class StudentDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string FullName => $"{FirstName} {LastName}";
    public List<CourseDto>? Courses { get; set; }
}
