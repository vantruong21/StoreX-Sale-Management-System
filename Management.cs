using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DemoStoreSaleManagement
{
    public partial class Management : Form
    {
        SqlConnection connection;
        public Management()
        {
            InitializeComponent();
            connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true");
        }



        private void Management_Load(object sender, EventArgs e)
        {
            loadTableEmployee();
            loadTableCategory();
            loadTableSupplier();

        }


        private void loadTableEmployee()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM employee";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewEmployee.DataSource = dataTable; // DataGridView cho tab Employee Management
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }
        }
        private void loadTableCategory()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM category";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewCategory.DataSource = dataTable; // DataGridView cho tab Employee Management
                    dataGridViewCategory.Columns["Description"].Width = 200;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system" + ex.Message);
            }
        }
        private void loadTableSupplier()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM supplier";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewSupplier.DataSource = dataTable; // DataGridView cho tab Employee Management
                    dataGridViewSupplier.Columns["Email"].Width = 140;
                    dataGridViewSupplier.Columns["Address"].Width = 110;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system" + ex.Message);
            }
        }

        private void tabEmployeeManagement_Click(object sender, EventArgs e)
        {
            loadTableEmployee();
        }
        private void tabCategoryManagement_Click(object sender, EventArgs e)
        {
            loadTableCategory();
        }
        private void tabSupplierManagement_Click(object sender, EventArgs e)
        {
            loadTableSupplier();
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSupplierDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Do you want to delete this supplier?", "Delete Supplier", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                    {
                        connection.Open();
                        string delete = "DELETE FROM supplier WHERE SupplierID = @SupplierID";
                        SqlCommand cmd = new SqlCommand(delete, connection);
                        cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = Convert.ToInt32(txtSupplierID.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Delete supplier successfully!");
                        loadTableSupplier(); // Load data after deletion
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error system: " + ex.Message);
                }
            }
        }

        private void dataGridViewSupplier_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewSupplier.SelectedRows.Count == 0)
            {
                return; // No selected rows, exit the method
            }
            DataGridViewRow selectedRow = dataGridViewSupplier.SelectedRows[0];
            txtSupplierID.Text = selectedRow.Cells["SupplierID"].Value.ToString();
            txtSupplierName.Text = selectedRow.Cells["SupplierName"].Value.ToString();
            txtSupplierPhone.Text = selectedRow.Cells["Phone"].Value.ToString();
            txtSupplierEmail.Text = selectedRow.Cells["Email"].Value.ToString();
            txtSupplierAdress.Text = selectedRow.Cells["Address"].Value.ToString();
        }

        private void dataGridViewEmployee_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewEmployee.SelectedRows.Count == 0)
            {
                return; // No selected rows, exit the method
            }
            DataGridViewRow selectedRow = dataGridViewEmployee.SelectedRows[0];
            txtEmployeeID.Text = selectedRow.Cells["EmployeeID"].Value.ToString();
            txtEmployeeName.Text = selectedRow.Cells["EmployeeName"].Value.ToString();
            txtPosition.Text = selectedRow.Cells["Position"].Value.ToString();
            txtAuthorityLevel.Text = selectedRow.Cells["AuthorityLevel"].Value.ToString();
            txtUserName.Text = selectedRow.Cells["UserName"].Value.ToString();
            txtPassword.Text = selectedRow.Cells["Password"].Value.ToString();
        }

        private void dataGridViewCategory_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewCategory.SelectedRows.Count == 0)
            {
                return; // No selected rows, exit the method
            }
            DataGridViewRow selectedRow = dataGridViewCategory.SelectedRows[0];
            txtCategoryID.Text = selectedRow.Cells["CategoryID"].Value.ToString();
            txtCategoryName.Text = selectedRow.Cells["CategoryName"].Value.ToString();
            txtCategoryDescription.Text = selectedRow.Cells["Description"].Value.ToString();
        }

        private void btnEmployeeDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Do you want to delete this Employee?", "Delete Employee", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                    {
                        connection.Open();
                        string delete = "DELETE FROM employee WHERE EmployeeID = @EmployeeID";
                        SqlCommand cmd = new SqlCommand(delete, connection);
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Convert.ToInt32(txtEmployeeID.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Delete supplier successfully!");
                        loadTableEmployee(); // Load data after deletion
                        clearEmployeeFields(); // Clear input fields after deletion
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error system: " + ex.Message);
                }
            }
        }

        private void btnEmployeeAdd_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string insert = "INSERT INTO employee (EmployeeID,EmployeeName, Position, AuthorityLevel, Username, Password) VALUES (@EmployeeID, @EmployeeName, @Position, @AuthorityLevel, @Username, @Password)";
                    SqlCommand cmd = new SqlCommand(insert, connection);
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Convert.ToInt32(txtEmployeeID.Text);
                    cmd.Parameters.Add("@EmployeeName", SqlDbType.VarChar).Value = txtEmployeeName.Text;
                    cmd.Parameters.Add("@Position", SqlDbType.VarChar).Value = txtPosition.Text;
                    cmd.Parameters.Add("@AuthorityLevel", SqlDbType.Int).Value = Convert.ToInt32(txtAuthorityLevel.Text);
                    cmd.Parameters.Add("@Username", SqlDbType.VarChar).Value = txtUserName.Text;
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar).Value = txtPassword.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Add Employee successfully!");
                    loadTableEmployee(); // Load data after insertion
                    clearEmployeeFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }
        }


        private void clearSuppierFields()
        {
            txtSupplierID.Clear();
            txtSupplierName.Clear();
            txtSupplierPhone.Clear();
            txtSupplierEmail.Clear();
            txtSupplierAdress.Clear();
        }
        private void clearEmployeeFields()
        {
            txtEmployeeID.Clear();
            txtEmployeeName.Clear();
            txtPosition.Clear();
            txtAuthorityLevel.Clear();
            txtUserName.Clear();
            txtPassword.Clear();
        }
        private void clearCategoryFields()
        {
            txtCategoryID.Clear();
            txtCategoryName.Clear();
            txtCategoryDescription.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCategoryAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string insert = "INSERT INTO category (CategoryID, CategoryName, Description) VALUES (@CategoryID, @CategoryName, @Description)";
                    SqlCommand cmd = new SqlCommand(insert, connection);
                    cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = txtCategoryID.Text;
                    cmd.Parameters.Add("@CategoryName", SqlDbType.VarChar).Value = txtCategoryName.Text;
                    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = txtCategoryDescription.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Add Category successfully!");
                    loadTableCategory(); // Load data after insertion
                    clearCategoryFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }
        }

        private void btnCategoryDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Do you want to delete this Category?", "Delete Category", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                    {
                        connection.Open();
                        string delete = "DELETE FROM category WHERE CategoryID = @CategoryID";
                        SqlCommand cmd = new SqlCommand(delete, connection);
                        cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = Convert.ToInt32(txtCategoryID.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Delete supplier successfully!");
                        loadTableCategory(); // Load data after deletion
                        clearCategoryFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error system: " + ex.Message);
                }
            }
        }

        private void btnSupplierAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string insert = "INSERT INTO supplier (SupplierID, SupplierName, Phone, Email, Address) VALUES (@SupplierID, @SupplierName, @Phone, @Email, @Address)";
                    SqlCommand cmd = new SqlCommand(insert, connection);
                    cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = txtSupplierID.Text;
                    cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = txtSupplierName.Text;
                    cmd.Parameters.Add("@Phone", SqlDbType.VarChar).Value = txtSupplierPhone.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = txtSupplierEmail.Text;
                    cmd.Parameters.Add("@Address", SqlDbType.VarChar).Value = txtSupplierAdress.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Add Supplier successfully!");
                    loadTableSupplier(); // Load data after insertion
                    clearSuppierFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }
        }

        private void btnEmployeeEdit_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string edit = "UPDATE employee SET EmployeeName = @EmployeeName, Position = @Position, AuthorityLevel = @AuthorityLevel, Username = @Username, Password = @Password WHERE EmployeeID = @EmployeeID";
                    SqlCommand cmd = new SqlCommand(edit, connection);
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Convert.ToInt32(txtEmployeeID.Text);
                    cmd.Parameters.Add("@EmployeeName", SqlDbType.VarChar).Value = txtEmployeeName.Text;
                    cmd.Parameters.Add("@Position", SqlDbType.VarChar).Value = txtPosition.Text;
                    cmd.Parameters.Add("@AuthorityLevel", SqlDbType.Int).Value = Convert.ToInt32(txtAuthorityLevel.Text);
                    cmd.Parameters.Add("@Username", SqlDbType.VarChar).Value = txtUserName.Text;
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar).Value = txtPassword.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Edit Employee successfully!");
                    loadTableEmployee(); // Load data after update
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }
        }

        private void btnCategoryEdit_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                { 
                    connection.Open();
                    string edit = "UPDATE category SET CategoryName = @CategoryName, Description = @Description WHERE CategoryID = @CategoryID";
                    SqlCommand cmd = new SqlCommand(edit, connection);
                    cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = Convert.ToInt32(txtCategoryID.Text);
                    cmd.Parameters.Add("@CategoryName", SqlDbType.VarChar).Value = txtCategoryName.Text;
                    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = txtCategoryDescription.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Edit Category successfully!");
                    loadTableCategory(); // Load data after update
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }

        }

        private void btnSupplierEdit_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string edit = "UPDATE supplier SET SupplierName = @SupplierName, Phone = @Phone, Email = @Email, Address = @Address WHERE SupplierID = @SupplierID";
                    SqlCommand cmd = new SqlCommand(edit, connection);
                    cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = Convert.ToInt32(txtSupplierID.Text);
                    cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = txtSupplierName.Text;
                    cmd.Parameters.Add("@Phone", SqlDbType.VarChar).Value = txtSupplierPhone.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = txtSupplierEmail.Text;
                    cmd.Parameters.Add("@Address", SqlDbType.VarChar).Value = txtSupplierAdress.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Edit Supplier successfully!");
                    loadTableSupplier(); // Load data after update
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }
        }
    }
}







