using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Grocery_Management_System
{
    /// <summary>
    /// Admin dashboard — was previously an empty stub (just InitializeComponent).
    /// Now provides user management and a platform-wide product overview.
    /// </summary>
    public partial class AdminDashboard : Form
    {
        private readonly int _adminId;

        public AdminDashboard(int adminId)
        {
            _adminId = adminId;
            InitializeComponent();
        }

        // ------------------------------------------------------------------ //
        //  Form load
        // ------------------------------------------------------------------ //

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            UpdateDashboardTitle();
            LoadStats();
            LoadAllUsers();
            LoadAllProducts();
        }

        // ------------------------------------------------------------------ //
        //  Title
        // ------------------------------------------------------------------ //

        private void UpdateDashboardTitle()
        {
            const string query = "SELECT Name FROM UserInfoTable WHERE ID = @ID;";
            DataTable dt = Access.GetData(query, new SqlParameter("@ID", _adminId));
            if (dt != null && dt.Rows.Count > 0)
                adminUsernameLabel.Text = $"Admin: {dt.Rows[0]["Name"]}";
        }

        // ------------------------------------------------------------------ //
        //  Platform statistics
        // ------------------------------------------------------------------ //

        private void LoadStats()
        {
            DataTable dt = Access.GetData(
                "SELECT Type, COUNT(*) AS Total " +
                "FROM UserInfoTable " +
                "GROUP BY Type;");

            int customers = 0, salesmen = 0, admins = 0;
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    switch (row["Type"].ToString())
                    {
                        case "Customer": customers = Convert.ToInt32(row["Total"]); break;
                        case "Salesman": salesmen  = Convert.ToInt32(row["Total"]); break;
                        case "Admin":    admins    = Convert.ToInt32(row["Total"]); break;
                    }
                }
            }

            DataTable products = Access.GetData(
                "SELECT COUNT(*) AS Total FROM ProductInfoTable;");
            int totalProducts = products != null && products.Rows.Count > 0
                ? Convert.ToInt32(products.Rows[0]["Total"]) : 0;

            lblStatCustomers.Text = $"Customers: {customers}";
            lblStatSalesmen.Text  = $"Salesmen:  {salesmen}";
            lblStatAdmins.Text    = $"Admins:    {admins}";
            lblStatProducts.Text  = $"Products:  {totalProducts}";
        }

        // ------------------------------------------------------------------ //
        //  All-users grid
        // ------------------------------------------------------------------ //

        private void LoadAllUsers()
        {
            const string query =
                "SELECT ID, Name, Email, Type, Address, Shopname " +
                "FROM UserInfoTable ORDER BY Type, Name;";
            DataTable dt = Access.GetData(query);

            if (dt != null)
            {
                dgvUsers.AutoGenerateColumns = true;
                dgvUsers.DataSource = dt;
                dgvUsers.Refresh();
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a user row first.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);

            if (selectedId == _adminId)
            {
                MessageBox.Show("You cannot delete your own admin account.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Delete this user and all their products?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.No) return;

            // Delete products first (foreign-key constraint)
            Access.ExecuteNonQuery(
                "DELETE FROM ProductInfoTable WHERE ID = @ID;",
                new SqlParameter("@ID", selectedId));

            int rows = Access.ExecuteNonQuery(
                "DELETE FROM UserInfoTable WHERE ID = @ID;",
                new SqlParameter("@ID", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("User deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStats();
                LoadAllUsers();
            }
            else
            {
                MessageBox.Show("Delete failed.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------ //
        //  All-products grid
        // ------------------------------------------------------------------ //

        private void LoadAllProducts()
        {
            const string query =
                "SELECT p.P_ID, p.P_Name, p.P_Price, p.P_Type, p.P_Stock, " +
                "       u.Name AS SellerName " +
                "FROM ProductInfoTable p " +
                "JOIN UserInfoTable u ON p.ID = u.ID " +
                "ORDER BY u.Name, p.P_Name;";

            DataTable dt = Access.GetData(query);
            if (dt != null)
            {
                dgvProducts.AutoGenerateColumns = true;
                dgvProducts.DataSource = dt;
                dgvProducts.Refresh();
            }
        }

        private void btnRefreshUsers_Click(object sender, EventArgs e)
        {
            LoadStats();
            LoadAllUsers();
        }

        private void btnRefreshProducts_Click(object sender, EventArgs e) =>
            LoadAllProducts();
    }
}
