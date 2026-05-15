using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Grocery_Management_System.Helpers;

namespace Grocery_Management_System
{
    public partial class SalesmanDashboard : Form
    {
        private readonly int _userId;
        private Image  _defaultProductImage;
        private string _productImagePath  = string.Empty;
        private string _profileImagePath  = string.Empty;

        public SalesmanDashboard(int userId)
        {
            _userId = userId;
            InitializeComponent();
            _defaultProductImage = productImageBox.Image;
        }

        // ------------------------------------------------------------------ //
        //  Form load
        // ------------------------------------------------------------------ //

        private void SalesmanDashboard_Load(object sender, EventArgs e)
        {
            profilePanel.Hide();
            UpdateDashboardTitle();
            LoadProductData();
        }

        // ------------------------------------------------------------------ //
        //  Dashboard title
        // ------------------------------------------------------------------ //

        private void UpdateDashboardTitle()
        {
            const string query = "SELECT Name FROM UserInfoTable WHERE ID = @ID;";
            DataTable dt = Access.GetData(query, new SqlParameter("@ID", _userId));

            if (dt != null && dt.Rows.Count > 0)
                salesmanUsernameLabel.Text = $"{dt.Rows[0]["Name"]}'s Dashboard";
        }

        // ------------------------------------------------------------------ //
        //  Product grid
        // ------------------------------------------------------------------ //

        private void LoadProductData()
        {
            const string query =
                "SELECT P_ID, P_Name, P_Description, P_Price, P_Type, P_Stock " +
                "FROM ProductInfoTable WHERE ID = @ID;";

            DataTable dt = Access.GetData(query, new SqlParameter("@ID", _userId));

            if (dt == null)
            {
                MessageBox.Show("Failed to load product data.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.DataSource = dt;
            dgvProducts.Refresh();
            ClearProductFields();
            dgvProducts.ClearSelection();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int productId = Convert.ToInt32(
                    dgvProducts.Rows[e.RowIndex].Cells[0].Value);
                LoadProductFields(productId);
            }
        }

        private void LoadProductFields(int productId)
        {
            const string query =
                "SELECT P_ID, P_Name, P_Description, P_Type, P_Price, P_Stock, P_Image " +
                "FROM ProductInfoTable WHERE P_ID = @PID;";

            DataTable dt = Access.GetData(query, new SqlParameter("@PID", productId));
            if (dt == null || dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];
            txtID.Text           = row["P_ID"].ToString();
            txtProductName.Text  = row["P_Name"].ToString();
            rtxtProductDesc.Text = row["P_Description"].ToString();
            txtProductType.Text  = row["P_Type"].ToString();
            txtProductPrice.Text = row["P_Price"].ToString();
            txtProductStock.Text = row["P_Stock"].ToString();

            productImageBox.Image = BytesToImage(row["P_Image"] as byte[])
                                    ?? _defaultProductImage;
        }

        private void ClearProductFields()
        {
            txtID.Text           = string.Empty;
            txtProductName.Text  = string.Empty;
            rtxtProductDesc.Text = string.Empty;
            txtProductPrice.Text = string.Empty;
            txtProductType.Text  = string.Empty;
            txtProductStock.Text = string.Empty;
            _productImagePath    = string.Empty;
            productImageBox.Image = _defaultProductImage;
        }

        // ------------------------------------------------------------------ //
        //  Product image upload
        // ------------------------------------------------------------------ //

        private void btnProductUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title  = "Select Product Image";
                dlg.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _productImagePath = dlg.FileName;
                    productImageBox.Image = new Bitmap(_productImagePath);
                }
            }
        }

        // ------------------------------------------------------------------ //
        //  Add product
        // ------------------------------------------------------------------ //

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadAndValidateProductFields(
                    out string name, out string desc,
                    out string price, out string type, out string stock))
                return;

            byte[] imageBytes = ImageToBytes(_productImagePath);
            if (imageBytes == null) return;

            // BUG FIX: original code had "PDescription" (missing @) which caused
            // a runtime SqlException because the parameter was never bound.
            const string query =
                "INSERT INTO ProductInfoTable " +
                "(P_Name, P_Description, P_Price, P_Type, ID, P_Stock, P_Image) " +
                "VALUES (@PName, @PDescription, @PPrice, @PType, @ID, @PStock, @PImage);";

            int rows = Access.ExecuteNonQuery(query,
                new SqlParameter("@PName",        name),
                new SqlParameter("@PDescription", desc),
                new SqlParameter("@PPrice",       price),
                new SqlParameter("@PType",        type),
                new SqlParameter("@ID",           _userId),
                new SqlParameter("@PStock",       stock),
                new SqlParameter("@PImage",       imageBytes));

            if (rows == 1)
            {
                MessageBox.Show("Product added successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductData();
            }
            else
            {
                MessageBox.Show("Failed to add product. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------ //
        //  Update product
        // ------------------------------------------------------------------ //

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                ShowWarning("Please select a product from the list first.");
                return;
            }

            if (!TryReadAndValidateProductFields(
                    out string name, out string desc,
                    out string price, out string type, out string stock))
                return;

            int productId = Convert.ToInt32(txtID.Text);

            // Image update is optional — keep existing image if none selected.
            string query;
            SqlParameter[] parameters;

            if (!string.IsNullOrEmpty(_productImagePath))
            {
                byte[] imageBytes = ImageToBytes(_productImagePath);
                if (imageBytes == null) return;

                // BUG FIX: same missing-@ bug as in Add.
                query =
                    "UPDATE ProductInfoTable " +
                    "SET P_Name=@PName, P_Description=@PDescription, P_Price=@PPrice, " +
                    "P_Type=@PType, P_Stock=@PStock, P_Image=@PImage " +
                    "WHERE P_ID=@PID;";
                parameters = new[]
                {
                    new SqlParameter("@PName",        name),
                    new SqlParameter("@PDescription", desc),
                    new SqlParameter("@PPrice",       price),
                    new SqlParameter("@PType",        type),
                    new SqlParameter("@PStock",       stock),
                    new SqlParameter("@PImage",       imageBytes),
                    new SqlParameter("@PID",          productId)
                };
            }
            else
            {
                query =
                    "UPDATE ProductInfoTable " +
                    "SET P_Name=@PName, P_Description=@PDescription, P_Price=@PPrice, " +
                    "P_Type=@PType, P_Stock=@PStock " +
                    "WHERE P_ID=@PID;";
                parameters = new[]
                {
                    new SqlParameter("@PName",        name),
                    new SqlParameter("@PDescription", desc),
                    new SqlParameter("@PPrice",       price),
                    new SqlParameter("@PType",        type),
                    new SqlParameter("@PStock",       stock),
                    new SqlParameter("@PID",          productId)
                };
            }

            int rows = Access.ExecuteNonQuery(query, parameters);
            if (rows > 0)
            {
                MessageBox.Show("Product updated successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductData();
            }
            else
            {
                MessageBox.Show("Update failed. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------ //
        //  Delete product
        // ------------------------------------------------------------------ //

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                ShowWarning("Please select a product from the list first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.No) return;

            int productId = Convert.ToInt32(txtID.Text);

            const string query =
                "DELETE FROM ProductInfoTable WHERE P_ID = @PID;";

            int rows = Access.ExecuteNonQuery(query,
                new SqlParameter("@PID", productId));

            if (rows > 0)
            {
                MessageBox.Show("Product deleted successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductData();
            }
            else
            {
                MessageBox.Show("Delete failed. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadProductData();

        // ------------------------------------------------------------------ //
        //  Profile
        // ------------------------------------------------------------------ //

        private void btnProduct_Click(object sender, EventArgs e)
        {
            LoadProductData();
            productsPanel.Show();
            profilePanel.Hide();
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

        private void LoadProfileInfo()
        {
            const string query =
                "SELECT Name, Email, Password, Address, Shopname " +
                "FROM UserInfoTable WHERE ID = @ID;";
            DataTable dt = Access.GetData(query, new SqlParameter("@ID", _userId));

            if (dt == null || dt.Rows.Count == 0) return;

            txtProfileID.Text       = _userId.ToString();
            txtProfileName.Text     = dt.Rows[0]["Name"].ToString();
            txtProfilePassword.Text = dt.Rows[0]["Password"].ToString();
            txtProfileEmail.Text    = dt.Rows[0]["Email"].ToString();
            rtxtProfileAddress.Text = dt.Rows[0]["Address"].ToString();
            txtProfileShop.Text     = dt.Rows[0]["Shopname"].ToString();

            const string imgQuery = "SELECT Image FROM UserInfoTable WHERE ID = @ID;";
            byte[] imageBytes = Access.GetScalar(imgQuery,
                new SqlParameter("@ID", _userId)) as byte[];

            profilePicture.Image = BytesToImage(imageBytes);
        }

        private void btnProfileUpdate_Click(object sender, EventArgs e)
        {
            string name    = txtProfileName.Text.Trim();
            string email   = txtProfileEmail.Text.Trim();
            string pass    = txtProfilePassword.Text;
            string address = rtxtProfileAddress.Text.Trim();
            string shop    = txtProfileShop.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(shop))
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

            string hashedPassword = PasswordHelper.Hash(pass);

            string query;
            SqlParameter[] parameters;

            if (!string.IsNullOrEmpty(_profileImagePath))
            {
                byte[] imageBytes = ImageToBytes(_profileImagePath);
                if (imageBytes == null) return;

                query =
                    "UPDATE UserInfoTable " +
                    "SET Name=@Name, Email=@Email, Password=@Password, " +
                    "Address=@Address, Shopname=@Shopname, Image=@Image " +
                    "WHERE ID=@ID;";
                parameters = new[]
                {
                    new SqlParameter("@Name",     name),
                    new SqlParameter("@Email",    email),
                    new SqlParameter("@Password", hashedPassword),
                    new SqlParameter("@Address",  address),
                    new SqlParameter("@Shopname", shop),
                    new SqlParameter("@Image",    imageBytes),
                    new SqlParameter("@ID",       _userId)
                };
            }
            else
            {
                query =
                    "UPDATE UserInfoTable " +
                    "SET Name=@Name, Email=@Email, Password=@Password, " +
                    "Address=@Address, Shopname=@Shopname " +
                    "WHERE ID=@ID;";
                parameters = new[]
                {
                    new SqlParameter("@Name",     name),
                    new SqlParameter("@Email",    email),
                    new SqlParameter("@Password", hashedPassword),
                    new SqlParameter("@Address",  address),
                    new SqlParameter("@Shopname", shop),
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
        //  Validation helper
        // ------------------------------------------------------------------ //

        private bool TryReadAndValidateProductFields(
            out string name, out string desc,
            out string price, out string type, out string stock)
        {
            name  = txtProductName.Text.Trim();
            desc  = rtxtProductDesc.Text.Trim();
            price = txtProductPrice.Text.Trim();
            type  = txtProductType.Text.Trim();
            stock = txtProductStock.Text.Trim();

            if (string.IsNullOrWhiteSpace(name)  ||
                string.IsNullOrWhiteSpace(desc)  ||
                string.IsNullOrWhiteSpace(price) ||
                string.IsNullOrWhiteSpace(type)  ||
                string.IsNullOrWhiteSpace(stock))
            {
                ShowWarning("Please fill in all product fields.");
                return false;
            }

            if (!InputValidator.IsPositiveDecimal(price, out _))
            {
                ShowWarning("Price must be a positive number (e.g. 49.99).");
                return false;
            }

            if (!InputValidator.IsNonNegativeInt(stock, out _))
            {
                ShowWarning("Stock must be a whole number (0 or more).");
                return false;
            }

            return true;
        }

        // ------------------------------------------------------------------ //
        //  Utility
        // ------------------------------------------------------------------ //

        private static Image BytesToImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try { return Image.FromStream(new MemoryStream(bytes)); }
            catch { return null; }
        }

        private static byte[] ImageToBytes(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                ShowWarning("Please select a product image.");
                return null;
            }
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
