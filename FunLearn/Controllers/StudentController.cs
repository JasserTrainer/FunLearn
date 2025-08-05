using FunLearn.DTO;
using FunLearn.Models;
using Microsoft.AspNetCore.Mvc;

namespace FunLearn.Controllers
{
    public class StudentController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly FunLearnContext _context;

        public StudentController(IWebHostEnvironment webHostEnvironment, FunLearnContext context)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }
        public IActionResult Index()
        {
            var courses = _context.Courses.ToList();
            var registrations = _context.StudentCourses.Where(x => x.StudentId == HttpContext.Session.GetInt32("UserId")).ToList();
            var users = _context.Users.ToList();
            var innerjoin = from course in courses
                            join register in registrations
                            on course.CourseId equals register.CourseId
                            join student in users
                            on register.StudentId equals student.UserId
                            join parent in users
                            on student.ParentId equals parent.UserId
                            select new CourseStudentDetails
                            {
                                Course = course,
                                Parent = parent,
                                Student = student,
                                Regstation = register
                            };
            return View(innerjoin.ToList());
        }
        public IActionResult MyCourseProfile(int courseId)
        {
            courseId = courseId == 0 ? (int)HttpContext.Session.GetInt32("CourseId") : courseId;
            var id = HttpContext.Session.GetInt32("UserId");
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
                            where student.UserId == id
                            && course.CourseId == courseId
                            select new CourseStudentDetails
                            {
                                Course = course,
                                Parent = parent,
                                Student = student,
                                Regstation = register
                            };
            ViewBag.CourseStudentDetails = innerjoin.FirstOrDefault();
            var courseContent = _context.Contents.Where(x => x.CourseId == courseId).ToList();
            var contentType = _context.ContentTypes.ToList();
            var studentCompletedContent = _context.StudentContents.Where(x => x.StudentId == id).ToList();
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
        public IActionResult GetQuestions(int contentId)
        {
            if (HttpContext.Session.GetInt32("ContentId") != null)
            {
                int uid = (int)HttpContext.Session.GetInt32("ContentId");
                contentId = contentId == 0 ? uid : contentId;
            }

            var courseContent = _context.Contents.Where(x => x.ContentId == contentId).ToList();
            var contentType = _context.ContentTypes.ToList();
            var questions = _context.Questions.Where(x => x.ContentId == contentId).ToList();
            var innerCourseContent = from content in courseContent
                                     join type in contentType
                                     on content.ContentTypeId equals type.ContentTypeId
                                     join question in questions
                                     on content.ContentId equals question.ContentId
                                     select new CourseContentQuestionDTO
                                     {
                                         Content = content,
                                         ContentType = type,
                                         Question = question
                                     };
            return View(innerCourseContent.ToList());
        }

        public IActionResult GetGames(int contentId)
        {
            if (HttpContext.Session.GetInt32("ContentId") != null)
            {
                int uid = (int)HttpContext.Session.GetInt32("ContentId");
                contentId = contentId == 0 ? uid : contentId;
            }
            var courseContent = _context.Contents.Where(x => x.ContentId == contentId).ToList();
            var contentType = _context.ContentTypes.ToList();
            var questions = _context.Questions.Where(x => x.ContentId == contentId).ToList();
            var innerCourseContent = from content in courseContent
                                     join type in contentType
                                     on content.ContentTypeId equals type.ContentTypeId
                                     join question in questions
                                     on content.ContentId equals question.ContentId
                                     select new CourseContentQuestionDTO
                                     {
                                         Content = content,
                                         ContentType = type,
                                         Question = question
                                     };
            return View(innerCourseContent.ToList());
        }

        public IActionResult CompleteVideoContent(int contentId)
        {
            var content = _context.Contents.Where(x => x.ContentId == contentId).FirstOrDefault();
            if(!_context.StudentContents.Any(x => x.ContentId == contentId && x.StudentId == HttpContext.Session.GetInt32("UserId")))
            {
                StudentContent studentContent = new StudentContent();
                studentContent.ContentId = contentId;
                studentContent.StudentId = HttpContext.Session.GetInt32("UserId");
                studentContent.CompletedDateTime = DateTime.Now;
                _context.Add(studentContent);
                _context.SaveChanges();
            }
            HttpContext.Session.SetInt32("ContentId", contentId);
            return RedirectToAction("GetQuestions");
        }
        public IActionResult WatchDownloadContent(int contentId)
        {
            var content = _context.Contents.Where(x => x.ContentId == contentId).FirstOrDefault();
            if(content.ContentTypeId != 1)
            {
                if (!_context.StudentContents.Any(x => x.ContentId == contentId && x.StudentId == HttpContext.Session.GetInt32("UserId")))
                {
                    StudentContent studentContent = new StudentContent();
                    studentContent.ContentId = contentId;
                    studentContent.StudentId = HttpContext.Session.GetInt32("UserId");
                    studentContent.CompletedDateTime = DateTime.Now;
                    _context.Add(studentContent);
                    _context.SaveChanges();
                }

                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                var filePath = Path.Combine(uploadDir, content.AttachmentPath);

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found.");
                }

                var memory = new MemoryStream();
                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    stream.CopyTo(memory);
                }
                memory.Position = 0;

                return File(memory, "application/octet-stream", Path.GetFileName(filePath));
            }
            else
            {
               
                return View(content);
            }
        }

        [HttpPost]
        public IActionResult CreateStudentQuestionRecord(List<int> QuestionIds, List<string> Answers)
        {
            int? studentId = HttpContext.Session.GetInt32("UserId");
            int currentCourseId = 0;
            if (studentId == null)
            {
                // Handle case where student is not logged in
                return Unauthorized();
            }

            for (int i = 0; i < QuestionIds.Count; i++)
            {
                StudentQuestionAnswer questionAnswer = new StudentQuestionAnswer
                {
                    QuestionId = QuestionIds[i],
                    Answer = Answers[i],
                    StudentId = studentId.Value
                };
                var question = _context.Questions.Where(x => x.QuestionId == questionAnswer.QuestionId).FirstOrDefault();
                if (question.CorrectAnswer.Equals(questionAnswer.Answer))
                {
                    questionAnswer.IsCorrect = true;
                    questionAnswer.Mark = 1;
                }
                var content = _context.Contents.Where(x => x.ContentId == question.ContentId).FirstOrDefault();
                var course = _context.Courses.Where(x => x.CourseId == content.CourseId).FirstOrDefault();
                currentCourseId = course.CourseId;
                _context.Add(questionAnswer);
            }
            
            _context.SaveChanges();
            HttpContext.Session.SetInt32("CourseId", currentCourseId);
            return RedirectToAction("MyCourseProfile");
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
