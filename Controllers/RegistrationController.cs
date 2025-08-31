using CourseRegistration.Auth;
using CourseRegistration.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CourseRegistration.Controllers
{
    public class RegistrationController : Controller
    {
        PracticeDBEntities1 db = new PracticeDBEntities1();
        // GET: Registration
        [HttpGet]
        [Logged]
        public ActionResult Index()
        {
            //var user = (Student)Session["user"];
            var courses = db.Courses.ToList();
            return View(courses);
        }

        [HttpPost]
        [Logged]
        public ActionResult Index(int[] SelectedCourses)
        {
            var courses = db.Courses.ToList();
            var user = (Student)Session["user"];

            if (SelectedCourses.Length > 5)
            {
                ViewBag.Error = "You can select up to 5 courses only";
                return View(courses);
            }
            foreach (var courseId in SelectedCourses)
            {
                var course = db.Courses.Find(courseId);
                if (course.Count >= 10)
                {
                    ViewBag.Error = "Course " + course.Name + " is full";
                    return View(courses);
                }
                else
                {
                    course.Count++;
                    var registration = new Registration
                    {
                        CourseId = courseId,
                        StudentId = user.Id
                    };
                    db.Registrations.Add(registration);
                }

            }
            var student = db.Students.Find(user.Id);
            student.CourseCount = SelectedCourses.Length;

            db.SaveChanges();
            return View(courses);
        }
    }
}