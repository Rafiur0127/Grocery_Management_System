using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Grocery_Management_System.Models;
using Grocery_Management_System.Helpers;

namespace Grocery_Management_System
{
    public partial class CustomerDashBoard : Form
    {
        private readonly int _userId;
        private string _profileImagePath = string.Empty;

        public CustomerDashBoard(int userId)
        {
            _userId = userId;
            InitializeComponent();
        }

        // ------------------------------------------------------------------ //
        //  Form load
        // ------------------------------------------------------------------ //

        private void CustomerDashBoard_Load(object sender, EventArgs e)
        {
            profilePanel.Hide();
            LoadProducts();
            UpdateDashboardTitle();
        }

        // ------------------------------------------------------------------ //
        //  Dashboard title
        // ------------------------------------------------------------------ //

        private void UpdateDashboardTitle()
        {
            const string query = "SELECT Name FROM UserInfoTable WHERE ID = @ID;";
            DataTable dt = Access.GetData(query, new SqlParameter("@ID", _userId));

            if (dt != null && dt.Rows.Count > 0)
                customerUsernameLabel.Text = $"{dt.Rows[0]["Name"]}'s Dashboard";
        }

        // ------------------------------------------------------------------ //
        //  Profile
        // ------------------------------------------------------------------ //

        private void LoadProfileInfo()
        {
            const string query =
                "SELECT Name, Email, Password, Address FROM UserInfoTable WHERE ID = @ID;";
            DataTable dt = Access.GetData(query, new SqlParameter("@ID", _userId));

            if (dt == null || dt.Rows.Count == 0) return;

            txtProfileID.Text       = _userId.ToString();
            txtProfileName.Text     = dt.Rows[0]["Name"].ToString();
            txtProfilePassword.Text = dt.Rows[0]["Password"].ToString();
            txtProfileEmail.Text    = dt.Rows[0]["Email"].ToString();
            rtxtProfileAddress.Text = dt.Rows[0]["Address"].ToString();

            // Load profile picture
            const string imgQuery =
                "SELECT Image FROM UserInfoTable WHERE ID = @ID;";
            byte[] imageBytes = Access.GetScalar(imgQuery,
                new SqlParameter("@ID", _userId)) as byte[];

            profilePicture.Image = BytesToImage(imageBytes);
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            LoadProfileInfo();
            productsPanel.Hide();
            profilePanel.Show();
        }

        private void btnProfileUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title  = "Select Profile Image";
                dlg.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _profileImagePath = dlg.FileName;
                    profilePicture.Image = new Bitmap(_profileImagePath);
                }
            }
        }

        private void btnProfileUpdate_Click(object sender, EventArgs e)
        {
            string name    = txtProfileName.Text.Trim();
            string email   = txtProfileEmail.Text.Trim();
            string pass    = txtProfilePassword.Text;
            string address = rtxtProfileAddress.Text.Trim();

            // Validate fields
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address))
            {
                ShowWarning("Please fill in all required fields.");
                return;
            }
            if (!InputValidator.IsValidEmail(email))
            {
                ShowWarning("Please enter a valid e-mail address.");
                return;
            }
            string passError = InputValidator.ValidatePassword(pass);
            if (passError != null) { ShowWarning(passError); return; }

            // Image is optional on update — keep the old one if none selected
            byte[] imageBytes = null;
            if (!string.IsNullOrEmpty(_profileImagePath))
            {
                imageBytes = ImageToBytes(_profileImagePath);
                if (imageBytes == null) return;
            }

            string hashedPassword = PasswordHelper.Hash(pass);

            string query;
            SqlParameter[] parameters;

            if (imageBytes != null)
            {
                query =
                    "UPDATE UserInfoTable " +
                    "SET Name=@Name, Email=@Email, Password=@Password, Address=@Address, Image=@Image " +
                    "WHERE ID=@ID;";
                parameters = new[]
                {
                    new SqlParameter("@Name",     name),
                    new SqlParameter("@Email",    email),
                    new SqlParameter("@Password", hashedPassword),
                    new SqlParameter("@Address",  address),
                    new SqlParameter("@Image",    imageBytes),
                    new SqlParameter("@ID",       _userId)
                };
            }
            else
            {
                query =
                    "UPDATE UserInfoTable " +
                    "SET Name=@Name, Email=@Email, Password=@Password, Address=@Address " +
                    "WHERE ID=@ID;";
                parameters = new[]
                {
                    new SqlParameter("@Name",     name),
                    new SqlParameter("@Email",    email),
                    new SqlParameter("@Password", hashedPassword),
                    new SqlParameter("@Address",  address),
                    new SqlParameter("@ID",       _userId)
                };
            }

            int rows = Access.ExecuteNonQuery(query, parameters);
            if (rows > 0)
            {
                UpdateDashboardTitle();
                LoadProfileInfo();
                MessageBox.Show("Profile updated successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Update failed. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------ //
        //  Products
        // ------------------------------------------------------------------ //

        private void btnProduct_Click(object sender, EventArgs e)
        {
            productsPanel.Show();
            profilePanel.Hide();
        }

        private void LoadProducts()
        {
            productsPanel.Controls.Clear();

            const string query =
                "SELECT P_ID, P_Name, P_Price, P_Image FROM ProductInfoTable;";
            DataTable dt = Access.GetData(query);

            if (dt == null || dt.Rows.Count == 0) return;

            foreach (DataRow row in dt.Rows)
            {
                Product p = new Product
                {
                    ProductId   = Convert.ToInt32(row["P_ID"]),
                    ProductName = row["P_Name"].ToString(),
                    Price       = row["P_Price"].ToString(),
                    ImageData   = row["P_Image"] as byte[]
                };
                CreateProductCard(p);
            }

            productsPanel.AutoScroll = true;
        }

        private void CreateProductCard(Product product)
        {
            Panel card = new Panel
            {
                Width       = 200,
                Height      = 265,
                BorderStyle = BorderStyle.FixedSingle,
                Margin      = new Padding(10)
            };

            PictureBox pictureBox = new PictureBox
            {
                Top      = 10,
                Left     = 15,
                Width    = 170,
                Height   = 170,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            pictureBox.Image = BytesToImage(product.ImageData);

            Label nameLabel = new Label
            {
                Text     = product.ProductName,
                Font     = new Font("Segoe UI", 9, FontStyle.Bold),
                Top      = 188,
                Left     = 10,
                Width    = 180,
                AutoSize = false
            };

            Label priceLabel = new Label
            {
                Text     = $"৳ {product.Price}",
                Font     = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.DarkGreen,
                Top      = 208,
                Left     = 10,
                Width    = 180,
                AutoSize = false
            };

            Button btnBuy = new Button
            {
                Text      = "Add to Cart",
                Font      = new Font("Segoe UI", 9, FontStyle.Bold),
                Height    = 30,
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Dock      = DockStyle.Bottom,
                Tag       = product
            };
            btnBuy.FlatAppearance.BorderSize = 0;
            btnBuy.Click += BtnBuy_Click;

            card.Controls.Add(pictureBox);
            card.Controls.Add(nameLabel);
            card.Controls.Add(priceLabel);
            card.Controls.Add(btnBuy);

            productsPanel.Controls.Add(card);
        }

        private void BtnBuy_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Product product)
            {
                MessageBox.Show(
                    $"Product: {product.ProductName}\nPrice: ৳ {product.Price}\n\n" +
                    "(Order/cart feature coming soon.)",
                    "Add to Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ------------------------------------------------------------------ //
        //  Utility
        // ------------------------------------------------------------------ //

        private static Image BytesToImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                return Image.FromStream(new MemoryStream(bytes));
            }
            catch { return null; }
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

        private static void ShowWarning(string message) =>
            MessageBox.Show(message, "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
