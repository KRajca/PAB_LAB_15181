using Domain.Entities;
using HotChocolate;
using HotChocolate.Types;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

public class StudentType : ObjectType<Student>
{
    protected override void Configure(IObjectTypeDescriptor<Student> descriptor)
    {
        descriptor.Field(s => s.Id);
        descriptor.Field(s => s.FirstName);
        descriptor.Field(s => s.LastName);
        descriptor.Field(s => s.BirthDate);

        descriptor.Field("fullName")
            .Type<StringType>()
            .Resolve(ctx =>
            {
                var s = ctx.Parent<Student>();
                return $"{s.FirstName} {s.LastName}";
            });

        descriptor.Field("courses")
            .Type<ListType<CourseType>>()
            .Resolve(async ctx =>
            {
                var s = ctx.Parent<Student>();
                var factory = ctx.Service<IDbContextFactory<AppDbContext>>();
                using var db = factory.CreateDbContext();
                var courses = await db.Enrollments
                    .Where(e => e.StudentId == s.Id)
                    .Include(e => e.Course)
                    .Select(e => e.Course!)
                    .ToListAsync();
                return courses;
            });
    }
}
