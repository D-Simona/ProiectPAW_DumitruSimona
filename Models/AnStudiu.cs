using System;
using System.Collections.Generic;

namespace ProiectPAW_DumitruSimona.Models
{
    /// <summary>
    /// Represents an academic year (An de Studiu) with specialization and disciplines.
    /// Optimized for WinForms data binding, Entity Framework, and JSON serialization.
    /// </summary>
    public class AnStudiu
    {
        // ==================== PROPERTIES ====================
        public int Id { get; set; }
        public int NumarAn { get; set; }
        public string? Specializare { get; set; }
        public string? Descriere { get; set; }

        // Navigation properties for Entity Framework
        public List<Student> Studenti { get; set; } = new List<Student>();
        public List<Disciplina> Discipline { get; set; } = new List<Disciplina>();

        // ==================== CONSTRUCTORS ====================

        /// <summary>
        /// Default parameterless constructor.
        /// Required for WinForms data binding, Entity Framework, and serialization.
        /// </summary>
        public AnStudiu()
        {
            NumarAn = 1;
            Specializare = string.Empty;
            Descriere = string.Empty;
        }

        /// <summary>
        /// Constructor with all required parameters.
        /// Used when creating new study years in the application.
        /// </summary>
        public AnStudiu(int id, int numarAn, string? specializare, string? descriere)
        {
            Id = id;
            NumarAn = numarAn;
            Specializare = specializare ?? string.Empty;
            Descriere = descriere ?? string.Empty;
        }

        // ==================== METHODS ====================

        /// <summary>
        /// String representation for ComboBox and display purposes.
        /// </summary>
        public override string ToString()
        {
            return $"Year {NumarAn} - {Specializare}";
        }

        /// <summary>
        /// Gets the display text for the study year.
        /// </summary>
        public string GetDisplayText()
        {
            return $"{NumarAn}. {Specializare}";
        }
    }
}
