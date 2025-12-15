using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class MainForm : Form
    {
        // In-memory list of students and current selection
        private System.Collections.Generic.List<Student> students = new System.Collections.Generic.List<Student>();
        private Student selectedStudent = null;

        public MainForm()
        {
            InitializeComponent();
            // Wire up event handlers that the designer may not have assigned
            this.Load += new System.EventHandler(this.Form1_Load);
            this.listBoxStudents.SelectedIndexChanged += new System.EventHandler(this.listBoxStudents_SelectedIndexChanged);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Add some sample data when the form loads.
            try
            {
                students.Add(new Student("S001", "Alice Smith", "Computer Science", 3.8));
                students.Add(new Student("S002", "Bob Johnson", "Business Administration", 3.5));
                students.Add(new Student("S003", "Charlie Brown", "Physics", 3.9));
                RefreshStudentList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred on form load: {ex.Message}");
            }
        }

        // Helper method to refresh the ListBox with the latest student data.
        private void RefreshStudentList()
        {
            listBoxStudents.Items.Clear();
            // POLYMORPHISM: We loop through a list of Student objects, but we could
            // also have other types of people (e.g., 'Teacher' inheriting from Person).
            // Calling GetDetails() on each object will execute the correct overridden method.
            foreach (var student in students)
            {
                listBoxStudents.Items.Add(student.GetDetails());
            }
        }

        // Event handler for when a student is selected from the ListBox.
        private void listBoxStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxStudents.SelectedIndex == -1)
            {
                return;
            }

            // Find the student object that matches the selected text.
            // In a real app, you'd use a unique ID for lookup.
            string selectedDetails = listBoxStudents.SelectedItem.ToString();
            selectedStudent = students.Find(s => s.GetDetails() == selectedDetails);

            if (selectedStudent != null)
            {
                // Populate the textboxes with the selected student's data.
                txtId.Text = selectedStudent.Id;
                txtName.Text = selectedStudent.Name;
                txtMajor.Text = selectedStudent.Major;
                txtGpa.Text = selectedStudent.Gpa.ToString();

                // Disable ID textbox to prevent editing the primary key.
                txtId.Enabled = false;
            }
        }

        // --- BUTTON CLICK EVENT HANDLERS ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // ERROR HANDLING: Use a try-catch block to handle potential errors.
            try
            {
                // Validate that the ID is unique.
                if (students.Exists(s => s.Id == txtId.Text))
                {
                    throw new Exception("A student with this ID already exists.");
                }

                // Create a new Student object from the textbox data.
                // The 'double.Parse' can throw a FormatException if the input is not a valid number.
                Student newStudent = new Student(txtId.Text, txtName.Text, txtMajor.Text, double.Parse(txtGpa.Text));

                // Add the new student to the list.
                students.Add(newStudent);

                // Refresh the UI.
                RefreshStudentList();
                ClearFields();
                lblStatus.Text = "Student added successfully.";
            }
            // Catch specific exceptions first.
            catch (FormatException)
            {
                MessageBox.Show("Invalid GPA format. Please enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudent == null)
            {
                MessageBox.Show("Please select a student to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Update the properties of the selected student object.
                selectedStudent.Name = txtName.Text;
                selectedStudent.Major = txtMajor.Text;
                selectedStudent.Gpa = double.Parse(txtGpa.Text); // This uses the property setter with validation.

                // Refresh the UI.
                RefreshStudentList();
                ClearFields();
                lblStatus.Text = "Student updated successfully.";
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid GPA format. Please enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudent == null)
            {
                MessageBox.Show("Please select a student to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Show a confirmation dialog before deleting.
            DialogResult result = MessageBox.Show($"Are you sure you want to delete {selectedStudent.Name}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                students.Remove(selectedStudent);
                RefreshStudentList();
                ClearFields();
                lblStatus.Text = "Student deleted successfully.";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblStatus.Text = "Fields cleared.";
        }

        // Helper method to clear all input fields and reset the selection.
        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtMajor.Clear();
            txtGpa.Clear();
            txtId.Enabled = true; // Re-enable the ID textbox.
            selectedStudent = null;
            listBoxStudents.ClearSelected();
        }
        // Add this inside the MainForm class
        public string LoggedInUser { get; set; }
    }
}
