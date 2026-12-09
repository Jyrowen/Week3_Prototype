using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private readonly List<Student> students = new List<Student>();
        private int nextId = 1;
        private int? selectedId = null;

        public Form1()
        {
            InitializeComponent();
            RefreshRecords();
        }

        private bool ValidateInput(out int year)
        {
            year = 0;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowWarning("Please enter a full name.");
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCourse.Text))
            {
                ShowWarning("Please enter a course.");
                txtCourse.Focus();
                return false;
            }

            if (txtName.Text.Trim().Length > 100 ||
                txtCourse.Text.Trim().Length > 20)
            {
                ShowWarning("Name or course exceeds the allowed length.");
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out year))
            {
                ShowWarning("Year level must be a whole number.");
                txtYear.Focus();
                return false;
            }

            if (year < 1 || year > 4)
            {
                ShowWarning("Year level must be between 1 and 4.");
                txtYear.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int year))
                return;

            Student student = new Student(
                nextId++,
                txtName.Text.Trim(),
                txtCourse.Text.Trim(),
                year);

            students.Add(student);

            RefreshRecords();
            ClearInputs();
            SetStatus("Student added successfully.");
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            RefreshRecords();
            ClearInputs();

            SetStatus($"{students.Count} record(s) loaded.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Student student = GetSelectedStudent();

            if (student == null)
            {
                ShowWarning("Please select a student to update.");
                return;
            }

            if (!ValidateInput(out int year))
                return;

            student.UpdateDetails(
                txtName.Text.Trim(),
                txtCourse.Text.Trim(),
                year);

            RefreshRecords();
            ClearInputs();
            SetStatus("Student updated successfully.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Student student = GetSelectedStudent();

            if (student == null)
            {
                ShowWarning("Please select a student to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Delete the record of {student.FullName}?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                SetStatus("Deletion canceled. Record preserved.");
                return;
            }

            students.Remove(student);

            RefreshRecords();
            ClearInputs();
            SetStatus("Student deleted successfully.");
        }

        private void dgvStudents_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Student student =
                dgvStudents.Rows[e.RowIndex].DataBoundItem as Student;

            if (student == null)
                return;

            selectedId = student.StudentId;

            txtName.Text = student.FullName;
            txtCourse.Text = student.Course;
            txtYear.Text = student.YearLevel.ToString();

            SetStatus($"Selected student ID: {selectedId}");
        }

        private Student GetSelectedStudent()
        {
            if (!selectedId.HasValue)
                return null;

            return students.FirstOrDefault(
                s => s.StudentId == selectedId.Value);
        }

        private void RefreshRecords()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students.ToList();

            dgvStudents.Columns["StudentId"].HeaderText = "ID";
            dgvStudents.Columns["FullName"].HeaderText = "Full Name";
            dgvStudents.Columns["Course"].HeaderText = "Course";
            dgvStudents.Columns["YearLevel"].HeaderText = "Year Level";

            dgvStudents.Columns["StudentId"].FillWeight = 15;
            dgvStudents.Columns["FullName"].FillWeight = 45;
            dgvStudents.Columns["Course"].FillWeight = 20;
            dgvStudents.Columns["YearLevel"].FillWeight = 20;

            dgvStudents.ClearSelection();
            selectedId = null;
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtCourse.Clear();
            txtYear.Clear();

            selectedId = null;
            dgvStudents.ClearSelection();

            txtName.Focus();
        }

        private void SetStatus(string message)
        {
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Text = "Status: " + message;
        }

        private void ShowWarning(string message)
        {
            lblStatus.ForeColor = Color.DarkRed;
            lblStatus.Text = "Status: " + message;

            MessageBox.Show(
                message,
                "Input Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    public class Student
    {
        public int StudentId { get; private set; }
        public string FullName { get; private set; }
        public string Course { get; private set; }
        public int YearLevel { get; private set; }

        public Student(
            int studentId,
            string fullName,
            string course,
            int yearLevel)
        {
            StudentId = studentId;
            FullName = fullName;
            Course = course;
            YearLevel = yearLevel;
        }

        public void UpdateDetails(
            string fullName,
            string course,
            int yearLevel)
        {
            FullName = fullName;
            Course = course;
            YearLevel = yearLevel;
        }
    }
}