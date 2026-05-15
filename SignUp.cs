using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Grocery_Management_System.Helpers;

namespace Grocery_Management_System
{
    public partial class SignUp : Form
    {
        // ------------------------------------------------------------------ //
        //  The real admin security key — never store this as plain 0000.
        //  In production this would come from a config file or environment
        //  variable, not be hard-coded.
        // ------------------------------------------------------------------ //
        private const string AdminSecurityKey = "GMS@Admin2024";

        private string _imageFilePath = string.Empty;

        public SignUp()
        {
            InitializeComponent();
            customerPanel.Hide();
            adminPanel.Hide();
            salesmanPanel.Hide();
        }

        // ------------------------------------------------------------------ //
        //  Panel switching
        // ------------------------------------------------------------------ //

        private void rbtnCustomer_CheckedChanged(object sender, EventArgs e)
        {
            customerPanel.Show();
            adminPanel.Hide();
            salesmanPanel.Hide();
        }

        private void rbtnSalesman_CheckedChanged(object sender, EventArgs e)
        {
            customerPanel.Hide();
            adminPanel.Hide();
            salesmanPanel.Show();
        }

        private void rbtnAdmin_CheckedChanged(object sender, EventArgs e)
        {
            customerPanel.Hide();
            adminPanel.Show();
            salesmanPanel.Hide();
        }

        // ------------------------------------------------------------------ //
        //  Image upload
        // ------------------------------------------------------------------ //

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title  = "Select Profile Image";
                dlg.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _imageFilePath = dlg.FileName;
                    userImageBox.Image = new Bitmap(_imageFilePath);
                }
            }
        }

        // ------------------------------------------------------------------ //
        //  Registration
        // ------------------------------------------------------------------ //

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            // 1. Determine user type and type-specific fields.
            if (!TryGetUserType(out string type, out string address, out string shopname))
                return;

            // 2. Read common fields.
            string name  = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass  = txtPassword.Text;

            // 3. Validate common fields.
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowWarning("Please enter your full name.");
                return;
            }

            if (!InputValidator.IsValidEmail(email))
            {
                ShowWarning("Please enter a valid e-mail address.");
                return;
            }

            string passError = InputValidator.ValidatePassword(pass);
            if (passError != null)
            {
                ShowWarning(passError);
                return;
            }

            // 4. Require a profile image.
            if (string.IsNullOrEmpty(_imageFilePath))
            {
                ShowWarning("Please select a profile image.");
                return;
            }

            // 5. Convert image to byte array.
            byte[] imageBytes = ImageToBytes(_imageFilePath);
            if (imageBytes == null) return;

            // 6. Hash the password before storing.
            string hashedPassword = PasswordHelper.Hash(pass);

            // 7. Insert — all values parameterized.
            const string insertQuery =
                "INSERT INTO UserInfoTable (Name, Email, Password, Type, Address, Shopname, Image) " +
                "VALUES (@Name, @Email, @Password, @Type, @Address, @Shopname, @Image);";

            int rows = Access.ExecuteNonQuery(insertQuery,
                new SqlParameter("@Name",     name),
                new SqlParameter("@Email",    email),
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@Type",     type),
                new SqlParameter("@Address",  address),
                new SqlParameter("@Shopname", shopname),
                new SqlParameter("@Image",    imageBytes));

            if (rows != 1)
            {
                MessageBox.Show("Registration failed. The e-mail may already be in use.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 8. Retrieve the auto-assigned ID to show the user.
            const string idQuery =
                "SELECT ID FROM UserInfoTable WHERE Email = @Email;";

            var idResult = Access.GetData(idQuery,
                new SqlParameter("@Email", email));

            int newId = idResult != null && idResult.Rows.Count > 0
                ? Convert.ToInt32(idResult.Rows[0]["ID"])
                : 0;

            ClearForm();
            MessageBox.Show(
                $"Registration successful!\nYour login ID is: {newId}\n" +
                "Please keep this ID safe — you will need it to sign in.",
                "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ------------------------------------------------------------------ //
        //  Navigation
        // ------------------------------------------------------------------ //

        private void signInLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new SignIn().Show();
        }

        // ------------------------------------------------------------------ //
        //  Private helpers
        // ------------------------------------------------------------------ //

        /// <summary>
        /// Reads user-type selection and its specific fields.
        /// Returns false and shows a message if validation fails.
        /// </summary>
        private bool TryGetUserType(
            out string type, out string address, out string shopname)
        {
            type = address = shopname = string.Empty;

            if (rbtnCustomer.Checked)
            {
                type    = "Customer";
                address = rtxtCustomerAddrress.Text.Trim();
                if (string.IsNullOrWhiteSpace(address))
                {
                    ShowWarning("Please enter your delivery address.");
                    return false;
                }
            }
            else if (rbtnSalesman.Checked)
            {
                type     = "Salesman";
                address  = rtxtSalesmanAddress.Text.Trim();
                shopname = txtShopname.Text.Trim();
                if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(shopname))
                {
                    ShowWarning("Please enter your shop name and address.");
                    return false;
                }
            }
            else if (rbtnAdmin.Checked)
            {
                if (txtSecurity.Text != AdminSecurityKey)
                {
                    ShowWarning("Invalid security key.");
                    return false;
                }
                type = "Admin";
            }
            else
            {
                ShowWarning("Please select an account type.");
                return false;
            }

            return true;
        }

        private static byte[] ImageToBytes(string filePath)
        {
            try
            {
                using (Bitmap bmp = new Bitmap(filePath))
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
            catch
            {
                MessageBox.Show("Could not read the selected image file.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void ClearForm()
        {
            txtName.Text              = string.Empty;
            txtEmail.Text             = string.Empty;
            txtPassword.Text          = string.Empty;
            rtxtCustomerAddrress.Text = string.Empty;
            rtxtSalesmanAddress.Text  = string.Empty;
            txtSecurity.Text          = string.Empty;
            txtShopname.Text          = string.Empty;
            userImageBox.Image        = null;
            _imageFilePath            = string.Empty;
        }

        private static void ShowWarning(string message) =>
            MessageBox.Show(message, "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
