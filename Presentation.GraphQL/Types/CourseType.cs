using Domain.Entities;
using HotChocolate;
using HotChocolate.Types;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

public class CourseType : ObjectType<Course>
{
    protected override void Configure(IObjectTypeDescriptor<Course> descriptor)
    {
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Title);
        descriptor.Field(c => c.Description);

        descriptor.Field("enrollmentCount")
            .Type<IntType>()
            .Resolve(async ctx =>
            {
                var course = ctx.Parent<Course>();
                var factory = ctx.Service<IDbContextFactory<AppDbContext>>();
                using var db = factory.CreateDbContext();
                return await db.Enrollments.CountAsync(e => e.CourseId == course.Id);
            });
    }
}
