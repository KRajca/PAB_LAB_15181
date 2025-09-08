using Domain.Entities;
using System.Text;
using System.Security.Cryptography;

namespace Infrastructure.Persistance;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        // Jeśli baza już zawiera dane — pomijamy
        if (context.Students.Any() || context.Courses.Any() || context.Users.Any()) return;

        var students = new List<Student>
        {
            new Student { FirstName = "Alicia", LastName = "Garcia", BirthDate = new DateTime(2001, 3, 14) },
            new Student { FirstName = "Liam", LastName = "O'Connor", BirthDate = new DateTime(1998, 10, 2) },
            new Student { FirstName = "Chen", LastName = "Wei", BirthDate = new DateTime(2000, 6, 25) },
            new Student { FirstName = "Sara", LastName = "Lopes", BirthDate = new DateTime(1999, 12, 5) },
            new Student { FirstName = "Kofi", LastName = "Mensah", BirthDate = new DateTime(1997, 1, 30) },
            new Student { FirstName = "Nora", LastName = "Ivanova", BirthDate = new DateTime(2002, 8, 19) }
        };

        var courses = new List<Course>
        {
            new Course { Title = "Functional Programming with F#", Description = "Foundations of functional programming and immutability." },
            new Course { Title = "Cloud Native Applications", Description = "Microservices, containers and Kubernetes basics." },
            new Course { Title = "Machine Learning Basics", Description = "Introduction to ML workflows and simple models." },
            new Course { Title = "Web Accessibility", Description = "Creating accessible web applications (WCAG basics)." },
            new Course { Title = "DevOps Fundamentals", Description = "CI/CD, infra as code and automation." }
        };

        var enrollments = new List<Enrollment>
        {
            new Enrollment { Student = students[0], Course = courses[0], EnrolledAt = DateTime.UtcNow.AddDays(-40) },
            new Enrollment { Student = students[0], Course = courses[1], EnrolledAt = DateTime.UtcNow.AddDays(-10) },
            new Enrollment { Student = students[1], Course = courses[1], EnrolledAt = DateTime.UtcNow.AddDays(-20) },
            new Enrollment { Student = students[2], Course = courses[2], EnrolledAt = DateTime.UtcNow.AddDays(-7) },
            new Enrollment { Student = students[3], Course = courses[3], EnrolledAt = DateTime.UtcNow.AddDays(-3) },
            new Enrollment { Student = students[4], Course = courses[4], EnrolledAt = DateTime.UtcNow.AddDays(-90) },
            new Enrollment { Student = students[5], Course = courses[2], EnrolledAt = DateTime.UtcNow.AddDays(-2) }
        };

        // Użytkownicy
        var admin = new User
        {
            Username = "superadmin",
            PasswordHash = HashPassword("Sadmin!2025"),
            Role = "Admin"
        };

        var instructor = new User
        {
            Username = "instructor",
            PasswordHash = HashPassword("TeachMe#1"),
            Role = "User"
        };

        var studentUser = new User
        {
            Username = "student01",
            PasswordHash = HashPassword("Stud!2025"),
            Role = "User"
        };

        context.Users.AddRange(admin, instructor, studentUser);

        context.Students.AddRange(students);
        context.Courses.AddRange(courses);
        context.Enrollments.AddRange(enrollments);

        context.SaveChanges();
    }

    private static string HashPassword(string password)
    {
        // Prosty SHA256 -> Base64, do celów demo/testów
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
