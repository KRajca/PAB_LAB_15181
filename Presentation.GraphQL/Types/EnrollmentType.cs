using Domain.Entities;
using HotChocolate;
using HotChocolate.Types;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

public class EnrollmentType : ObjectType<Enrollment>
{
    protected override void Configure(IObjectTypeDescriptor<Enrollment> descriptor)
    {
        descriptor.Field(e => e.Id);
        descriptor.Field(e => e.EnrolledAt);

        descriptor.Field("student")
            .Type<StudentType>()
            .Resolve(async ctx =>
            {
                var enrollment = ctx.Parent<Enrollment>();
                var factory = ctx.Service<IDbContextFactory<AppDbContext>>();
                using var db = factory.CreateDbContext();
                return await db.Students.FirstOrDefaultAsync(s => s.Id == enrollment.StudentId);
            });

        descriptor.Field("course")
            .Type<CourseType>()
            .Resolve(async ctx =>
            {
                var enrollment = ctx.Parent<Enrollment>();
                var factory = ctx.Service<IDbContextFactory<AppDbContext>>();
                using var db = factory.CreateDbContext();
                return await db.Courses.FirstOrDefaultAsync(c => c.Id == enrollment.CourseId);
            });
    }
}
