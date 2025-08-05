using FunLearn.DTO;
using FunLearn.Helper;
using FunLearn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FunLearn.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly FunLearnContext _context;
        static List<string> signInError = new List<string>();
        static List<string> ResetError = new List<string>();
        static List<string> signUpError = new List<string>();
        public HomeController(IWebHostEnvironment webHostEnvironment, FunLearnContext context)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            var courses = _context.Courses.ToList();

            var innerjoin = from category in categories
                            join course in courses
                            on category.CategotyId equals course.CategoryId
                            select new CourseCategory
                            {
                                Course = course,
                                Category = category,
                            };
            ViewBag.Client    = _context.Users.Where(x => x.UserTypeId != 3).Count();
            ViewBag.Teacher   = _context.Users.Where(x=>x.UserTypeId == 3).Count();
            ViewBag.Courses    = _context.Courses.Count();
            ViewBag.Categiores = _context.Categories.Count();
            return View(Tuple.Create(innerjoin.ToList(), categories));
        }
        public IActionResult Login()
        {
            signInError.Clear();
            return View(signInError);
        }
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.Where(x => x.Email.Equals(username)
            && x.Password.Equals(password)).SingleOrDefault();
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", (int)user.UserId);
                HttpContext.Session.SetInt32("Role", (int)user.UserTypeId);
                if (user.UserTypeId == 1)
                {
                    return RedirectToAction("Index", "Student");
                }
                else if (user.UserTypeId == 2)
                {
                    return RedirectToAction("Index", "Partner");
                }
                else if (user.UserTypeId == 3)
                {
                    return RedirectToAction("Index", "Teacher");
                }
                else
                {
                    signInError.Add("You Don't have any Access to this site");
                }
            }
            signInError.Add("Wrong User Name Or Password");

            return View(signInError);
        }
        public IActionResult Register()
        {
            signUpError.Clear();
            return View(signUpError);
        }
        [HttpPost]
        public IActionResult Register(string firstname, string secondname, string lastname,string email, string phone
            , string password,int userTypeId)
        {
            if (!ValidationHelper.IsValidEmail(email))
            {
                signUpError.Add("User Correct Format for email");
            }
            //if (!ValidationHelper.IsValidPassword(password))
            //{
            //    signUpError.Add("Incorrect Password Format - Please Enter \n" +
            //        "3 character and 2 number and 1 symbol");
            //}
            if (!ValidationHelper.IsValidPhone(phone))
            {
                signUpError.Add("Please Use Valid Phone Number");
            }
            if (IsEmailExisit(email))
            {
                signUpError.Add("This Email Already Taken");
            }

            ViewBag.errors = signUpError;
            if (signUpError.Count > 0)
                return View(signUpError);
            User profile = new User();
            profile.UserId = _context.Users.Count() + 1;
            profile.FirstName = firstname;
            profile.SecondName = secondname;
            profile.LastName = lastname;
            profile.Email = email;
            profile.Phone = phone;
            profile.Password = password;
            profile.UserTypeId = userTypeId;
            _context.Add(profile);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult Courses()
        {
            var categories = _context.Categories.ToList();
            var courses = _context.Courses.ToList();

            var innerjoin = from category in categories
                            join course in courses
                            on category.CategotyId equals course.CategoryId
                            select new CourseCategory
                            {
                                Course = course,
                                Category = category,
                            };
            return View(Tuple.Create(innerjoin.ToList(), categories));
        }
        public IActionResult EnrollInCourse(int courseId)
        {
			var id = HttpContext.Session.GetInt32("UserId");
			if (id == null)
			{
                return RedirectToAction("Login");
            }
            else
            {
				ViewBag.CourseId = courseId;
                return View(_context.Users.Where(x=>x.ParentId == id).ToList());
			}
		}
        public IActionResult CourseDetails(int Id)
        {
			
			var categories = _context.Categories.ToList();
            var courses = _context.Courses.ToList();

            var innerjoin = from category in categories
                            join course in courses
                            on category.CategotyId equals course.CategoryId
                            where course.CourseId == Id
                            select new CourseCategory
                            {
                                Course = course,
                                Category = category,
                            };
            ViewBag.students = _context.StudentCourses.Where(x=>x.CourseId == Id).Count();
            ViewBag.contents = _context.Contents.Where(x => x.CourseId == Id).Count();
            var contentItems = _context.Contents.Where(x => x.CourseId == Id).ToList();
            foreach(var item in contentItems)
            {
                ViewBag.question += _context.Questions.Where(x => x.ContentId == item.ContentId).Count();
            }
           
            return View(innerjoin.FirstOrDefault());
        }

        #region Validation
        bool IsEmailExisit(string currentEmail)
        {
            var user = _context.Users.Where(x => x.Email == currentEmail).SingleOrDefault();

            if (user != null)
                return true;

            return false;
        }
        #endregion
    }
}
