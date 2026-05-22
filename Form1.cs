using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ProiectPAW_DumitruSimona.Models;

namespace ProiectPAW_DumitruSimona
{
    public partial class MainForm : Form
    {
        private const string DATABASE_CONNECTION_STRING = "Data Source=faculty.db";

        private BindingList<Student> bindingListStudenti = new BindingList<Student>();
        private BindingList<AnStudiu> bindingListAniStudiu = new BindingList<AnStudiu>();
        private BindingList<Disciplina> bindingListDiscipline = new BindingList<Disciplina>();
        private BindingSource bindingSourceStudents = new BindingSource();
        private BindingSource bindingSourceDisciplines = new BindingSource();

        private List<Student> students = new List<Student>();
        private List<AnStudiu> aniStudiu = new List<AnStudiu>();
        private int nextStudentId = 1;
        private int nextStudyYearId = 1;
        private int nextDisciplineId = 1;

        private PrintDocument printDocument = new PrintDocument();
        private string currentReportText = string.Empty;
        private bool isLoadingEnrollmentData = false;
        private bool isLoadingDisciplineDetails = false;
        private bool isLoadingStudyYearDetails = false;


        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadAllDataFromDatabase();

                InitializeStudentsTab();
                InitializeStudyYearsTab();
                InitializeDisciplinesTab();
                InitializeEnrollmentsTab();
                InitializeReportsStatisticsTab();

                tsBtnAdd.Click += TsBtnAdd_Click!;
                tsBtnEdit.Click += TsBtnEdit_Click!;
                tsBtnDelete.Click += TsBtnDelete_Click!;
                tsBtnSave.Click += TsBtnSave_Click!;
                tsBtnRefresh.Click += TsBtnRefresh_Click!;

                MessageBox.Show(
                    "Database loaded successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading database: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadAllDataFromDatabase()
        {
            try
            {
                bindingListStudenti.Clear();
                bindingListAniStudiu.Clear();
                bindingListDiscipline.Clear();
                students.Clear();
                aniStudiu.Clear();

                LoadStudyYearsFromDatabase();
                LoadDisciplinesFromDatabase();
                LoadStudentsFromDatabase();
                LoadEnrollmentsFromDatabase(); 

                nextStudentId = (bindingListStudenti.Count > 0 ? bindingListStudenti.Max(s => s.Id) : 0) + 1;
                nextStudyYearId = (bindingListAniStudiu.Count > 0 ? bindingListAniStudiu.Max(a => a.Id) : 0) + 1;
                nextDisciplineId = (bindingListDiscipline.Count > 0 ? bindingListDiscipline.Max(d => d.Id) : 0) + 1;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading all data from database: {ex.Message}", ex);
            }
        }

        private void LoadStudyYearsFromDatabase()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = "SELECT Id, NumarAn, Specializare, Descriere FROM AniStudiu ORDER BY NumarAn";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var anStudiu = new AnStudiu
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    NumarAn = Convert.ToInt32(reader["NumarAn"]),
                                    Specializare = reader["Specializare"]?.ToString() ?? string.Empty,
                                    Descriere = reader["Descriere"]?.ToString() ?? string.Empty
                                };
                                bindingListAniStudiu.Add(anStudiu);
                                aniStudiu.Add(anStudiu);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading study years from database: {ex.Message}", ex);
            }
        }

        private void LoadStudentsFromDatabase()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = "SELECT Id, Prenume, Nume, Email, DataNasterii, AnStudiuId FROM Students ORDER BY Id";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string? dateStr = reader["DataNasterii"]?.ToString();
                                DateTime birthDate = DateTime.Today;
                                if (!string.IsNullOrEmpty(dateStr) && DateTime.TryParse(dateStr, out DateTime parsedDate))
                                {
                                    birthDate = parsedDate;
                                }

                                var student = new Student
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Prenume = reader["Prenume"]?.ToString() ?? string.Empty,
                                    Nume = reader["Nume"]?.ToString() ?? string.Empty,
                                    Email = reader["Email"]?.ToString() ?? string.Empty,
                                    DataNasterii = birthDate,
                                    AnStudiuId = Convert.ToInt32(reader["AnStudiuId"]),
                                    Discipline = new List<Disciplina>()
                                };
                                bindingListStudenti.Add(student);
                                students.Add(student);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading students from database: {ex.Message}", ex);
            }
        }

        private void LoadDisciplinesFromDatabase()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = "SELECT Id, Denumire, Credite, Semestru, AnStudiuId FROM Discipline ORDER BY AnStudiuId, Semestru";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var disciplina = new Disciplina
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Denumire = reader["Denumire"]?.ToString() ?? string.Empty,
                                    Credite = Convert.ToInt32(reader["Credite"]),
                                    Semestru = Convert.ToInt32(reader["Semestru"]),
                                    AnStudiuId = Convert.ToInt32(reader["AnStudiuId"])
                                };
                                bindingListDiscipline.Add(disciplina);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading disciplines from database: {ex.Message}", ex);
            }
        }

        private void LoadEnrollmentsFromDatabase()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = @"
                        SELECT sd.StudentiId, d.Id, d.Denumire, d.Credite, d.Semestru, d.AnStudiuId
                        FROM StudentDiscipline sd
                        INNER JOIN Discipline d ON sd.DisciplineId = d.Id
                        ORDER BY sd.StudentiId";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int studentId = Convert.ToInt32(reader["StudentiId"]);
                                var student = bindingListStudenti.FirstOrDefault(s => s.Id == studentId);
                                
                                if (student != null)
                                {
                                    var disciplina = new Disciplina
                                    {
                                        Id = Convert.ToInt32(reader["Id"]),
                                        Denumire = reader["Denumire"]?.ToString() ?? string.Empty,
                                        Credite = Convert.ToInt32(reader["Credite"]),
                                        Semestru = Convert.ToInt32(reader["Semestru"]),
                                        AnStudiuId = Convert.ToInt32(reader["AnStudiuId"])
                                    };
                                
                                    if (!student.Discipline.Any(d => d.Id == disciplina.Id))
                                    {
                                        student.Discipline.Add(disciplina);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading enrollments from database: {ex.Message}", ex);
            }
        }

        private void RefreshAllBindings()
        {
            try
            {
                if (bindingSourceStudents != null)
                {
                    bindingSourceStudents.DataSource = bindingListStudenti;
                }

                if (bindingSourceDisciplines != null)
                {
                    bindingSourceDisciplines.DataSource = bindingListDiscipline;
                }

                if (comboBox1 != null)
                {
                    comboBox1.DataSource = new BindingSource(bindingListAniStudiu, string.Empty);
                    comboBox1.DisplayMember = "Specializare";
                    comboBox1.ValueMember = "Id";
                }

                if (cmbDisciplineYear != null)
                {
                    cmbDisciplineYear.DataSource = new BindingSource(bindingListAniStudiu, string.Empty);
                    cmbDisciplineYear.DisplayMember = "Specializare";
                    cmbDisciplineYear.ValueMember = "Id";
                }

                if (dgv != null)
                {
                    dgv.DataSource = bindingSourceStudents;
                }

                if (dgvStudyYears != null)
                {
                    dgvStudyYears.DataSource = bindingListAniStudiu;
                }

                if (dgvDisciplines != null)
                {
                    dgvDisciplines.DataSource = bindingListDiscipline;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error refreshing bindings: {ex.Message}", ex);
            }
        }


        private void InitializeStudentsTab()
        {
            ConfigureStudentsDataGridView();
            RefreshAllBindings();

            if (dateTimePicker1 != null)
            {
                dateTimePicker1.Format = DateTimePickerFormat.Short;
                dateTimePicker1.MaxDate = DateTime.Today;
            }

            btnAddStudent.Click += (s, e) => HandleAddStudent();
            btnUpdateStudent.Click += (s, e) => HandleUpdateStudent();
            btnDeleteStudent.Click += (s, e) => HandleDeleteStudent();
            btnClearStudent.Click += (s, e) => ClearCurrentTabInputs();
            dgv.SelectionChanged += (s, e) => PopulateStudentFields();
        }

        private void ConfigureStudentsDataGridView()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prenume",
                HeaderText = "First Name",
                Width = 150
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nume",
                HeaderText = "Last Name",
                Width = 150
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email",
                Width = 200
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataNasterii",
                HeaderText = "Birth Date",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AnStudiuId",
                HeaderText = "Study Year",
                Width = 100
            });
        }

        private void HandleAddStudent()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Please enter student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox1.SelectedValue == null || !(comboBox1.SelectedValue is int anStudiuId))
                {
                    MessageBox.Show("Please select a valid study year.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newStudent = new Student
                {
                    Prenume = textBox1.Text,
                    Nume = textBox2.Text,
                    Email = textBox3.Text,
                    DataNasterii = dateTimePicker1.Value,
                    AnStudiuId = anStudiuId,
                    Discipline = new List<Disciplina>()
                };

                InsertStudentToDatabase(newStudent);
                LoadAllDataFromDatabase();
                RefreshAllBindings();
                ClearCurrentTabInputs();

                MessageBox.Show("Student added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleUpdateStudent()
        {
            try
            {
                var student = GetSelectedStudent();
                if (student == null)
                {
                    MessageBox.Show("Please select a student to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                student.Prenume = textBox1.Text;
                student.Nume = textBox2.Text;
                student.Email = textBox3.Text;
                student.DataNasterii = dateTimePicker1.Value;
                student.AnStudiuId = comboBox1.SelectedValue is int id ? id : student.AnStudiuId;

                UpdateStudentInDatabase(student);
                bindingListStudenti.ResetBindings();

                MessageBox.Show("Student updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleDeleteStudent()
        {
            try
            {
                var student = GetSelectedStudent();
                if (student == null)
                {
                    MessageBox.Show("Please select a student to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to delete {student.GetFullName()}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    DeleteStudentFromDatabase(student.Id);
                    bindingListStudenti.Remove(student);
                    students.Remove(student);
                    ClearCurrentTabInputs();
                    RefreshAllBindings();

                    MessageBox.Show("Student deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateStudentFields()
        {
            var student = GetSelectedStudent();
            if (student != null)
            {
                textBox1.Text = student.Prenume;
                textBox2.Text = student.Nume;
                textBox3.Text = student.Email;
                dateTimePicker1.Value = student.DataNasterii;

                int yearIndex = aniStudiu.FindIndex(a => a.Id == student.AnStudiuId);
                if (yearIndex >= 0)
                    comboBox1.SelectedIndex = yearIndex;
            }
        }


        private void InitializeStudyYearsTab()
        {
            ConfigureStudyYearsDataGridView();
            RefreshAllBindings();

            btnAddYear.Click += (s, e) => HandleAddStudyYear();
            btnUpdateYear.Click += (s, e) => HandleUpdateStudyYear();
            btnDeleteYear.Click += (s, e) => HandleDeleteStudyYear();
            btnClearYear.Click += (s, e) => ClearCurrentTabInputs();
            dgvStudyYears.SelectionChanged += (s, e) => PopulateStudyYearFields();
        }

        private void ConfigureStudyYearsDataGridView()
        {
            dgvStudyYears.AutoGenerateColumns = false;
            dgvStudyYears.Columns.Clear();

            dgvStudyYears.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50,
                Visible = false
            });

            dgvStudyYears.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NumarAn",
                HeaderText = "Year",
                Width = 60
            });

            dgvStudyYears.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Specializare",
                HeaderText = "Specialization",
                Width = 200
            });

            dgvStudyYears.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descriere",
                HeaderText = "Description",
                Width = 300
            });
        }

        private void HandleAddStudyYear()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSpecialization.Text))
                {
                    MessageBox.Show("Please enter specialization.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newYear = new AnStudiu
                {
                    NumarAn = (int)nudYearNumber.Value,
                    Specializare = txtSpecialization.Text,
                    Descriere = txtYearDescription.Text
                };

                InsertStudyYearToDatabase(newYear);
                LoadAllDataFromDatabase();
                RefreshAllBindings();
                ClearCurrentTabInputs();

                MessageBox.Show("Study year added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding study year: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleUpdateStudyYear()
        {
            try
            {
                var anStudiu = GetSelectedStudyYear();
                if (anStudiu == null)
                {
                    MessageBox.Show("Please select a study year to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                anStudiu.NumarAn = (int)nudYearNumber.Value;
                anStudiu.Specializare = txtSpecialization.Text;
                anStudiu.Descriere = txtYearDescription.Text;

                UpdateStudyYearInDatabase(anStudiu);
                bindingListAniStudiu.ResetBindings();

                MessageBox.Show("Study year updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating study year: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleDeleteStudyYear()
        {
            try
            {
                var anStudiu = GetSelectedStudyYear();
                if (anStudiu == null)
                {
                    MessageBox.Show("Please select a study year to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to delete Year {anStudiu.NumarAn}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    DeleteStudyYearFromDatabase(anStudiu.Id);
                    bindingListAniStudiu.Remove(anStudiu);
                    aniStudiu.Remove(anStudiu);
                    ClearCurrentTabInputs();
                    RefreshAllBindings();

                    MessageBox.Show("Study year deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting study year: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateStudyYearFields()
        {
            var anStudiu = GetSelectedStudyYear();
            if (anStudiu != null)
            {
                nudYearNumber.Value = anStudiu.NumarAn;
                txtSpecialization.Text = anStudiu.Specializare ?? string.Empty;
                txtYearDescription.Text = anStudiu.Descriere ?? string.Empty;
            }
        }


        private void InitializeDisciplinesTab()
        {
            ConfigureDisciplinesDataGridView();
            RefreshAllBindings();

            InitializeSemesterComboBox();

            btnAddDiscipline.Click += (s, e) => HandleAddDiscipline();
            btnUpdateDiscipline.Click += (s, e) => HandleUpdateDiscipline();
            btnDeleteDiscipline.Click += (s, e) => HandleDeleteDiscipline();
            btnClearDiscipline.Click += (s, e) => ClearCurrentTabInputs();
            dgvDisciplines.SelectionChanged += (s, e) => PopulateDisciplineFields();
        }

        private void ConfigureDisciplinesDataGridView()
        {
            dgvDisciplines.AutoGenerateColumns = false;
            dgvDisciplines.Columns.Clear();

            dgvDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50,
                Visible = false
            });

            dgvDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Denumire",
                HeaderText = "Discipline Name",
                Width = 250
            });

            dgvDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Credite",
                HeaderText = "Credits",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Semestru",
                HeaderText = "Semester",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AnStudiuId",
                HeaderText = "Study Year ID",
                Width = 100
            });
        }

        private void InitializeSemesterComboBox()
        {
            if (cmbSemester != null)
            {
                cmbSemester.Items.Clear();
                cmbSemester.Items.Add("1");
                cmbSemester.Items.Add("2");
                cmbSemester.SelectedIndex = -1;
            }
        }

        private void HandleAddDiscipline()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDisciplineName.Text))
                {
                    MessageBox.Show("Please enter discipline name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbSemester.SelectedItem == null)
                {
                    MessageBox.Show("Please select a semester.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbDisciplineYear.SelectedValue == null || !(cmbDisciplineYear.SelectedValue is int anStudiuId))
                {
                    MessageBox.Show("Please select a valid study year.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(cmbSemester.SelectedItem.ToString(), out int semester))
                {
                    MessageBox.Show("Invalid semester selection.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newDiscipline = new Disciplina
                {
                    Denumire = txtDisciplineName.Text,
                    Credite = (int)nudCredits.Value,
                    Semestru = semester,
                    AnStudiuId = anStudiuId
                };

                InsertDisciplineToDatabase(newDiscipline);
                LoadAllDataFromDatabase();
                RefreshAllBindings();
                ClearCurrentTabInputs();

                MessageBox.Show("Discipline added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding discipline: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleUpdateDiscipline()
        {
            try
            {
                var disciplina = GetSelectedDiscipline();
                if (disciplina == null)
                {
                    MessageBox.Show("Please select a discipline to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbSemester.SelectedItem == null || !int.TryParse(cmbSemester.SelectedItem.ToString(), out int semester))
                {
                    MessageBox.Show("Please select a valid semester.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbDisciplineYear.SelectedValue == null || !(cmbDisciplineYear.SelectedValue is int anStudiuId))
                {
                    MessageBox.Show("Please select a valid study year.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                disciplina.Denumire = txtDisciplineName.Text;
                disciplina.Credite = (int)nudCredits.Value;
                disciplina.Semestru = semester;
                disciplina.AnStudiuId = anStudiuId;

                UpdateDisciplineInDatabase(disciplina);
                bindingListDiscipline.ResetBindings();

                MessageBox.Show("Discipline updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating discipline: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleDeleteDiscipline()
        {
            try
            {
                var disciplina = GetSelectedDiscipline();
                if (disciplina == null)
                {
                    MessageBox.Show("Please select a discipline to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to delete {disciplina.Denumire}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    DeleteDisciplineFromDatabase(disciplina.Id);
                    bindingListDiscipline.Remove(disciplina);
                    ClearCurrentTabInputs();
                    RefreshAllBindings();

                    MessageBox.Show("Discipline deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting discipline: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateDisciplineFields()
        {
            var disciplina = GetSelectedDiscipline();
            if (disciplina != null)
            {
                txtDisciplineName.Text = disciplina.Denumire ?? string.Empty;
                nudCredits.Value = disciplina.Credite;
                cmbSemester.SelectedItem = disciplina.Semestru.ToString();

                int yearIndex = bindingListAniStudiu.ToList().FindIndex(a => a.Id == disciplina.AnStudiuId);
                if (yearIndex >= 0)
                    cmbDisciplineYear.SelectedIndex = yearIndex;
                else
                    cmbDisciplineYear.SelectedIndex = -1;
            }
        }


        private void InitializeEnrollmentsTab()
        {
            ConfigureEnrolledDisciplinesDataGridView();
            BindEnrollmentListBoxes();

            lstStudents.SelectedIndexChanged += (s, e) => RefreshStudentEnrollments();
            lstDisciplines.DoubleClick += (s, e) => HandleEnrollmentDoubleClick();
            btnRemoveEnrollment.Click += (s, e) => HandleRemoveEnrollment();
        }

        private void ConfigureEnrolledDisciplinesDataGridView()
        {
            dgvEnrolledDisciplines.AutoGenerateColumns = false;
            dgvEnrolledDisciplines.Columns.Clear();

            dgvEnrolledDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50,
                Visible = false
            });

            dgvEnrolledDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Denumire",
                HeaderText = "Discipline Name",
                Width = 250
            });

            dgvEnrolledDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Credite",
                HeaderText = "Credits",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvEnrolledDisciplines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Semestru",
                HeaderText = "Semester",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void BindEnrollmentListBoxes()
        {
            if (lstStudents != null)
            {
                bindingSourceStudents.DataSource = bindingListStudenti;
                lstStudents.DataSource = bindingSourceStudents;
                lstStudents.DisplayMember = "ToString";
                lstStudents.ValueMember = "Id";
            }

            if (lstDisciplines != null)
            {
                bindingSourceDisciplines.DataSource = bindingListDiscipline;
                lstDisciplines.DataSource = bindingSourceDisciplines;
                lstDisciplines.DisplayMember = "GetDisplayText";
                lstDisciplines.ValueMember = "Id";
            }
        }

        private void RefreshStudentEnrollments()
        {
            Student? student = GetSelectedEnrollmentStudent();
            if (student != null && dgvEnrolledDisciplines != null)
            {
                dgvEnrolledDisciplines.DataSource = null;
                dgvEnrolledDisciplines.DataSource = new BindingSource(student.Discipline, string.Empty);
                UpdateCreditsLabel(student.GetTotalCredits());
            }
        }

        private void HandleEnrollmentDoubleClick()
        {
            Student student = GetSelectedEnrollmentStudent();
            if (student == null)
            {
                MessageBox.Show("Please select a student first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lstDisciplines.SelectedItem is Disciplina discipline)
            {
                if (student.IsEnrolledIn(discipline))
                {
                    MessageBox.Show($"Student is already enrolled in {discipline.Denumire}.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                EnrollStudentInDisciplineDatabase(student.Id, discipline.Id);
                LoadEnrollmentsFromDatabase();
                RefreshStudentEnrollments();

                MessageBox.Show($"Student enrolled in {discipline.Denumire}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void HandleRemoveEnrollment()
        {
            try
            {
                var student = GetSelectedEnrollmentStudent();
                if (student == null)
                {
                    MessageBox.Show("Please select a student.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvEnrolledDisciplines.CurrentRow == null)
                {
                    MessageBox.Show("Please select a discipline to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvEnrolledDisciplines.CurrentRow.DataBoundItem is Disciplina disciplina)
                {
                    var result = MessageBox.Show(
                        $"Remove {student.GetFullName()} from {disciplina.Denumire}?",
                        "Confirm",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        RemoveEnrollmentFromDatabase(student.Id, disciplina.Id);
                        student.Discipline.Remove(disciplina);
                        RefreshStudentEnrollments();

                        MessageBox.Show("Enrollment removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing enrollment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Student GetSelectedEnrollmentStudent()
        {
            if (lstStudents.SelectedItem is Student student)
            {
                return student;
            }
            return null;
        }


        private void TsBtnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please use the add buttons in each tab to add new items.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TsBtnEdit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please select an item and use the edit button in the respective tab.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TsBtnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please use the delete buttons in each tab to delete items.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TsBtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TsBtnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadAllDataFromDatabase();
                RefreshAllBindings();
                RefreshStatistics();
                MessageBox.Show("Data refreshed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ClearCurrentTabInputs()
        {
            if (textBox1 != null) textBox1.Clear();
            if (textBox2 != null) textBox2.Clear();
            if (textBox3 != null) textBox3.Clear();
            if (dateTimePicker1 != null) dateTimePicker1.Value = DateTime.Today;
            if (comboBox1 != null) comboBox1.SelectedIndex = -1;

            if (nudYearNumber != null) nudYearNumber.Value = 1;
            if (txtSpecialization != null) txtSpecialization.Clear();
            if (txtYearDescription != null) txtYearDescription.Clear();

            if (txtDisciplineName != null) txtDisciplineName.Clear();
            if (nudCredits != null) nudCredits.Value = 1;
            if (cmbSemester != null) cmbSemester.SelectedIndex = -1;
            if (cmbDisciplineYear != null) cmbDisciplineYear.SelectedIndex = -1;
        }


        private void InsertStudentToDatabase(Student student)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = @"
                        INSERT INTO Students (Prenume, Nume, Email, DataNasterii, AnStudiuId)
                        VALUES (@prenume, @nume, @email, @dataNasterii, @anStudiuId)";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@prenume", student.Prenume);
                        command.Parameters.AddWithValue("@nume", student.Nume);
                        command.Parameters.AddWithValue("@email", student.Email ?? string.Empty);
                        command.Parameters.AddWithValue("@dataNasterii", student.DataNasterii.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@anStudiuId", student.AnStudiuId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting student to database: {ex.Message}", ex);
            }
        }

        private void UpdateStudentInDatabase(Student student)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = @"
                        UPDATE Students
                        SET Prenume = @prenume, Nume = @nume, Email = @email, DataNasterii = @dataNasterii, AnStudiuId = @anStudiuId
                        WHERE Id = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@prenume", student.Prenume);
                        command.Parameters.AddWithValue("@nume", student.Nume);
                        command.Parameters.AddWithValue("@email", student.Email ?? string.Empty);
                        command.Parameters.AddWithValue("@dataNasterii", student.DataNasterii.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@anStudiuId", student.AnStudiuId);
                        command.Parameters.AddWithValue("@id", student.Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating student in database: {ex.Message}", ex);
            }
        }

        private void DeleteStudentFromDatabase(int studentId)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    
                    string deleteEnrollmentsQuery = "DELETE FROM StudentDiscipline WHERE StudentiId = @studentId";
                    using (var command = new SqliteCommand(deleteEnrollmentsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studentId", studentId);
                        command.ExecuteNonQuery();
                    }

                    string deleteStudentQuery = "DELETE FROM Students WHERE Id = @studentId";
                    using (var command = new SqliteCommand(deleteStudentQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studentId", studentId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting student from database: {ex.Message}", ex);
            }
        }

        private void InsertStudyYearToDatabase(AnStudiu anStudiu)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = @"
                        INSERT INTO AniStudiu (NumarAn, Specializare, Descriere)
                        VALUES (@numarAn, @specializare, @descriere)";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@numarAn", anStudiu.NumarAn);
                        command.Parameters.AddWithValue("@specializare", anStudiu.Specializare ?? string.Empty);
                        command.Parameters.AddWithValue("@descriere", anStudiu.Descriere ?? string.Empty);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting study year to database: {ex.Message}", ex);
            }
        }

        private void UpdateStudyYearInDatabase(AnStudiu anStudiu)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = @"
                        UPDATE AniStudiu
                        SET NumarAn = @numarAn, Specializare = @specializare, Descriere = @descriere
                        WHERE Id = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@numarAn", anStudiu.NumarAn);
                        command.Parameters.AddWithValue("@specializare", anStudiu.Specializare ?? string.Empty);
                        command.Parameters.AddWithValue("@descriere", anStudiu.Descriere ?? string.Empty);
                        command.Parameters.AddWithValue("@id", anStudiu.Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating study year in database: {ex.Message}", ex);
            }
        }

        private void DeleteStudyYearFromDatabase(int studyYearId)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    
                    string deleteEnrollmentsQuery = @"
                        DELETE FROM StudentDiscipline
                        WHERE DisciplineId IN (SELECT Id FROM Discipline WHERE AnStudiuId = @studyYearId)";
                    using (var command = new SqliteCommand(deleteEnrollmentsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studyYearId", studyYearId);
                        command.ExecuteNonQuery();
                    }

                    string deleteDisciplinesQuery = "DELETE FROM Discipline WHERE AnStudiuId = @studyYearId";
                    using (var command = new SqliteCommand(deleteDisciplinesQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studyYearId", studyYearId);
                        command.ExecuteNonQuery();
                    }

                    string deleteYearQuery = "DELETE FROM AniStudiu WHERE Id = @studyYearId";
                    using (var command = new SqliteCommand(deleteYearQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studyYearId", studyYearId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting study year from database: {ex.Message}", ex);
            }
        }

        private void InsertDisciplineToDatabase(Disciplina disciplina)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = @"
                        INSERT INTO Discipline (Denumire, Credite, Semestru, AnStudiuId)
                        VALUES (@denumire, @credite, @semestru, @anStudiuId)";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@denumire", disciplina.Denumire);
                        command.Parameters.AddWithValue("@credite", disciplina.Credite);
                        command.Parameters.AddWithValue("@semestru", disciplina.Semestru);
                        command.Parameters.AddWithValue("@anStudiuId", disciplina.AnStudiuId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting discipline to database: {ex.Message}", ex);
            }   
        }

        private void UpdateDisciplineInDatabase(Disciplina disciplina)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = @"
                        UPDATE Discipline
                        SET Denumire = @denumire, Credite = @credite, Semestru = @semestru, AnStudiuId = @anStudiuId
                        WHERE Id = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@denumire", disciplina.Denumire);
                        command.Parameters.AddWithValue("@credite", disciplina.Credite);
                        command.Parameters.AddWithValue("@semestru", disciplina.Semestru);
                        command.Parameters.AddWithValue("@anStudiuId", disciplina.AnStudiuId);
                        command.Parameters.AddWithValue("@id", disciplina.Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating discipline in database: {ex.Message}", ex);
            }
        }

        private void DeleteDisciplineFromDatabase(int disciplineId)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string deleteEnrollmentsQuery = "DELETE FROM StudentDiscipline WHERE DisciplineId = @disciplineId";
                    using (var command = new SqliteCommand(deleteEnrollmentsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@disciplineId", disciplineId);
                        command.ExecuteNonQuery();
                    }

                    string deleteDisciplineQuery = "DELETE FROM Discipline WHERE Id = @disciplineId";
                    using (var command = new SqliteCommand(deleteDisciplineQuery, connection))
                    {
                        command.Parameters.AddWithValue("@disciplineId", disciplineId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting discipline from database: {ex.Message}", ex);
            }
        }

        private void EnrollStudentInDisciplineDatabase(int studentId, int disciplineId)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string checkQuery = "SELECT COUNT(*) FROM StudentDiscipline WHERE StudentiId = @studentId AND DisciplineId = @disciplineId";
                    using (var command = new SqliteCommand(checkQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studentId", studentId);
                        command.Parameters.AddWithValue("@disciplineId", disciplineId);
                        object? result = command.ExecuteScalar();
                        long count = result != null ? (long)result : 0;
                        if (count > 0)
                        {
                            return; 
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO StudentDiscipline (StudentiId, DisciplineId)
                        VALUES (@studentId, @disciplineId)";

                    using (var command = new SqliteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studentId", studentId);
                        command.Parameters.AddWithValue("@disciplineId", disciplineId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error enrolling student in discipline: {ex.Message}", ex);
            }
        }

        private void RemoveEnrollmentFromDatabase(int studentId, int disciplineId)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqliteCommand("PRAGMA foreign_keys = ON", connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string query = "DELETE FROM StudentDiscipline WHERE StudentiId = @studentId AND DisciplineId = @disciplineId";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@studentId", studentId);
                        command.Parameters.AddWithValue("@disciplineId", disciplineId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error removing enrollment from database: {ex.Message}", ex);
            }
        }

        private void UpdateCreditsLabel(int totalCredits)
        {
            if (lblTotalCredits != null)
            {
                lblTotalCredits.Text = $"Total Credits: {totalCredits}";
            }
        }

        private void RefreshStatistics()
        {
            try
            {
                int studentCount = bindingListStudenti.Count;
                int disciplineCount = bindingListDiscipline.Count;
                int studyYearCount = bindingListAniStudiu.Count;
                double averageCredits = bindingListStudenti.Count > 0 
                    ? bindingListStudenti.Average(s => s.GetTotalCredits()) 
                    : 0;

                if (lblTotalStudents != null)
                {
                    lblTotalStudents.Text = $"Total Students: {studentCount}";
                }

                if (lblTotalDisciplines != null)
                {
                    lblTotalDisciplines.Text = $"Total Disciplines: {disciplineCount}";
                }

                if (lblTotalStudyYears != null)
                {
                    lblTotalStudyYears.Text = $"Total Study Years: {studyYearCount}";
                }

                if (lblAverageCredits != null)
                {
                    lblAverageCredits.Text = $"Average Credits per Student: {averageCredits:F2}";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error refreshing statistics: {ex.Message}");
            }
        }

        private void InitializeReportsStatisticsTab()
        {
            try
            {
                RefreshStatistics();
                if (pnlStatisticsChart != null)
                {
                    pnlStatisticsChart.Paint -= PnlStatisticsChart_Paint;
                    pnlStatisticsChart.Paint += PnlStatisticsChart_Paint;
                    pnlStatisticsChart.Invalidate();
                }

                btnGenerateReport.Click -= BtnGenerateReport_Click;
                btnGenerateReport.Click += BtnGenerateReport_Click;

                btnExportReportTXT.Click -= BtnExportReportTxt_Click;
                btnExportReportTXT.Click += BtnExportReportTxt_Click;

                btnPrintPreview.Click -= BtnPrintPreview_Click;
                btnPrintPreview.Click += BtnPrintPreview_Click;

                printDocument.PrintPage -= PrintDocument_PrintPage;
                printDocument.PrintPage += PrintDocument_PrintPage;


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing reports/statistics tab: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PnlStatisticsChart_Paint(object? sender, PaintEventArgs e)
        {
            DrawStudentsPerYearChart(e.Graphics);
        }

        private void DrawStudentsPerYearChart(Graphics g)
        {
            if (pnlStatisticsChart == null)
                return;

            g.Clear(Color.White);

            var data = bindingListAniStudiu
                .OrderBy(a => a.NumarAn)
                .Select(a => new
                {
                    Label = $"Year {a.NumarAn}",
                    Count = bindingListStudenti.Count(s => s.AnStudiuId == a.Id)
                })
                .ToList();

            if (data.Count == 0)
            {
                g.DrawString("No data available.", Font, Brushes.Black, 20, 20);
                return;
            }

            int marginLeft = 50;
            int marginBottom = 40;
            int chartHeight = pnlStatisticsChart.Height - 80;
            int chartWidth = pnlStatisticsChart.Width - 80;

            int maxValue = Math.Max(1, data.Max(x => x.Count));
            int barWidth = Math.Max(30, chartWidth / (data.Count * 2));

            Pen axisPen = Pens.Black;
            Brush barBrush = Brushes.CornflowerBlue;
            Brush textBrush = Brushes.Black;

            int originX = marginLeft;
            int originY = pnlStatisticsChart.Height - marginBottom;

            g.DrawLine(axisPen, originX, 20, originX, originY);
            g.DrawLine(axisPen, originX, originY, pnlStatisticsChart.Width - 20, originY);

            for (int i = 0; i < data.Count; i++)
            {
                int barHeight = data[i].Count * chartHeight / maxValue;
                int x = originX + 30 + i * (barWidth + 40);
                int y = originY - barHeight;

                g.FillRectangle(barBrush, x, y, barWidth, barHeight);
                g.DrawRectangle(Pens.Black, x, y, barWidth, barHeight);

                g.DrawString(data[i].Count.ToString(), Font, textBrush, x + 5, y - 20);
                g.DrawString(data[i].Label, Font, textBrush, x - 5, originY + 5);
            }

            g.DrawString("Students per Study Year", Font, textBrush, 20, 5);
        }

        private void BtnGenerateReport_Click(object? sender, EventArgs e)
        {
            currentReportText = GenerateReportText();

            if (txtReportPreview != null)
            {
                txtReportPreview.Text = currentReportText;
            }
        }

        private string GenerateReportText()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("FACULTY MANAGEMENT SYSTEM REPORT");
            sb.AppendLine("--------------------------------");
            sb.AppendLine($"Generated at: {DateTime.Now}");
            sb.AppendLine();

            sb.AppendLine($"Total students: {bindingListStudenti.Count}");
            sb.AppendLine($"Total disciplines: {bindingListDiscipline.Count}");
            sb.AppendLine($"Total study years: {bindingListAniStudiu.Count}");
            sb.AppendLine();

            sb.AppendLine("Students by study year:");
            foreach (var an in bindingListAniStudiu.OrderBy(a => a.NumarAn))
            {
                int count = bindingListStudenti.Count(s => s.AnStudiuId == an.Id);
                sb.AppendLine($"Year {an.NumarAn} - {an.Specializare}: {count} students");
            }

            sb.AppendLine();
            sb.AppendLine("Enrollments:");
            foreach (var student in bindingListStudenti)
            {
                sb.AppendLine($"{student.GetFullName()} - Credits: {student.GetTotalCredits()}");

                foreach (var disciplina in student.Discipline)
                {
                    sb.AppendLine($"   - {disciplina.Denumire} ({disciplina.Credite} credits)");
                }
            }

            return sb.ToString();
        }

        private void BtnExportReportTxt_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentReportText))
            {
                currentReportText = GenerateReportText();
            }

            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text files (*.txt)|*.txt";
            sfd.FileName = "faculty_report.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, currentReportText);
                MessageBox.Show("Report exported successfully.");
            }
        }

        private void BtnPrintPreview_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentReportText))
            {
                currentReportText = GenerateReportText();
            }

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = printDocument;
            previewDialog.Width = 900;
            previewDialog.Height = 700;
            previewDialog.ShowDialog();
        }

        private void PrintDocument_PrintPage(object? sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString(
                currentReportText,
                new Font("Arial", 10),
                Brushes.Black,
                new RectangleF(50, 50, e.MarginBounds.Width, e.MarginBounds.Height)
            );
        }


        private SqliteConnection GetConnection()
        {
            return new SqliteConnection(DATABASE_CONNECTION_STRING);
        }

        private Student? GetSelectedStudent()
        {
            if (dgv != null && dgv.CurrentRow != null && dgv.CurrentRow.DataBoundItem is Student student)
            {
                return student;
            }
            return null;
        }

        private AnStudiu? GetSelectedStudyYear()
        {
            if (dgvStudyYears != null && dgvStudyYears.CurrentRow != null && dgvStudyYears.CurrentRow.DataBoundItem is AnStudiu anStudiu)
            {
                return anStudiu;
            }
            return null;
        }

        private Disciplina? GetSelectedDiscipline()
        {
            if (dgvDisciplines != null && dgvDisciplines.CurrentRow != null && dgvDisciplines.CurrentRow.DataBoundItem is Disciplina disciplina)
            {
                return disciplina;
            }
            return null;
        }
    }
}