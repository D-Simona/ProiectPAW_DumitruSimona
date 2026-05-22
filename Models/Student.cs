using System;
using System.Collections.Generic;
using System.Linq;

namespace ProiectPAW_DumitruSimona.Models
{
    /// <summary>
    /// Represents a Student in the Faculty Management System.
    /// Optimized for WinForms data binding, Entity Framework, and JSON serialization.
    /// </summary>
    public class Student
    {
        // ==================== PROPERTIES ====================
        public int Id { get; set; }
        public string? Nume { get; set; }
        public string? Prenume { get; set; }
        public string? Email { get; set; }
        public DateTime DataNasterii { get; set; }
        public int AnStudiuId { get; set; }

        // Navigation properties for Entity Framework
        public AnStudiu? AnStudiu { get; set; }
        public List<Disciplina> Discipline { get; set; } = new List<Disciplina>();

        // ==================== CONSTRUCTORS ====================

        /// <summary>
        /// Default parameterless constructor.
        /// Required for WinForms data binding, Entity Framework, and serialization.
        /// </summary>
        public Student()
        {
            Nume = string.Empty;
            Prenume = string.Empty;
            Email = string.Empty;
            DataNasterii = DateTime.Today;
            AnStudiuId = 0;
        }

        /// <summary>
        /// Constructor with all required parameters.
        /// Used when creating new students in the application.
        /// </summary>
        public Student(int id, string? nume, string? prenume, string? email, DateTime dataNasterii, int anStudiuId)
        {
            Id = id;
            Nume = nume ?? string.Empty;
            Prenume = prenume ?? string.Empty;
            Email = email ?? string.Empty;
            DataNasterii = dataNasterii;
            AnStudiuId = anStudiuId;
        }

        // ==================== METHODS ====================

        /// <summary>
        /// String representation for display and binding purposes.
        /// Format: "FirstName LastName (ID)"
        /// </summary>
        public override string ToString()
        {
            return $"{Prenume?.Trim()} {Nume?.Trim()} ({Id})".Trim();
        }

        /// <summary>
        /// Gets the full name of the student.
        /// </summary>
        public string GetFullName()
        {
            return $"{Prenume?.Trim()} {Nume?.Trim()}".Trim();
        }

        /// <summary>
        /// Gets the age of the student based on birth date.
        /// </summary>
        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - DataNasterii.Year;
            if (DataNasterii.Date > today.AddYears(-age))
                age--;
            return Math.Max(0, age);
        }

        /// <summary>
        /// Gets the total credits for all enrolled disciplines.
        /// </summary>
        public int GetTotalCredits()
        {
            return Discipline?.Sum(d => d.Credite) ?? 0;
        }

        /// <summary>
        /// Checks if student is enrolled in a specific discipline.
        /// </summary>
        public bool IsEnrolledIn(Disciplina discipline)
        {
            return Discipline?.Any(d => d.Id == discipline.Id) ?? false;
        }

        /// <summary>
        /// Enrolls the student in a discipline if not already enrolled.
        /// </summary>
        public bool Enroll(Disciplina discipline)
        {
            if (discipline == null || IsEnrolledIn(discipline))
                return false;

            Discipline?.Add(discipline);
            return true;
        }

        /// <summary>
        /// Removes the student's enrollment from a discipline.
        /// </summary>
        public bool Unenroll(Disciplina discipline)
        {
            if (discipline == null || !IsEnrolledIn(discipline))
                return false;

            return Discipline?.Remove(discipline) ?? false;
        }
    }
}