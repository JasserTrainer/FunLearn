using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? SecondName { get; set; }

    public string? LastName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string? ProfileImage { get; set; }

    public int? UserTypeId { get; set; }

    public int? ParentId { get; set; }

    public virtual ICollection<Conservation> ConservationParents { get; set; } = new List<Conservation>();

    public virtual ICollection<Conservation> ConservationTeachers { get; set; } = new List<Conservation>();

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<User> InverseParent { get; set; } = new List<User>();

    public virtual User? Parent { get; set; }

    public virtual ICollection<StudentContent> StudentContents { get; set; } = new List<StudentContent>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual ICollection<StudentQuestionAnswer> StudentQuestionAnswers { get; set; } = new List<StudentQuestionAnswer>();

    public virtual UserType? UserType { get; set; }
}
