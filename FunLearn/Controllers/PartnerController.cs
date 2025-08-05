using FunLearn.DTO;
using FunLearn.Models;
using Microsoft.AspNetCore.Mvc;

namespace FunLearn.Controllers
{
    public class PartnerController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly FunLearnContext _context;

        public PartnerController(IWebHostEnvironment webHostEnvironment, FunLearnContext context)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }
        public IActionResult Index()
        {
            int[] ints = new int[1] { 1};
            ints.Max(i => i);
            var conservations = _context.Conservations.Where(x => x.TeacherId == HttpContext.Session.GetInt32("UserId")).ToList();
            var parents = _context.Users.Where(x => x.UserTypeId == 3).ToList();
            var courses = _context.Courses.ToList();

            var innerJoin = from conservation in conservations
                            join parent in parents
                            on conservation.ParentId equals parent.UserId
                            join course in courses
                            on conservation.CourseId equals course.CourseId
                            select new ConservationUser
                            {
                                User = parent,
                                Conservation = conservation,
                                Course = course,
                            };

            var messages = 0;
            foreach (var item in conservations)
            {
                messages += _context.Messages.Where(x => x.ConservationId == item.ConservationId).Count();
            }
            //var childs = _context.Users.Where(x => x.UserTypeId == 1 && x.ParentId == HttpContext.Session.GetInt32("UserId")).Count();
            ViewBag.messageCount = messages;
            ViewBag.Courses = _context.Users.Where(x => x.ParentId == HttpContext.Session.GetInt32("UserId")).Count();
            return View(innerJoin.ToList());
        }

        public IActionResult MyCourses()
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
            return View(innerjoin.ToList());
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
                return View(_context.Users.Where(x => x.ParentId == id).ToList());
            }
        }
        [HttpPost]
        public IActionResult RegisterChildInCourse(int courseId, List<int> studentsId,string visa
            ,string code,string cardholder)
        {
            var course = _context.Courses.Where(x => x.CourseId == courseId).FirstOrDefault();
            if (course != null)
            {
                var payment = _context.Payments.Where(x=>x.VisaNumber == visa && x.Code ==code 
                && x.CardHolder == cardholder && x.ExpireDate >= DateTime.Now
                && x.Balance >= (studentsId.Count)*course.Price);
                if(payment != null)
                {
                    for (int i = 0; i < studentsId.Count; i++)
                    {
                        StudentCourse studentCourse = new StudentCourse();
                        studentCourse.StudentId = studentsId[i];
                        studentCourse.CourseId = courseId;
                        studentCourse.RegistrationDate = DateTime.Now;
                        _context.Add(studentCourse);
                        _context.SaveChanges();
                    }
                }
            }
            return RedirectToAction("MyChilds");
        }
        public IActionResult MyChilds()
        {
            var childs = _context.Users.Where(x => x.UserTypeId == 1 && x.ParentId == HttpContext.Session.GetInt32("UserId")).ToList();
            return View(childs);
        }
        public IActionResult MyChildsCourses(int Id)
        {
            var childs = _context.Users.Where(x => x.UserTypeId == 1 && x.ParentId == HttpContext.Session.GetInt32("UserId")).ToList();
            var courses = _context.Courses.ToList();
            var registrations = _context.StudentCourses.ToList();
            var innerjoin = from child in childs
                            join register in registrations
                            on child.UserId equals register.StudentId
                            join course in courses
                            on register.CourseId equals course.CourseId
                            where child.UserId == Id
                            select new ChildCourseDTO
                            {
                                Course = course,
                                Regstation=register,
                                Student=child
                            };
            return View(innerjoin.ToList());
        }
        public IActionResult GetChildProfileById(int studentId, int courseId)
        {
            var courses = _context.Courses.Where(x => x.CourseId == courseId).ToList();
            var registrations = _context.StudentCourses.ToList();
            var users = _context.Users.ToList();
            var innerjoin = from course in courses
                            join register in registrations
                            on course.CourseId equals register.CourseId
                            join student in users
                            on register.StudentId equals student.UserId
                            join parent in users
                            on student.ParentId equals parent.UserId
                            join teacher in users
                            on course.TeacherId equals teacher.UserId
                            where student.UserId == studentId
                            && course.CourseId == courseId
                            select new CourseParentStudentDetails
                            {
                                Course = course,
                                Parent = parent,
                                Student = student,
                                Regstation = register,
                                Teacher = teacher
                            };
            ViewBag.CourseStudentDetails = innerjoin.FirstOrDefault();
            var courseContent = _context.Contents.Where(x => x.CourseId == courseId).ToList();
            var contentType = _context.ContentTypes.ToList();
            var studentCompletedContent = _context.StudentContents.Where(x => x.StudentId == studentId).ToList();
            var innerCourseContent = from content in courseContent
                                     join type in contentType
                                     on content.ContentTypeId equals type.ContentTypeId
                                     select new CourseContentDTO
                                     {
                                         Content = content,
                                         ContentType = type
                                     };
            ViewBag.CourseContents = innerCourseContent.ToList();
            var innerStudentCourseContent = from content in courseContent
                                            join type in contentType
                                            on content.ContentTypeId equals type.ContentTypeId
                                            join studentContent in studentCompletedContent
                                            on content.ContentId equals studentContent.ContentId
                                            select new StudentCourseContentDTO
                                            {
                                                Content = content,
                                                ContentType = type,
                                                StudentContent = studentContent
                                            };
            ViewBag.StudentCourseContents = innerStudentCourseContent.ToList();
            return View();
        }
        public IActionResult CreateNewChild()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateNewChild(string firstname, string email, string phone, string password)
        {
            var id = HttpContext.Session.GetInt32("UserId");
            var user = _context.Users.Where(x => x.UserId == id).FirstOrDefault();
            User profile = new User();
            profile.UserId = _context.Users.Count() + 1;
            profile.FirstName = firstname;
            profile.SecondName = user.FirstName;
            profile.LastName = user.LastName;
            profile.Email = email;
            profile.Phone = phone;
            profile.Password = password;
            profile.UserTypeId = 1;
            profile.ParentId = user.UserId;
            _context.Add(profile);
            _context.SaveChanges();
            return RedirectToAction("MyChilds");
        }
        public IActionResult SendMessageForTeacher(int teacherId, int courseId)
        {
            ViewBag.TeacherId = teacherId;  
            ViewBag.CourseId = courseId;
            return View();
        }
        [HttpPost]
        public IActionResult SendMessageForTeacher(int teacherId,int courseId,string title,string body)
        {
            var conservation = _context.Conservations.Where(x => x.ParentId == HttpContext.Session.GetInt32("UserId")
            && x.CourseId == courseId && x.TeacherId == teacherId).FirstOrDefault();
            if(conservation == null)
            {
                Conservation conservation1 = new Conservation();
                conservation1.TeacherId = teacherId;
                conservation1.CourseId = courseId;
                conservation1.ParentId = HttpContext.Session.GetInt32("UserId");
                conservation1.CreationDate = DateTime.Now;
                _context.Add(conservation1);
                _context.SaveChanges();
                Message message = new Message();
                message.ConservationId = conservation1.ConservationId;
                message.Subject = title;
                message.Body = body;
                message.CreationDate = DateTime.Now;
                _context.Add(message);
                _context.SaveChanges();
            }
            else
            {
                Message message = new Message();
                message.ConservationId = conservation.ConservationId;
                message.Subject = title;
                message.Body = body;
                message.CreationDate = DateTime.Now;
                _context.Add(message);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                HttpContext.Session.Remove("UserId");
                HttpContext.Session.Remove("Role");
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
            return RedirectToAction("Index", "Home");
        }

    }
}
