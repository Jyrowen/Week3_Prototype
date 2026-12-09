using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repository =
            new StudentRepository();

        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();

            Shown += (sender, e) =>
            {
                ExecuteDatabaseAction(() =>
                {
                    repository.TestConnection();
                    RefreshRecords();
                    SetStatus("Database connected successfully.");
                });
            };
        }

        private bool ValidateInput(out int year)
        {
            year = 0;

            string name = txtName.Text.Trim();
            string course = txtCourse.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowWarning("Please enter the full name.");
                txtName.Focus();
                return false;
            }

            if (name.Length > 100)
            {
                ShowWarning(
                    "Full name must not exceed 100 characters.");
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(course))
            {
                ShowWarning("Please enter the course.");
                txtCourse.Focus();
                return false;
            }

            if (course.Length > 20)
            {
                ShowWarning(
                    "Course must not exceed 20 characters.");
                txtCourse.Focus();
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out year)
                || year < 1 || year > 4)
            {
                ShowWarning(
                    "Please enter a valid year level from 1 to 4.");
                txtYear.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int year))
                return;

            ExecuteDatabaseAction(() =>
            {
                int affected = repository.Add(
                    txtName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    year);

                RefreshRecords();
                ClearInputs();

                if (affected == 1)
                    SetStatus("Student added successfully.");
                else
                    ShowWarning("Student could not be added.");
            });
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            ExecuteDatabaseAction(() =>
            {
                RefreshRecords();
                ClearInputs();
                SetStatus("Student records loaded successfully.");
            });
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                ShowWarning("Please select a student to update.");
                return;
            }

            if (!ValidateInput(out int year))
                return;

            ExecuteDatabaseAction(() =>
            {
                int affected = repository.Update(
                    selectedId,
                    txtName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    year);

                RefreshRecords();
                ClearInputs();

                if (affected == 1)
                    SetStatus("Student updated successfully.");
                else
                    ShowWarning("Student record was not found.");
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                ShowWarning("Please select a student to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                SetStatus("Deletion canceled.");
                return;
            }

            ExecuteDatabaseAction(() =>
            {
                int affected = repository.Delete(selectedId);

                RefreshRecords();
                ClearInputs();

                if (affected == 1)
                    SetStatus("Student deleted successfully.");
                else
                    ShowWarning("Student record was not found.");
            });
        }

        private void dgvStudents_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvStudents.Rows[e.RowIndex];

            if (row.IsNewRow ||
                row.Cells["StudentId"].Value == null)
                return;

            selectedId = Convert.ToInt32(
                row.Cells["StudentId"].Value);

            txtName.Text = Convert.ToString(
                row.Cells["FullName"].Value) ?? "";

            txtCourse.Text = Convert.ToString(
                row.Cells["Course"].Value) ?? "";

            txtYear.Text = Convert.ToString(
                row.Cells["YearLevel"].Value) ?? "";

            SetStatus("Student selected.");
        }

        private void RefreshRecords()
        {
            DataTable records = repository.GetAll();

            dgvStudents.DataSource = records;

            dgvStudents.Columns["StudentId"].HeaderText = "ID";
            dgvStudents.Columns["FullName"].HeaderText = "Full Name";
            dgvStudents.Columns["Course"].HeaderText = "Course";
            dgvStudents.Columns["YearLevel"].HeaderText = "Year Level";

            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudents.Columns["StudentId"].FillWeight = 15;
            dgvStudents.Columns["FullName"].FillWeight = 45;
            dgvStudents.Columns["Course"].FillWeight = 25;
            dgvStudents.Columns["YearLevel"].FillWeight = 15;

            dgvStudents.ClearSelection();
            selectedId = -1;
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtCourse.Clear();
            txtYear.Clear();

            selectedId = -1;

            dgvStudents.ClearSelection();
            txtName.Focus();
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.DarkGreen;
        }

        private void ShowWarning(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.Firebrick;

            MessageBox.Show(
                message,
                "Student Record Management System",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void ExecuteDatabaseAction(Action action)
        {
            try
            {
                action();
            }
            catch (SqlException)
            {
                ShowWarning(
                    "Database operation failed. " +
                    "Please check the database connection " +
                    "and try again.");
            }
            catch (InvalidOperationException)
            {
                ShowWarning(
                    "Unable to complete the database operation. " +
                    "Please check the database configuration.");
            }
        }
    }
}