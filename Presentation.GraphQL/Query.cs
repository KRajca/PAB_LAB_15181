using Domain.Entities;
using HotChocolate;
using HotChocolate.Data;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

public class Query
{
    // Removed UseProjection to ensure custom field resolvers run correctly
    [UseFiltering]
    [UseSorting]
    public IQueryable<Student> GetStudents([Service] IDbContextFactory<AppDbContext> factory)
        => factory.CreateDbContext().Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course);

    [UseFiltering]
    [UseSorting]
    public IQueryable<Course> GetCourses([Service] IDbContextFactory<AppDbContext> factory)
        => factory.CreateDbContext().Courses
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student);

    [UseFiltering]
    [UseSorting]
    public IQueryable<Enrollment> GetEnrollments([Service] IDbContextFactory<AppDbContext> factory)
        => factory.CreateDbContext().Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course);
}
