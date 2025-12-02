
using CoursesMongoDB.Data;
using CoursesMongoDB.Models;

namespace CoursesMongoDB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();


            MongoCrud db = new MongoCrud("CourseCatalog");
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapPost("/course", async (Courses course) =>
            {
                var record = await db.AddCourse("Courses", course);
                return Results.Ok(record);
            });
            app.MapGet("/course", async () =>
            {
                var courses = await db.GetAllCourses("Courses");
                return Results.Ok(courses);
            });

            app.MapGet("/course/{Id}", async (string Id) =>
            {
                var course = await db.GetCourse("Courses", Id);
                if (course == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(course);
            });

            app.MapPut("/course/{Id}", async (string Id, Courses updatedCourse) =>
            {
                var existingCourse = await db.GetCourse("Courses", Id);
                if(existingCourse == null)
                {
                    return Results.NotFound();
                }
                updatedCourse.Id = existingCourse.Id;

                var result = await db.UpdateCourse("Courses", Id, updatedCourse);
                return Results.Ok(result);
            });

            app.MapDelete("/course/{Id}", async (string Id) =>
            {
                var course = await db.DeleteCourse("Courses", Id);
                return Results.Ok(course);

            });

            app.Run();
        }
    }
}
