using FunLearn.DTO;
using FunLearn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace FunLearn.Controllers
{
    public class TeacherController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly FunLearnContext _context;

        public TeacherController(IWebHostEnvironment webHostEnvironment, FunLearnContext context)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }


        #region Main Course
        public IActionResult Index()
        {
            var conservations = _context.Conservations.Where(x => x.TeacherId == HttpContext.Session.GetInt32("UserId")).ToList();
            var parents = _context.Users.Where(x => x.UserTypeId == 2).ToList();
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
            ViewBag.Courses = _context.Courses.Where(x => x.TeacherId == HttpContext.Session.GetInt32("UserId")).Count();
            return View(innerJoin.ToList());
        }

        
        public IActionResult MyCourses()
        {
            var categories = _context.Categories.ToList();
            var courses = _context.Courses.Where(x => x.TeacherId == HttpContext.Session.GetInt32("UserId")).ToList();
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
        public IActionResult CreateCourse()
        {
            return View(_context.Categories.ToList());
        }
        [HttpPost]
        public async Task<IActionResult> CreateCourse(string title, string description, double price, int categoryId, IFormFile image)
        {
            String wRootPath = _webHostEnvironment.WebRootPath;
            String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
            var path1 = Path.Combine(wRootPath + "/uploads", fileName);

            using (var filestream = new FileStream(path1, FileMode.Create))
            {
                await image.CopyToAsync(filestream);
            }
            Course course = new Course()
            {
                Title = title,
                Description = description,
                Price = price,
                Image = fileName,
                CategoryId = categoryId,
                TeacherId = HttpContext.Session.GetInt32("UserId"),
                CreationDate = DateTime.Now,
            };
            await _context.AddAsync(course);
            await _context.SaveChangesAsync();
            return RedirectToAction("MyCourses");
        }
        public IActionResult UpdateCourse(int id)
        {
            var course = _context.Courses.Where(x => x.CourseId == id).FirstOrDefault();
            return View(Tuple.Create(course, _context.Categories.ToList()));
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCourse(int Id, string title, string description, double price, int categoryId, IFormFile image)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(x => x.CourseId == Id);
            if (course != null)
            {
                if (image != null)
                {
                    String wRootPath = _webHostEnvironment.WebRootPath;
                    String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                    var path1 = Path.Combine(wRootPath + "/uploads", fileName);

                    using (var filestream = new FileStream(path1, FileMode.Create))
                    {
                        await image.CopyToAsync(filestream);
                    }
                    course.Image = fileName;

                }
                course.Title = title;
                course.Description = description;
                course.Price = price;
                course.CategoryId = categoryId;
                _context.Update(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("MyCourses");

        }
        #endregion

        #region Course Content Management

        public IActionResult GetCourseContentById(int Id)
        {
            if (HttpContext.Session.GetInt32("courseId") != null)
                Id = Id == 0 ? (int)HttpContext.Session.GetInt32("courseId") : Id;
            var courseContent = _context.Contents.Where(x => x.CourseId == Id).ToList();
            var contentType = _context.ContentTypes.ToList();
            var innerCourseContent = from content in courseContent
                                     join type in contentType
                                     on content.ContentTypeId equals type.ContentTypeId
                                     select new CourseContentDTO
                                     {
                                         Content = content,
                                         ContentType = type
                                     };
            ViewBag.courseId = Id;
            return View(innerCourseContent.ToList());
        }

        public IActionResult CreateCourseContent(int Id)
        {
            ViewBag.courseId = Id;
            return View(_context.ContentTypes.ToList());
        }
        [HttpPost]
        public async Task<IActionResult> CreateCourseContent(int courseId, string title,
           string description, string level, bool isHaveQuestion, bool isFree
           , int questionCount, int contentTypeId, IFormFile file)
        {
            HttpContext.Session.SetInt32("courseId", courseId);
            string attachment = "";
            if (file != null)
            {
                String wRootPath = _webHostEnvironment.WebRootPath;
                String fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var path1 = Path.Combine(wRootPath + "/uploads", fileName);

                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await file.CopyToAsync(filestream);
                    attachment = fileName;
                }
            }

            //if (contentId == null)
            //{
            Content subject = new Content()
            {
                CourseId = courseId,
                Title = title,
                Description = description,
                ContentLevel = level,
                IsHaveQuestion = isHaveQuestion,
                IsFree = isFree,
                QuestionCount = questionCount,
                ContentTypeId = contentTypeId,
                ContentSerial = _context.Contents.Where(x => x.CourseId == courseId).Count() + 1,
                AttachmentPath = attachment
            };
            _context.Add(subject);
            _context.SaveChanges();
            return RedirectToAction("GetCourseContentById");
            //}
            /*else
            {
                var content = _context.Contents.Where(x => x.ContentId == contentId).FirstOrDefault();
                if (content != null)
                {
                    content.Title = title;
                    content.Description = description;
                    content.ContentLevel = level;
                    content.IsHaveQuestion = isHaveQuestion;
                    content.IsFree = isFree;
                    content.QuestionCount = questionCount;
                    content.ContentTypeId = contentTypeId;
                    content.AttachmentPath = attachment;
                    _context.Update(content);
                    _context.SaveChanges();
                }
                return View("GetCourseContentById");
            }*/
        }


        public IActionResult UpdateCourseContent(int Id)
        {
            var content = _context.Contents.Where(x => x.ContentId == Id).FirstOrDefault();
            return View(Tuple.Create(content, _context.ContentTypes.ToList()));
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCourseContent(int contentId, int courseId, string title,
           string description, string level, bool isHaveQuestion, bool isFree
           , int questionCount, int contentTypeId, IFormFile file)
        {
            HttpContext.Session.SetInt32("courseId", courseId);
            string attachment = "";
            if (file != null)
            {
                String wRootPath = _webHostEnvironment.WebRootPath;
                String fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var path1 = Path.Combine(wRootPath + "/uploads", fileName);

                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await file.CopyToAsync(filestream);
                    attachment = fileName;
                }
            }
            var content = _context.Contents.Where(x => x.ContentId == contentId).FirstOrDefault();
            if (content != null)
            {
                content.Title = title;
                content.Description = description;
                content.ContentLevel = level;
                content.IsHaveQuestion = isHaveQuestion;
                content.IsFree = isFree;
                content.QuestionCount = questionCount;
                content.ContentTypeId = contentTypeId;
                content.AttachmentPath = attachment;
                _context.Update(content);
                _context.SaveChanges();
            }
            return View("GetCourseContentById");
        }

        #endregion

        #region Manage Question Content

        public IActionResult GetContentQuestionById(int Id)
        {
            if (HttpContext.Session.GetInt32("contentId") != null)
                Id = Id == 0 ? (int)HttpContext.Session.GetInt32("contentId") : Id;
            var courseContent = _context.Contents.Where(x => x.ContentId == Id).ToList();
            var contentType = _context.ContentTypes.ToList();
            var questions = _context.Questions.Where(x => x.ContentId == Id).ToList();
            var innerCourseContent = from content in courseContent
                                     join question in questions
                                     on content.ContentId equals question.ContentId
                                     select new CourseContentQuestionDTO
                                     {
                                         Content = content,
                                         //ContentType = type,
                                         Question = question
                                     };
            ViewBag.contentId = Id;
            return View(innerCourseContent.ToList());
        }
        public IActionResult CreateQuestionForContent(int Id)
        {
            ViewBag.contentId = Id;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateQuestionForContent(int contentId
            , string title, string type, string description, bool isMultiple, string? answer1
            , string? answer2, string? answer3, string? answer4
            , IFormFile file, int corrcetIndex,string pair1,string pair2)
        {
            HttpContext.Session.SetInt32("contentId", contentId);
            string attachment = "";
            if (file != null)
            {
                string wRootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var path1 = Path.Combine(wRootPath + "/uploads", fileName);

                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await file.CopyToAsync(filestream);
                    attachment = fileName;
                }
            }
            Question question = new Question();
            question.ContentId = contentId;
            question.Title = title;
            question.Description = description;
            question.IsMultipleChoice = isMultiple;
            question.Answer1 = answer1;
            question.Answer2 = answer2;
            question.Answer3 = answer3;
            question.Answer4 = answer4;

            if (corrcetIndex == 0)
                question.CorrectAnswer = answer1;
            if (corrcetIndex == 1)
                question.CorrectAnswer = answer2;
            if (corrcetIndex == 2)
                question.CorrectAnswer = answer3;
            if (corrcetIndex == 3)
                question.CorrectAnswer = answer4;
            if (type == "video")
            {
                question.VideoPath = attachment;
            }
            else if (type == "audio")
            {
                question.AudioPath = attachment;
            }
            else if (type == "image")
            {
                question.ImagePath = attachment;
            }
            if(type == "MatchingImage")
            {
                question.Pair1 = pair1;
                question.Pair2 = pair2;
            }
            _context.Add(question);
            _context.SaveChanges();
            return RedirectToAction("GetContentQuestionById");
        }
        public IActionResult UpdateQuestionForContent2(int Id)
        {
            ViewBag.questionId = Id;
            var question = _context.Questions.Where(x => x.QuestionId == Id).FirstOrDefault();
            return View(question);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateQuestionForContent(int questionId, int contentId
    , string title, string type, string description, bool isMultiple, string? answer1
    , string? answer2, string? answer3, string? answer4
    , IFormFile file, int corrcetIndex)
        {
            HttpContext.Session.SetInt32("contentId", contentId);
            string attachment = "";
            if (file != null)
            {
                String wRootPath = _webHostEnvironment.WebRootPath;
                String fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var path1 = Path.Combine(wRootPath + "/uploads", fileName);

                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await file.CopyToAsync(filestream);
                    attachment = fileName;
                }
            }
            var question = _context.Questions.Where(x => x.QuestionId == questionId).FirstOrDefault();
            if (question != null)
            {
                question.ContentId = contentId;
                question.Title = title;
                question.Description = description;
                question.IsMultipleChoice = isMultiple;
                question.Answer1 = answer1;
                question.Answer2 = answer2;
                question.Answer3 = answer3;
                question.Answer4 = answer4;
                if (corrcetIndex == 0)
                    question.CorrectAnswer = answer1;
                if (corrcetIndex == 1)
                    question.CorrectAnswer = answer2;
                if (corrcetIndex == 2)
                    question.CorrectAnswer = answer3;
                if (corrcetIndex == 3)
                    question.CorrectAnswer = answer4;
                if (type == "video")
                {
                    question.VideoPath = attachment;
                }
                else if (type == "audio")
                {
                    question.AudioPath = attachment;
                }
                else if (type == "image")
                {
                    question.ImagePath = attachment;
                }
                _context.Update(question);
                _context.SaveChanges();
            }
            return RedirectToAction("GetContentQuestionById");
        }


        #endregion

        #region Course Content

        public IActionResult GetStudentByCourseId(int Id)
        {
            var courses = _context.Courses.Where(x => x.CourseId == Id).ToList();
            var registrations = _context.StudentCourses.ToList();
            var users = _context.Users.ToList();
            var innerjoin = from course in courses
                            join register in registrations
                            on course.CourseId equals register.CourseId
                            join student in users
                            on register.StudentId equals student.UserId
                            join parent in users
                            on student.ParentId equals parent.UserId
                            where course.CourseId == Id
                            select new CourseStudentDetails
                            {
                                Course = course,
                                Parent = parent,
                                Student = student,
                                Regstation = register
                            };
            return View(innerjoin.ToList());
        }

        public IActionResult GetPartnerMessagesByCourseId(int courseId)
        {
            var conservations = _context.Conservations.Where(x => x.ParentId == HttpContext.Session.GetInt32("UserId")).ToList();
            var teachers = _context.Users.Where(x => x.UserTypeId == 2);
            var courses = _context.Courses.Where(x => x.CourseId == courseId).ToList();
            var messages = _context.Messages.ToList();
            var innerJoin = from conservation in conservations
                            join teacher in teachers
                            on conservation.TeacherId equals teacher.UserId
                            join course in courses
                            on conservation.CourseId equals course.CourseId
                            join message in messages
                            on conservation.ConservationId equals message.ConservationId
                            where conservation.CourseId == courseId
                            select new ConservationMessageUserDTO
                            {
                                User = teacher,
                                Conservation = conservation,
                                Course = course,
                                Message = message
                            };
            return View(innerJoin.ToList());
        }

        public IActionResult ManageStudentProfileInCourse(int studentId, int courseId)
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
                            where student.UserId == studentId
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

        public IActionResult GetStudentEvaluateById(int Id)
        {
            return View();
        }
        public IActionResult CreateUpdateStudentEvaluate()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateUpdateStudentEvaluate(int? evaluateId, bool isCorrect, string note
            , double mark, int? studentId, int? questionId)
        {
            if (evaluateId == null)
            {
                StudentQuestionAnswer evaluate = new StudentQuestionAnswer();
                evaluate.StudentId = studentId;
                evaluate.QuestionId = questionId;
                evaluate.IsCorrect = isCorrect;
                evaluate.Note = note;
                evaluate.Mark = mark;
                _context.Add(evaluate);
                _context.SaveChanges();
                return RedirectToAction("GetContentQuestionById");
            }
            else
            {
                var evaluate = _context.StudentQuestionAnswers.Where(x => x.StudentQuestionAnswerId == evaluateId).FirstOrDefault();
                if (evaluate != null)
                {
                    evaluate.StudentId = studentId;
                    evaluate.QuestionId = questionId;
                    evaluate.IsCorrect = isCorrect;
                    evaluate.Note = note;
                    evaluate.Mark = mark;
                    _context.Update(evaluate);
                    _context.SaveChanges();
                }
                return RedirectToAction("GetStudentEvaluateById");
            }

        }
        #endregion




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
