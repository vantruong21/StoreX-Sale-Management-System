using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoStoreSaleManagement
{
    public partial class Order : Form
    {
        SqlConnection connection;
        public Order()
        {
            InitializeComponent();
            connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true");
        }

        private void Order_Load(object sender, EventArgs e)
        {
            loadTableOrder();
            loadTableCustomer();
            loadTableOrderDetail();
        }
        private void loadTableOrder()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM Orders"; 
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewOrder.DataSource = dataTable; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }

        }
        private void loadTableCustomer()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM customer"; 
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewCustomer.DataSource = dataTable; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }
        }
        private void loadTableOrderDetail()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string query = "SELECT * FROM OrderDetails";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewOrderDetail.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            loadTableOrder();
        }

        private void tabPage2_Click_1(object sender, EventArgs e)
        {
            loadTableCustomer();
        }

        private void dataGridViewOrder_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewOrder.SelectedRows.Count == 0)
            {
                return;
            }
            DataGridViewRow selectionrow = dataGridViewOrder.SelectedRows[0];
            txtOrderID.Text = selectionrow.Cells["OrderID"].Value.ToString();
            DateTime orderDate = Convert.ToDateTime(selectionrow.Cells["OrderDate"].Value);
            OrderDate.Value = orderDate; 
            txtCustomerID.Text = selectionrow.Cells["CustomerID"].Value.ToString();
            txtEmployeeID.Text = selectionrow.Cells["EmployeeID"].Value.ToString();
            txtPaymentMethodID.Text = selectionrow.Cells["PaymentMethodID"].Value.ToString();
            txtTotalAmount.Text = selectionrow.Cells["TotalAmount"].Value.ToString();
            CbOrderStatus.SelectedItem = selectionrow.Cells["OrderStatus"].Value.ToString(); 
        }

        private void dataGridViewCustomer_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewCustomer.SelectedRows.Count == 0)
            {
                return;
            }
            DataGridViewRow selectionrow = dataGridViewCustomer.SelectedRows[0];
            txtCustomer_ID.Text = selectionrow.Cells["CustomerID"].Value.ToString();
            txtCustomerName.Text = selectionrow.Cells["CustomerName"].Value.ToString();
            txtCustomerEmail.Text = selectionrow.Cells["Email"].Value.ToString();
            txtCustomerPhone.Text = selectionrow.Cells["Phone"].Value.ToString();
            txtCustomerAdress.Text = selectionrow.Cells["Address"].Value.ToString();
        }
        private void clearCustomerFields()
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtCustomerEmail.Clear();
            txtCustomerPhone.Clear();
            txtCustomerAdress.Clear();
        }
        private void clearOrderFields()
        {
            txtOrderID.Clear();
            DateTime orderDate = DateTime.Now; 
            txtCustomerID.Clear();
            txtEmployeeID.Clear();
            txtPaymentMethodID.Clear();
            txtTotalAmount.Clear();
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string insert = "INSERT INTO Orders (OrderID, OrderDate, CustomerID, EmployeeID, PaymentMethodID, TotalAmount, OrderStatus) VALUES (@OrderID, @OrderDate, @CustomerID, @EmpoyeeID, @PaymentMethodID, @TotalAmount, @OrderStatus)";
                    SqlCommand cmd = new SqlCommand(insert, connection);
                    cmd.Parameters.Add("@OrderID", SqlDbType.Int).Value = Convert.ToInt32(txtOrderID.Text);
                    cmd.Parameters.Add("@OrderDate", SqlDbType.DateTime).Value = DateTime.Now; 
                    cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = Convert.ToInt32(txtCustomerID.Text);
                    cmd.Parameters.Add("@EmpoyeeID", SqlDbType.Int).Value = Convert.ToInt32(txtEmployeeID.Text);
                    cmd.Parameters.Add("@PaymentMethodID", SqlDbType.Int).Value = Convert.ToInt32(txtPaymentMethodID.Text);
                    cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = Convert.ToDecimal(txtTotalAmount.Text);
                    cmd.Parameters.Add("@OrderStatus", SqlDbType.VarChar).Value = CbOrderStatus.SelectedItem.ToString();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Add Order successfully!");
                    loadTableOrder(); 
                    clearOrderFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewOrderDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {
            loadTableOrderDetail();
        }

        private void btnCustomerAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true")) 
                {
                    connection.Open();
                    string insert = "INSERT INTO customer (CustomerID, CustomerName, Email, Phone, Address) VALUES (@CustomerID, @CustomerName, @Email, @Phone, @Address)";
                    SqlCommand cmd = new SqlCommand(insert, connection);
                    cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = Convert.ToInt32(txtCustomer_ID.Text);
                    cmd.Parameters.Add("@CustomerName", SqlDbType.VarChar).Value = txtCustomerName.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = txtCustomerEmail.Text;
                    cmd.Parameters.Add("@Phone", SqlDbType.Int).Value = txtCustomerPhone.Text;
                    cmd.Parameters.Add("@Address", SqlDbType.VarChar).Value = txtCustomerAdress.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Add Customer successfully!");
                    loadTableCustomer();
                    clearCustomerFields();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error system: " + ex.Message);
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    string updateQuery = "UPDATE Orders SET OrderStatus = 'Completed' WHERE OrderStatus = 'Pending'";
                    SqlCommand cmd = new SqlCommand(updateQuery, connection);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Update Status Successfully!");
                    loadTableOrder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error System" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadTableOrderDetail();
            MessageBox.Show("All data has been updated to the latest!");
        }
    }

}