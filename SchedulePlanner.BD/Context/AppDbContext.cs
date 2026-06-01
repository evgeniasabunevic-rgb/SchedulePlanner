using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Entities;

namespace SchedulePlanner.BD.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<TeacherFreeHour> TeacherFreeHours { get; set; }
    // DbSet для всех таблиц (TeacherFreeHour временно удалён)
    public DbSet<User> Users { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Classroom> Classrooms { get; set; }
    public DbSet<Discipline> Disciplines { get; set; }
    public DbSet<GroupDiscipline> GroupDisciplines { get; set; }
    public DbSet<Schedule> Schedule { get; set; }
    public DbSet<TimeSlot> TimeSlots { get; set; }
    public DbSet<ScheduleChangeLog> ScheduleChangeLog { get; set; }
    // TeacherFreeHour временно удалён до исправления
    public DbSet<Grade> Grades { get; set; }
    public DbSet<GradeType> GradeTypes { get; set; }
    public DbSet<ImportantDate> ImportantDates { get; set; }
    public DbSet<AcademicCalendar> AcademicCalendars { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка таблицы Schedule
        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId);
            entity.HasOne(e => e.Group).WithMany().HasForeignKey(e => e.GroupId);
            entity.HasOne(e => e.Teacher).WithMany().HasForeignKey(e => e.TeacherId);
            entity.HasOne(e => e.Classroom).WithMany().HasForeignKey(e => e.ClassroomId);
            entity.HasOne(e => e.TimeSlot).WithMany().HasForeignKey(e => e.TimeSlotId);
            entity.HasOne(e => e.GroupDiscipline).WithMany().HasForeignKey(e => e.GroupDisciplineId);
        });

        modelBuilder.Entity<TeacherFreeHour>(entity =>
        {
            entity.HasKey(e => e.FreeHourId);
            entity.HasOne(e => e.Teacher).WithMany().HasForeignKey(e => e.TeacherId);
            entity.HasOne(e => e.TimeSlot).WithMany().HasForeignKey(e => e.TimeSlotId);
        });

        // Настройка таблицы Grades
        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId);
            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId);
            entity.HasOne(e => e.Schedule).WithMany().HasForeignKey(e => e.ScheduleId);
            entity.HasOne(e => e.Teacher).WithMany().HasForeignKey(e => e.TeacherId);
            entity.HasOne(e => e.GradeType).WithMany().HasForeignKey(e => e.GradeTypeId);
        });

        // Настройка таблицы Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.HasOne(e => e.Group).WithMany().HasForeignKey(e => e.GroupId);
        });

        // Настройка таблицы ImportantDates
        modelBuilder.Entity<ImportantDate>(entity =>
        {
            entity.HasKey(e => e.DateId);
            entity.HasOne(e => e.Group).WithMany().HasForeignKey(e => e.GroupId);
        });

        // Настройка таблицы AcademicCalendar
        modelBuilder.Entity<AcademicCalendar>(entity =>
        {
            entity.HasKey(e => e.CalendarId);
        });

        // Настройка таблицы GroupDiscipline
        modelBuilder.Entity<GroupDiscipline>(entity =>
        {
            entity.HasKey(e => e.GroupDisciplineId);
            entity.HasOne(e => e.Group).WithMany().HasForeignKey(e => e.GroupId);
            entity.HasOne(e => e.Discipline).WithMany().HasForeignKey(e => e.DisciplineId);
            entity.HasOne(e => e.Teacher).WithMany().HasForeignKey(e => e.TeacherId);
        });
    }
}