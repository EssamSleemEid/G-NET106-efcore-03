using G_NET106_efcore_03.Enums;
using G_NET106_efcore_03.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET106_efcore_03
{
    internal class Operation
    {
        public static int AddInstructor(AppDbContext db, string name, string email, string? bio)
        {
            var instructor = new Instructor { FullName = name, Email = email, Bio = bio, JoinedDate = DateTime.Now };

            db.Instructors.Add(instructor);
            db.SaveChanges();

            Console.WriteLine($"instructor id: {instructor.Id}");
            return instructor.Id;
        }

        public static int AddCourse(AppDbContext db, string title, string? desc, decimal price, CourseLevel level, int instructorId, int categoryId, bool isPublished)
        {
            if (db.Instructors.Find(instructorId) == null || db.Categories.Find(categoryId) == null)
            {
                Console.WriteLine("instructor or category not found");
                return 0;
            }
            var course = new Course
            {
                Title = title,
                Description = desc,
                Price = price,
                Level = level,
                IsPublished = isPublished,
                PublishedDate = isPublished ? DateTime.Now : null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            db.Courses.Add(course);
            db.SaveChanges();

            Console.WriteLine($"course '{course.Title}' id: {course.Id}");
            return course.Id;
        }

        public static List<int> AddThreeStudents(AppDbContext db)
        {
            var students = new List<Student>
            {
                new() { FullName = "essam sleem", Email = "essam@gmail.com", DateOfBirth = new DateTime(2006, 5, 14) },
                new() { FullName = "sleem eid", Email = "sleem@gmail.com", DateOfBirth = new DateTime(1977, 8, 22) },
                new() { FullName = "eid hammad", Email = "eid@gmail.com", DateOfBirth = new DateTime(1950, 11, 3) }
            };

            db.Students.AddRange(students);
            db.SaveChanges();

            var ids = students.Select(s => s.Id).ToList();

            Console.WriteLine($"students ids: {string.Join(", ", ids)}");
            return ids;
        }

        public static void EnrollStudent(AppDbContext db, int studentId, int courseId)
        {
            var student = db.Students.Find(studentId);

            var course = db.Courses.Find(courseId);

            if (student == null)
                Console.WriteLine("student not found");
            else if (course == null)
                Console.WriteLine("course not found");
            else if (!course.IsPublished)
                Console.WriteLine("course is not published");
            else if (db.Enrollments.Find(studentId, courseId) != null)
                Console.WriteLine("already enrolled");
            else
            {
                db.Enrollments.Add(new Enrollment { StudentId = studentId, CourseId = courseId, EnrollmentDate = DateTime.Now, ProgressPercentage = 0, Status = EnrollmentStatus.Active });
                db.SaveChanges();
                Console.WriteLine($"student {studentId} enrolled in course {courseId}");
            }
        }

        public static void FindCourse(AppDbContext db, int id, string title)
        {
            var byId = db.Courses.Find(id);

            Console.WriteLine(byId == null ? "not found" : $"found by Id: {byId.Title}");

            var byTitle = db.Courses.FirstOrDefault(c => c.Title == title);

            Console.WriteLine(byTitle == null ? "not found" : $"found by Title: {byTitle.Id}");
        }
        public static void FilterCoursesByPrice(AppDbContext db, decimal min, decimal max)
        {
            var courses = db.Courses.Where(c => c.Price >= min && c.Price <= max).OrderByDescending(c => c.Price).Select(c => new { c.Title, c.Level, c.Price }).ToList();
            foreach (var c in courses)
                Console.WriteLine($"{c.Title} | {c.Level} | {c.Price}");
        }

        public static void PrintSubAndTopCategories(AppDbContext db, int parentId)
        {
            var subs = db.Categories.Where(c => c.ParentCategoryId == parentId).Select(c => c.Name).ToList();

            var tops = db.Categories.Where(c => c.ParentCategoryId == null).Select(c => c.Name).ToList();

            Console.WriteLine($"sub-categories of {parentId}: {string.Join(", ", subs)}");

            Console.WriteLine($"top-level categories: {string.Join(", ", tops)}");
        }

        public static void PrintCourseRoster(AppDbContext db, int courseId)
        {
            var studentIds = db.Enrollments.Where(e => e.CourseId == courseId).Select(e => e.StudentId).ToList();

            var names = db.Students.Where(s => studentIds.Contains(s.Id)).Select(s => s.FullName).ToList();

            Console.WriteLine($"enrolled count: {studentIds.Count} , names: {string.Join(", ", names)}");
        }

        public static void ChangeCoursePrice(AppDbContext db, int courseId, decimal newPrice)
        {
            var course = db.Courses.Find(courseId);

            if (course == null || newPrice < 0) {
                Console.WriteLine("Course not found or invalid price.");
                return;
            }

            course.Price = newPrice;
            db.SaveChanges();

            Console.WriteLine($"course {courseId} new price: {newPrice}");
        }

        public static void UpdateEnrollmentProgress(AppDbContext db, int studentId, int courseId, int progress, decimal? grade = null)
        {
            if (progress < 0 || progress > 100) {
                Console.WriteLine("invalid progress");
                return;
            }
            var enrollment = db.Enrollments.Find(studentId, courseId);

            if (enrollment == null) {
                Console.WriteLine("enrollment not found");
                return;
            }
            enrollment.ProgressPercentage = progress;
            if (progress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
                enrollment.FinalGrade = grade;
            }

            db.SaveChanges();

            Console.WriteLine($"updated progress: {progress} / ({enrollment.Status})");
        }

        public static void PublishCourse(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);

            if (course == null) {
                Console.WriteLine("course not found");
                return;
            }
            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;

            db.SaveChanges();
            Console.WriteLine($"course {courseId} published");
        }

        public static void UnenrollStudent(AppDbContext db, int studentId, int courseId)
        {
            var enrollment = db.Enrollments.Find(studentId, courseId);

            if (enrollment == null) {
                Console.WriteLine("enrollment not found");
                return;
            }

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();

            Console.WriteLine($"unenrolled student {studentId} from course {courseId}");
        }

        public static void DeleteCategoryUnsafe(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);

            if (category == null) {
                Console.WriteLine("category not found");
                return;
            }
            try
            {
                db.Categories.Remove(category);
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"exception: {ex.InnerException?.Message ?? ex.Message}");
                db.Entry(category).State = EntityState.Unchanged;
            }
        }
        public static void DeleteCategorySafe(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);

            if (category == null) {
                Console.WriteLine("category not found");
                return;
            }
            if (db.Categories.Any(c => c.ParentCategoryId == categoryId))
            {
                Console.WriteLine("category still has sub-categories");
                return;
            }

            db.Categories.Remove(category);
            db.SaveChanges();

            Console.WriteLine($"category {categoryId} deleted");
        }

        public static void DeleteCourseWithEnrollments(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);

            if (course == null) { 
                Console.WriteLine("course not found");
                return;
            }
            Console.WriteLine($"enrollments before delete {db.Enrollments.Count(e => e.CourseId == courseId)}");

            db.Courses.Remove(course);
            db.SaveChanges();

            /*
             enrollments were removed automatically because the relationship between
             course and enrollment is configured with DeleteBehavior.Cascade
            */
            Console.WriteLine($"enrollments after delete {db.Enrollments.Count(e => e.CourseId == courseId)}");
        }
    }
}
