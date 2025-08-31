using CourseRegistration.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace CourseRegistration.Controllers
{
    public class LoginController : Controller
    {
        PracticeDBEntities1 db = new PracticeDBEntities1();
        // GET: Login
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string name, string password)
        {
            // Hash the input password
            password = GetMD5Hash(password);

            // Check if a student with the given name and hashed password exists
            var student = (from s in db.Students
                           where s.Name.Equals(name) &&
                           s.Password.Equals(password)
                           select s).SingleOrDefault();

            // If the student exists, set session variables and redirect to Registration index
            if(student != null)
            {
                Session["user"] = student;
                return RedirectToAction("Index", "Registration");
            }

            // If authentication fails, send back to login view and show error message
            TempData["error"] = "Invalid username or password";
            return View();
        }

        static string GetMD5Hash(string input)
        {
            // Create MD5 instance
            using (MD5 md5 = MD5.Create())
            {
                // Convert input string to byte array
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);

                // Compute MD5 hash
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert byte array to hexadecimal string
                StringBuilder sb = new StringBuilder();
                foreach (var b in hashBytes) sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }
    }
}