using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FunLearn.Models;

public partial class FunLearnContext : DbContext
{
    public FunLearnContext()
    {
    }

    public FunLearnContext(DbContextOptions<FunLearnContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Conservation> Conservations { get; set; }

    public virtual DbSet<Content> Contents { get; set; }

    public virtual DbSet<ContentType> ContentTypes { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<StudentContent> StudentContents { get; set; }

    public virtual DbSet<StudentCourse> StudentCourses { get; set; }

    public virtual DbSet<StudentQuestionAnswer> StudentQuestionAnswers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserType> UserTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=JASSER\\SQLEXPRESS;Database=FunLearn;Integrated Security=False;Trusted_Connection=True; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategotyId);

            entity.ToTable("Category");

            entity.Property(e => e.Name)
                .HasMaxLength(1500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Conservation>(entity =>
        {
            entity.ToTable("Conservation");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.Course).WithMany(p => p.Conservations)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK_Conservation_Course");

            entity.HasOne(d => d.Parent).WithMany(p => p.ConservationParents)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Conservation_User1");

            entity.HasOne(d => d.Teacher).WithMany(p => p.ConservationTeachers)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK_Conservation_User");
        });

        modelBuilder.Entity<Content>(entity =>
        {
            entity.ToTable("Content");

            entity.Property(e => e.AttachmentPath)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.ContentLevel)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(1500)
                .IsUnicode(false);

            entity.HasOne(d => d.ContentType).WithMany(p => p.Contents)
                .HasForeignKey(d => d.ContentTypeId)
                .HasConstraintName("FK_Content_ContentType");
        });

        modelBuilder.Entity<ContentType>(entity =>
        {
            entity.ToTable("ContentType");

            entity.Property(e => e.Name)
                .HasMaxLength(1500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Course");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Image)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(1500)
                .IsUnicode(false);

            entity.HasOne(d => d.Category).WithMany(p => p.Courses)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_Course_Category");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Courses)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK_Course_User");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.ToTable("Message");

            entity.Property(e => e.Body)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Subject)
                .HasMaxLength(1500)
                .IsUnicode(false);

            entity.HasOne(d => d.Conservation).WithMany(p => p.Messages)
                .HasForeignKey(d => d.ConservationId)
                .HasConstraintName("FK_Message_Conservation");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payment");

            entity.Property(e => e.CardHolder)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.ExpireDate).HasColumnType("datetime");
            entity.Property(e => e.VisaNumber)
                .HasMaxLength(16)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("Question");

            entity.Property(e => e.Answer1)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Answer2)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Answer3)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Answer4)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.AudioPath)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.CorrectAnswer)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.ExerciseType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ImagePath)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Pair1)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Pair2)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.VideoPath)
                .HasMaxLength(1500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StudentContent>(entity =>
        {
            entity.ToTable("StudentContent");

            entity.Property(e => e.CompletedDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.Content).WithMany(p => p.StudentContents)
                .HasForeignKey(d => d.ContentId)
                .HasConstraintName("FK_StudentContent_Content");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentContents)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_StudentContent_User");
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.ToTable("StudentCourse");

            entity.Property(e => e.RegistrationDate).HasColumnType("datetime");

            entity.HasOne(d => d.Course).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK_StudentCourse_Course");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_StudentCourse_User");
        });

        modelBuilder.Entity<StudentQuestionAnswer>(entity =>
        {
            entity.ToTable("StudentQuestionAnswer");

            entity.Property(e => e.Answer)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Note)
                .HasMaxLength(1500)
                .IsUnicode(false);

            entity.HasOne(d => d.Question).WithMany(p => p.StudentQuestionAnswers)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_StudentQuestionAnswer_Question");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentQuestionAnswers)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_StudentQuestionAnswer_User");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.Email)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.ProfileImage)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.SecondName)
                .HasMaxLength(1500)
                .IsUnicode(false);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_User_User");

            entity.HasOne(d => d.UserType).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserTypeId)
                .HasConstraintName("FK_User_UserType");
        });

        modelBuilder.Entity<UserType>(entity =>
        {
            entity.ToTable("UserType");

            entity.Property(e => e.Name)
                .HasMaxLength(1500)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
