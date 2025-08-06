using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DemoStoreSaleManagement
{
    public partial class Main : Form
    {
        private int EmployeeID;    
        private int authorityLevel; 
        private string user_name;


        public Main( int authorityLevel, string user_name)
        {
            InitializeComponent();
            this.authorityLevel = authorityLevel;
            SetuoUIAuthority();
            UpdateWelcomeLabel(user_name, authorityLevel);

        }
        
        private void SetuoUIAuthority()
        {
            switch (authorityLevel)
            {
                case 2: // EmployeeSale
                    btnProduct.Enabled = false;
                    btnManagement.Enabled = false;
                    btnReport.Enabled = false;
                    break;
                case 3: // Warehouse
                    btnManagement.Enabled = false;
                    btnOrder.Enabled = false;
                    btnReport.Enabled = false;
                    break;
                
                case 5: // Admin 
                    btnManagement.Enabled = true;
                    btnProduct.Enabled = true;
                    btnOrder.Enabled = true;
                    btnReport.Enabled = true;
                    btnLogOut.Enabled = true;
                    break;
                default:
                    MessageBox.Show("Account not allowed access!");
                    this.Close();
                    break;
            }
        }   

        private void activeChildForm(Form childForm)
        {
            if (this.panelContaint.Controls.Count > 0)
                this.panelContaint.Controls.RemoveAt(0);

            childForm.TopLevel = false; 
            childForm.FormBorderStyle = FormBorderStyle.None; 
            childForm.Dock = DockStyle.Fill; 

            this.panelContaint.Controls.Add(childForm);
            childForm.Show(); 
        }

        private void btnManagement_Click_1(object sender, EventArgs e)
        {
            activeChildForm(new Management());
        }

        private void btnProduct_Click_1(object sender, EventArgs e)
        {
            activeChildForm(new Product());
        }

        private void btnOrder_Click_1(object sender, EventArgs e)
        {
            activeChildForm(new Order());
        }

        private void btnReport_Click_1(object sender, EventArgs e)
        {
            activeChildForm(new Report());
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            Login login = new Login(); 
            login.ShowDialog(); 
            this.Dispose(); 

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "HH:mm:ss  dddd, dd/MM/yyyy";
            dateTimePicker1.Value = DateTime.Now;
            Timer timer = new Timer { Interval = 1000 };
            timer.Tick += (s, args) => dateTimePicker1.Value = DateTime.Now;
            timer.Start();
        }

       

        private void UpdateWelcomeLabel(string username, int authorityLevel)
        {
            string role = string.Empty;
            switch (authorityLevel)
            {
                
                case 2: // EmployeeSale
                    role = "Sales Employee";
                    break;
                case 3: // Warehouse
                    role = "Warehouse Staff";
                    break;
                case 5: // Admin
                    role = "Administrator";
                    break;
                default:
                    break;
            }
            lbUser.Text =$"Welcome, { username} ({role})";
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }
    }
}
