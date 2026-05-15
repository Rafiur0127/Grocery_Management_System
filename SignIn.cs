using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Grocery_Management_System.Helpers;

namespace Grocery_Management_System
{
    public partial class SignIn : Form
    {
        public SignIn()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------ //
        //  Navigation
        // ------------------------------------------------------------------ //

        private void signUpLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new SignUp().Show();
        }

        // ------------------------------------------------------------------ //
        //  Sign-in logic
        // ------------------------------------------------------------------ //

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            // 1. Guard: empty-field check must happen BEFORE any parse attempt.
            if (string.IsNullOrWhiteSpace(txtID.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your ID and password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validate that ID is a positive integer.
            if (!int.TryParse(txtID.Text.Trim(), out int userId) || userId <= 0)
            {
                MessageBox.Show("User ID must be a positive number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Look up the user — parameterized to prevent SQL injection.
            const string query =
                "SELECT Password, Type FROM UserInfoTable WHERE ID = @ID;";

            DataTable result = Access.GetData(query,
                new SqlParameter("@ID", userId));

            if (result == null || result.Rows.Count == 0)
            {
                MessageBox.Show("No account found with that ID.",
                    "Sign In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Verify password using constant-time hash comparison.
            string storedHash = result.Rows[0]["Password"].ToString();
            if (!PasswordHelper.Verify(txtPassword.Text, storedHash))
            {
                MessageBox.Show("Invalid ID or password.",
                    "Sign In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 5. Route to the correct dashboard based on account type.
            string userType = result.Rows[0]["Type"].ToString();
            this.Hide();

            switch (userType)
            {
                case "Customer":
                    new CustomerDashBoard(userId).Show();
                    break;

                case "Salesman":
                    new SalesmanDashboard(userId).Show();
                    break;

                case "Admin":
                    new AdminDashboard(userId).Show();
                    break;

                default:
                    MessageBox.Show($"Unknown account type: '{userType}'.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Show();
                    break;
            }
        }
    }
}
