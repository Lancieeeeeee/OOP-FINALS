// LoginForm.cs

using System;
using System.Windows.Forms;
using WindowsFormsApp2;

namespace StudentManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Initialize UI behavior
            try
            {
                // Mask the password input for privacy
                txtPassword.PasswordChar = '*';
            }
            catch
            {
                // If designer fields aren't initialized yet, ignore.
            }

            // Ensure buttons are wired to their handlers in case designer did not set them
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            this.btnExit.Click += new EventHandler(this.btnExit_Click);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // For this example, we'll use hardcoded credentials.
            // In a real application, you would check these against a database.
            string validUsername = "admin";
            string validPassword = "password";

            if (txtUsername.Text == validUsername && txtPassword.Text == validPassword)
            {
                // Login is successful.
                MessageBox.Show("Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the main application form.
                MainForm mainForm = new MainForm();
                // Pass logged in user to main form if supported
                try { mainForm.LoggedInUser = txtUsername.Text; } catch { }
                mainForm.Show();

                // Hide the login form instead of closing it.
                // Closing it here would shut down the entire application.
                this.Hide();
            }
            else
            {
                // Login failed.
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Clear the password field for security.
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // This will completely close the application.
            Application.Exit();
        }

        
    }
}