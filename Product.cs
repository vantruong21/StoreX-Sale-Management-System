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

namespace DemoStoreSaleManagement
{
    public partial class Product : Form
    {
        SqlConnection connection;
        public Product()
        {
            InitializeComponent();
            connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true");
        }

        private void Product_Load(object sender, EventArgs e)
        {
            loadTableProduct();
            loadTableInventory();
        }

        private void loadTableProduct()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM Product"; 
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewProduct.DataSource = dataTable; 
                    dataGridViewProduct.Columns["Description"].Width = 140;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }
        }
        private void loadTableInventory()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM Category"; 
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewInventory.DataSource = dataTable; // DataGridView cho tab Inventory Management
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            loadTableProduct();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
            loadTableInventory();
        }

        private void dataGridViewProduct_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewProduct.SelectedRows.Count == 0)
            {
                return;
            }
            DataGridViewRow selectedRow = dataGridViewProduct.SelectedRows[0];
            txtProductID.Text = selectedRow.Cells["ProductID"].Value.ToString();
            txtProductName.Text = selectedRow.Cells["ProductName"].Value.ToString();
            txtPrice.Text = selectedRow.Cells["Price"].Value.ToString();
            txtStockQuantity.Text = selectedRow.Cells["StockQuantity"].Value.ToString();
            txtCategoryID.Text = selectedRow.Cells["CategoryID"].Value.ToString();
            txtSupplierID.Text = selectedRow.Cells["SupplierID"].Value.ToString();
            txtDescription.Text = selectedRow.Cells["Description"].Value.ToString();

        }

        private void dataGridViewInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewInventory.SelectedRows.Count == 0)
            {
                return;
            }
            DataGridViewRow selectedRow = dataGridViewInventory.SelectedRows[0];
            txtCategory_ID.Text = selectedRow.Cells["CategoryID"].Value.ToString();
            txtCategoryName.Text = selectedRow.Cells["CategoryName"].Value.ToString();
            txtCategoryDescription.Text = selectedRow.Cells["Description"].Value.ToString();
        }
        private void clearProductFields()
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtStockQuantity.Clear();
            txtCategoryID.Clear();
            txtSupplierID.Clear();
            txtDescription.Clear();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "INSERT INTO Product (ProductID, ProductName, Price, StockQuantity, CategoryID , SupplierID, Description) " +
                        "VALUES (@ProductID, @ProductName, @Price, @StockQuantity, @CategoryID, @SupplierID, @Description)";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.Add("@ProductID",SqlDbType.Int).Value = Convert.ToInt32(txtProductID.Text); 
                    cmd.Parameters.Add("@ProductName",SqlDbType.VarChar).Value = txtProductName.Text;
                    cmd.Parameters.Add("@Price", SqlDbType.Int).Value = Convert.ToDecimal(txtPrice.Text);
                    cmd.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = Convert.ToInt32(txtStockQuantity.Text);
                    cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = Convert.ToInt32(txtCategoryID.Text);
                    cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = Convert.ToInt32(txtSupplierID.Text); 
                    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = txtDescription.Text; 
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product added successfully.");
                    loadTableProduct();
                    clearProductFields();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadTableInventory();
            MessageBox.Show("Inventory refreshed successfully.");
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            loadTableProduct();
            MessageBox.Show("Product stock updated successfully.");
        }
    }
}
