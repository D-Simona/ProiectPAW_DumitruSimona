using System;
using System.Collections.Generic;

namespace ProiectPAW_DumitruSimona.Models
{
    /// <summary>
    /// Represents a Discipline (Subject/Course) in the Faculty Management System.
    /// Optimized for WinForms data binding, Entity Framework, and JSON serialization.
    /// </summary>
    public class Disciplina
    {
        // ==================== PROPERTIES ====================
        public int Id { get; set; }
        public string? Denumire { get; set; }
        public int Credite { get; set; }
        public int Semestru { get; set; }
        public int AnStudiuId { get; set; }

        // Navigation properties for Entity Framework
        public AnStudiu? AnStudiu { get; set; }
        public List<Student> Studenti { get; set; } = new List<Student>();
        public object Descriere { get; internal set; }

        // ==================== CONSTRUCTORS ====================

        /// <summary>
        /// Default parameterless constructor.
        /// Required for WinForms data binding, Entity Framework, and serialization.
        /// </summary>
        public Disciplina()
        {
            Denumire = string.Empty;
            Credite = 0;
            Semestru = 1;
            AnStudiuId = 0;
        }

        /// <summary>
        /// Constructor with all required parameters.
        /// Used when creating new disciplines in the application.
        /// </summary>
        public Disciplina(int id, string? denumire, int credite, int semestru, int anStudiuId)
        {
            Id = id;
            Denumire = denumire ?? string.Empty;
            Credite = credite;
            Semestru = semestru;
            AnStudiuId = anStudiuId;
        }

        // ==================== METHODS ====================

        /// <summary>
        /// String representation for display and binding purposes.
        /// Format: "DisciplineName (Credits credits)"
        /// </summary>
        public override string ToString()
        {
            return $"{Denumire?.Trim()} ({Credite} credits)";
        }

        /// <summary>
        /// Gets the display text for the discipline with semester info.
        /// </summary>
        public string GetDisplayText()
        {
            return $"{Denumire?.Trim()} - Sem {Semestru}, {Credite} cr";
        }

        /// <summary>
        /// Gets a detailed display text including year and semester.
        /// </summary>
        public string GetDetailedText()
        {
            return $"{Denumire?.Trim()} (Year {AnStudiuId}, Sem {Semestru}, {Credite} cr)";
        }
    }
}