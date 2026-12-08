using G_NET106_efcore_03.Enums;
using G_NET106_efcore_03.Models;

namespace G_NET106_efcore_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            var parentCat = new Category { Name = "Programming" };
            context.Categories.Add(parentCat);
            context.SaveChanges();
            var subCat = new Category { Name = "Backend", ParentCategoryId = parentCat.Id };
            context.Categories.Add(subCat);
            context.SaveChanges();

            int instructorId = Operation.AddInstructor(context, "Ahmed Shaker", "ahmed@route.com", "Senior .NET");
            int efCourseId = Operation.AddCourse(context, "EF Core", "EF Core Course", 500m, CourseLevel.Intermediate, instructorId, subCat.Id, false);
            int csharpCourseId = Operation.AddCourse(context, "C# Basics", "Intro to C#", 300m, CourseLevel.Beginner, instructorId, parentCat.Id, true);
            var studentIds = Operation.AddThreeStudents(context);
            Operation.EnrollStudent(context, studentIds[0], csharpCourseId);
            Operation.EnrollStudent(context, studentIds[1], csharpCourseId);

            Operation.FindCourse(context, csharpCourseId, "EF Core");
            Operation.FilterCoursesByPrice(context, 200m, 600m);
            Operation.PrintSubAndTopCategories(context, parentCat.Id);
            Operation.PrintCourseRoster(context, csharpCourseId);

            Operation.ChangeCoursePrice(context, efCourseId, 650m);
            Operation.PublishCourse(context, efCourseId);
            Operation.UpdateEnrollmentProgress(context, studentIds[0], csharpCourseId, 100, 95m);

            Operation.UnenrollStudent(context, studentIds[1], csharpCourseId);
            Operation.DeleteCategoryUnsafe(context, parentCat.Id);
            Operation.DeleteCategorySafe(context, parentCat.Id);
            Operation.DeleteCourseWithEnrollments(context, csharpCourseId);
        }
    }
}
