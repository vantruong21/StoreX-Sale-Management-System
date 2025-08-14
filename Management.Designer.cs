namespace DemoStoreSaleManagement
{
    partial class Management
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabEmployeeManagement = new System.Windows.Forms.TabPage();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAuthorityLevel = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtEmployeeName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEmployeeID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEmployeeEdit = new System.Windows.Forms.Button();
            this.btnEmployeeAdd = new System.Windows.Forms.Button();
            this.btnEmployeeDelete = new System.Windows.Forms.Button();
            this.dataGridViewEmployee = new System.Windows.Forms.DataGridView();
            this.tabCategoryManagement = new System.Windows.Forms.TabPage();
            this.txtCategoryDescription = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtCategoryID = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnCategoryEdit = new System.Windows.Forms.Button();
            this.btnCategoryAdd = new System.Windows.Forms.Button();
            this.btnCategoryDelete = new System.Windows.Forms.Button();
            this.dataGridViewCategory = new System.Windows.Forms.DataGridView();
            this.tabSupplierManagement = new System.Windows.Forms.TabPage();
            this.txtSupplierAdress = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSupplierEmail = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSupplierPhone = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtSupplierID = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.btnSupplierEdit = new System.Windows.Forms.Button();
            this.btnSupplierAdd = new System.Windows.Forms.Button();
            this.btnSupplierDelete = new System.Windows.Forms.Button();
            this.dataGridViewSupplier = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabEmployeeManagement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmployee)).BeginInit();
            this.tabCategoryManagement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCategory)).BeginInit();
            this.tabSupplierManagement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSupplier)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabEmployeeManagement);
            this.tabControl1.Controls.Add(this.tabCategoryManagement);
            this.tabControl1.Controls.Add(this.tabSupplierManagement);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(0, 0);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(799, 439);
            this.tabControl1.TabIndex = 0;
            // 
            // tabEmployeeManagement
            // 
            this.tabEmployeeManagement.Controls.Add(this.txtUserName);
            this.tabEmployeeManagement.Controls.Add(this.label14);
            this.tabEmployeeManagement.Controls.Add(this.txtPassword);
            this.tabEmployeeManagement.Controls.Add(this.label13);
            this.tabEmployeeManagement.Controls.Add(this.txtAuthorityLevel);
            this.tabEmployeeManagement.Controls.Add(this.label3);
            this.tabEmployeeManagement.Controls.Add(this.txtPosition);
            this.tabEmployeeManagement.Controls.Add(this.label4);
            this.tabEmployeeManagement.Controls.Add(this.txtEmployeeName);
            this.tabEmployeeManagement.Controls.Add(this.label2);
            this.tabEmployeeManagement.Controls.Add(this.txtEmployeeID);
            this.tabEmployeeManagement.Controls.Add(this.label1);
            this.tabEmployeeManagement.Controls.Add(this.btnEmployeeEdit);
            this.tabEmployeeManagement.Controls.Add(this.btnEmployeeAdd);
            this.tabEmployeeManagement.Controls.Add(this.btnEmployeeDelete);
            this.tabEmployeeManagement.Controls.Add(this.dataGridViewEmployee);
            this.tabEmployeeManagement.Location = new System.Drawing.Point(4, 22);
            this.tabEmployeeManagement.Name = "tabEmployeeManagement";
            this.tabEmployeeManagement.Padding = new System.Windows.Forms.Padding(3);
            this.tabEmployeeManagement.Size = new System.Drawing.Size(791, 413);
            this.tabEmployeeManagement.TabIndex = 0;
            this.tabEmployeeManagement.Text = "Employee Management";
            this.tabEmployeeManagement.UseVisualStyleBackColor = true;
            this.tabEmployeeManagement.Click += new System.EventHandler(this.tabEmployeeManagement_Click);
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(652, 270);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(116, 20);
            this.txtUserName.TabIndex = 15;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(649, 254);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(57, 13);
            this.label14.TabIndex = 14;
            this.label14.Text = "UserName";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(652, 324);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(116, 20);
            this.txtPassword.TabIndex = 13;
            this.txtPassword.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(649, 308);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 13);
            this.label13.TabIndex = 12;
            this.label13.Text = "Password";
            // 
            // txtAuthorityLevel
            // 
            this.txtAuthorityLevel.Location = new System.Drawing.Point(652, 213);
            this.txtAuthorityLevel.Name = "txtAuthorityLevel";
            this.txtAuthorityLevel.Size = new System.Drawing.Size(116, 20);
            this.txtAuthorityLevel.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(649, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Authority Level";
            // 
            // txtPosition
            // 
            this.txtPosition.Location = new System.Drawing.Point(652, 153);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(116, 20);
            this.txtPosition.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(649, 137);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Position";
            // 
            // txtEmployeeName
            // 
            this.txtEmployeeName.Location = new System.Drawing.Point(652, 97);
            this.txtEmployeeName.Name = "txtEmployeeName";
            this.txtEmployeeName.Size = new System.Drawing.Size(116, 20);
            this.txtEmployeeName.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(649, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Employee Name";
            // 
            // txtEmployeeID
            // 
            this.txtEmployeeID.Location = new System.Drawing.Point(652, 37);
            this.txtEmployeeID.Name = "txtEmployeeID";
            this.txtEmployeeID.Size = new System.Drawing.Size(116, 20);
            this.txtEmployeeID.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(649, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "EmployeeID";
            // 
            // btnEmployeeEdit
            // 
            this.btnEmployeeEdit.Location = new System.Drawing.Point(18, 346);
            this.btnEmployeeEdit.Name = "btnEmployeeEdit";
            this.btnEmployeeEdit.Size = new System.Drawing.Size(123, 36);
            this.btnEmployeeEdit.TabIndex = 1;
            this.btnEmployeeEdit.Text = "Edit";
            this.btnEmployeeEdit.UseVisualStyleBackColor = true;
            this.btnEmployeeEdit.Click += new System.EventHandler(this.btnEmployeeEdit_Click);
            // 
            // btnEmployeeAdd
            // 
            this.btnEmployeeAdd.Location = new System.Drawing.Point(244, 346);
            this.btnEmployeeAdd.Name = "btnEmployeeAdd";
            this.btnEmployeeAdd.Size = new System.Drawing.Size(123, 36);
            this.btnEmployeeAdd.TabIndex = 2;
            this.btnEmployeeAdd.Text = "Add";
            this.btnEmployeeAdd.UseVisualStyleBackColor = true;
            this.btnEmployeeAdd.Click += new System.EventHandler(this.btnEmployeeAdd_Click);
            // 
            // btnEmployeeDelete
            // 
            this.btnEmployeeDelete.Location = new System.Drawing.Point(461, 346);
            this.btnEmployeeDelete.Name = "btnEmployeeDelete";
            this.btnEmployeeDelete.Size = new System.Drawing.Size(123, 36);
            this.btnEmployeeDelete.TabIndex = 3;
            this.btnEmployeeDelete.Text = "Delete";
            this.btnEmployeeDelete.UseVisualStyleBackColor = true;
            this.btnEmployeeDelete.Click += new System.EventHandler(this.btnEmployeeDelete_Click);
            // 
            // dataGridViewEmployee
            // 
            this.dataGridViewEmployee.AllowUserToAddRows = false;
            this.dataGridViewEmployee.AllowUserToDeleteRows = false;
            this.dataGridViewEmployee.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEmployee.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewEmployee.Name = "dataGridViewEmployee";
            this.dataGridViewEmployee.ReadOnly = true;
            this.dataGridViewEmployee.Size = new System.Drawing.Size(618, 325);
            this.dataGridViewEmployee.TabIndex = 0;
            this.dataGridViewEmployee.SelectionChanged += new System.EventHandler(this.dataGridViewEmployee_SelectionChanged);
            // 
            // tabCategoryManagement
            // 
            this.tabCategoryManagement.Controls.Add(this.txtCategoryDescription);
            this.tabCategoryManagement.Controls.Add(this.label6);
            this.tabCategoryManagement.Controls.Add(this.txtCategoryName);
            this.tabCategoryManagement.Controls.Add(this.label7);
            this.tabCategoryManagement.Controls.Add(this.txtCategoryID);
            this.tabCategoryManagement.Controls.Add(this.label8);
            this.tabCategoryManagement.Controls.Add(this.btnCategoryEdit);
            this.tabCategoryManagement.Controls.Add(this.btnCategoryAdd);
            this.tabCategoryManagement.Controls.Add(this.btnCategoryDelete);
            this.tabCategoryManagement.Controls.Add(this.dataGridViewCategory);
            this.tabCategoryManagement.Location = new System.Drawing.Point(4, 22);
            this.tabCategoryManagement.Name = "tabCategoryManagement";
            this.tabCategoryManagement.Padding = new System.Windows.Forms.Padding(3);
            this.tabCategoryManagement.Size = new System.Drawing.Size(791, 413);
            this.tabCategoryManagement.TabIndex = 1;
            this.tabCategoryManagement.Text = "Category Management";
            this.tabCategoryManagement.UseVisualStyleBackColor = true;
            this.tabCategoryManagement.Click += new System.EventHandler(this.tabCategoryManagement_Click);
            // 
            // txtCategoryDescription
            // 
            this.txtCategoryDescription.Location = new System.Drawing.Point(637, 203);
            this.txtCategoryDescription.Name = "txtCategoryDescription";
            this.txtCategoryDescription.Size = new System.Drawing.Size(116, 20);
            this.txtCategoryDescription.TabIndex = 21;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(634, 187);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 13);
            this.label6.TabIndex = 20;
            this.label6.Text = "Description";
            // 
            // txtCategoryName
            // 
            this.txtCategoryName.Location = new System.Drawing.Point(637, 147);
            this.txtCategoryName.Name = "txtCategoryName";
            this.txtCategoryName.Size = new System.Drawing.Size(116, 20);
            this.txtCategoryName.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(634, 131);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 13);
            this.label7.TabIndex = 18;
            this.label7.Text = "Category Name";
            // 
            // txtCategoryID
            // 
            this.txtCategoryID.Location = new System.Drawing.Point(637, 87);
            this.txtCategoryID.Name = "txtCategoryID";
            this.txtCategoryID.Size = new System.Drawing.Size(116, 20);
            this.txtCategoryID.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(634, 71);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 13);
            this.label8.TabIndex = 16;
            this.label8.Text = "Category ID";
            // 
            // btnCategoryEdit
            // 
            this.btnCategoryEdit.Location = new System.Drawing.Point(8, 350);
            this.btnCategoryEdit.Name = "btnCategoryEdit";
            this.btnCategoryEdit.Size = new System.Drawing.Size(123, 36);
            this.btnCategoryEdit.TabIndex = 13;
            this.btnCategoryEdit.Text = "Edit";
            this.btnCategoryEdit.UseVisualStyleBackColor = true;
            this.btnCategoryEdit.Click += new System.EventHandler(this.btnCategoryEdit_Click);
            // 
            // btnCategoryAdd
            // 
            this.btnCategoryAdd.Location = new System.Drawing.Point(223, 350);
            this.btnCategoryAdd.Name = "btnCategoryAdd";
            this.btnCategoryAdd.Size = new System.Drawing.Size(123, 36);
            this.btnCategoryAdd.TabIndex = 14;
            this.btnCategoryAdd.Text = "Add";
            this.btnCategoryAdd.UseVisualStyleBackColor = true;
            this.btnCategoryAdd.Click += new System.EventHandler(this.btnCategoryAdd_Click);
            // 
            // btnCategoryDelete
            // 
            this.btnCategoryDelete.Location = new System.Drawing.Point(450, 350);
            this.btnCategoryDelete.Name = "btnCategoryDelete";
            this.btnCategoryDelete.Size = new System.Drawing.Size(123, 36);
            this.btnCategoryDelete.TabIndex = 15;
            this.btnCategoryDelete.Text = "Delete";
            this.btnCategoryDelete.UseVisualStyleBackColor = true;
            this.btnCategoryDelete.Click += new System.EventHandler(this.btnCategoryDelete_Click);
            // 
            // dataGridViewCategory
            // 
            this.dataGridViewCategory.AllowUserToAddRows = false;
            this.dataGridViewCategory.AllowUserToDeleteRows = false;
            this.dataGridViewCategory.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCategory.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewCategory.Name = "dataGridViewCategory";
            this.dataGridViewCategory.ReadOnly = true;
            this.dataGridViewCategory.Size = new System.Drawing.Size(593, 325);
            this.dataGridViewCategory.TabIndex = 12;
            this.dataGridViewCategory.SelectionChanged += new System.EventHandler(this.dataGridViewCategory_SelectionChanged);
            // 
            // tabSupplierManagement
            // 
            this.tabSupplierManagement.Controls.Add(this.txtSupplierAdress);
            this.tabSupplierManagement.Controls.Add(this.label5);
            this.tabSupplierManagement.Controls.Add(this.txtSupplierEmail);
            this.tabSupplierManagement.Controls.Add(this.label9);
            this.tabSupplierManagement.Controls.Add(this.txtSupplierPhone);
            this.tabSupplierManagement.Controls.Add(this.label10);
            this.tabSupplierManagement.Controls.Add(this.txtSupplierName);
            this.tabSupplierManagement.Controls.Add(this.label11);
            this.tabSupplierManagement.Controls.Add(this.txtSupplierID);
            this.tabSupplierManagement.Controls.Add(this.label12);
            this.tabSupplierManagement.Controls.Add(this.btnSupplierEdit);
            this.tabSupplierManagement.Controls.Add(this.btnSupplierAdd);
            this.tabSupplierManagement.Controls.Add(this.btnSupplierDelete);
            this.tabSupplierManagement.Controls.Add(this.dataGridViewSupplier);
            this.tabSupplierManagement.Location = new System.Drawing.Point(4, 22);
            this.tabSupplierManagement.Name = "tabSupplierManagement";
            this.tabSupplierManagement.Padding = new System.Windows.Forms.Padding(3);
            this.tabSupplierManagement.Size = new System.Drawing.Size(791, 413);
            this.tabSupplierManagement.TabIndex = 2;
            this.tabSupplierManagement.Text = "Supplier Management";
            this.tabSupplierManagement.UseVisualStyleBackColor = true;
            this.tabSupplierManagement.Click += new System.EventHandler(this.tabSupplierManagement_Click);
            // 
            // txtSupplierAdress
            // 
            this.txtSupplierAdress.Location = new System.Drawing.Point(627, 305);
            this.txtSupplierAdress.Name = "txtSupplierAdress";
            this.txtSupplierAdress.Size = new System.Drawing.Size(116, 20);
            this.txtSupplierAdress.TabIndex = 25;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(624, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Adress";
            // 
            // txtSupplierEmail
            // 
            this.txtSupplierEmail.Location = new System.Drawing.Point(627, 248);
            this.txtSupplierEmail.Name = "txtSupplierEmail";
            this.txtSupplierEmail.Size = new System.Drawing.Size(116, 20);
            this.txtSupplierEmail.TabIndex = 23;
            this.txtSupplierEmail.TextChanged += new System.EventHandler(this.textBox9_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(624, 232);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(32, 13);
            this.label9.TabIndex = 22;
            this.label9.Text = "Email";
            // 
            // txtSupplierPhone
            // 
            this.txtSupplierPhone.Location = new System.Drawing.Point(627, 188);
            this.txtSupplierPhone.Name = "txtSupplierPhone";
            this.txtSupplierPhone.Size = new System.Drawing.Size(116, 20);
            this.txtSupplierPhone.TabIndex = 21;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(624, 172);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 13);
            this.label10.TabIndex = 20;
            this.label10.Text = "Phone";
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.Location = new System.Drawing.Point(627, 132);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(116, 20);
            this.txtSupplierName.TabIndex = 19;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(624, 116);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(76, 13);
            this.label11.TabIndex = 18;
            this.label11.Text = "Supplier Name";
            // 
            // txtSupplierID
            // 
            this.txtSupplierID.Location = new System.Drawing.Point(627, 72);
            this.txtSupplierID.Name = "txtSupplierID";
            this.txtSupplierID.Size = new System.Drawing.Size(116, 20);
            this.txtSupplierID.TabIndex = 17;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(624, 56);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(56, 13);
            this.label12.TabIndex = 16;
            this.label12.Text = "SupplierID";
            // 
            // btnSupplierEdit
            // 
            this.btnSupplierEdit.Location = new System.Drawing.Point(18, 346);
            this.btnSupplierEdit.Name = "btnSupplierEdit";
            this.btnSupplierEdit.Size = new System.Drawing.Size(123, 36);
            this.btnSupplierEdit.TabIndex = 13;
            this.btnSupplierEdit.Text = "Edit";
            this.btnSupplierEdit.UseVisualStyleBackColor = true;
            this.btnSupplierEdit.Click += new System.EventHandler(this.btnSupplierEdit_Click);
            // 
            // btnSupplierAdd
            // 
            this.btnSupplierAdd.Location = new System.Drawing.Point(244, 346);
            this.btnSupplierAdd.Name = "btnSupplierAdd";
            this.btnSupplierAdd.Size = new System.Drawing.Size(123, 36);
            this.btnSupplierAdd.TabIndex = 14;
            this.btnSupplierAdd.Text = "Add";
            this.btnSupplierAdd.UseVisualStyleBackColor = true;
            this.btnSupplierAdd.Click += new System.EventHandler(this.btnSupplierAdd_Click);
            // 
            // btnSupplierDelete
            // 
            this.btnSupplierDelete.Location = new System.Drawing.Point(461, 346);
            this.btnSupplierDelete.Name = "btnSupplierDelete";
            this.btnSupplierDelete.Size = new System.Drawing.Size(123, 36);
            this.btnSupplierDelete.TabIndex = 15;
            this.btnSupplierDelete.Text = "Delete";
            this.btnSupplierDelete.UseVisualStyleBackColor = true;
            this.btnSupplierDelete.Click += new System.EventHandler(this.btnSupplierDelete_Click);
            // 
            // dataGridViewSupplier
            // 
            this.dataGridViewSupplier.AllowUserToAddRows = false;
            this.dataGridViewSupplier.AllowUserToDeleteRows = false;
            this.dataGridViewSupplier.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewSupplier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSupplier.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewSupplier.Name = "dataGridViewSupplier";
            this.dataGridViewSupplier.ReadOnly = true;
            this.dataGridViewSupplier.Size = new System.Drawing.Size(606, 325);
            this.dataGridViewSupplier.TabIndex = 12;
            this.dataGridViewSupplier.SelectionChanged += new System.EventHandler(this.dataGridViewSupplier_SelectionChanged);
            // 
            // Management
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 439);
            this.Controls.Add(this.tabControl1);
            this.Name = "Management";
            this.Text = "Management";
            this.Load += new System.EventHandler(this.Management_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabEmployeeManagement.ResumeLayout(false);
            this.tabEmployeeManagement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmployee)).EndInit();
            this.tabCategoryManagement.ResumeLayout(false);
            this.tabCategoryManagement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCategory)).EndInit();
            this.tabSupplierManagement.ResumeLayout(false);
            this.tabSupplierManagement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSupplier)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabEmployeeManagement;
        private System.Windows.Forms.TabPage tabCategoryManagement;
        private System.Windows.Forms.TabPage tabSupplierManagement;
        private System.Windows.Forms.DataGridView dataGridViewEmployee;
        private System.Windows.Forms.Button btnEmployeeEdit;
        private System.Windows.Forms.Button btnEmployeeAdd;
        private System.Windows.Forms.Button btnEmployeeDelete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEmployeeID;
        private System.Windows.Forms.TextBox txtAuthorityLevel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtEmployeeName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCategoryDescription;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtCategoryID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnCategoryEdit;
        private System.Windows.Forms.Button btnCategoryAdd;
        private System.Windows.Forms.Button btnCategoryDelete;
        private System.Windows.Forms.DataGridView dataGridViewCategory;
        private System.Windows.Forms.TextBox txtSupplierEmail;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtSupplierPhone;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtSupplierID;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnSupplierEdit;
        private System.Windows.Forms.Button btnSupplierAdd;
        private System.Windows.Forms.Button btnSupplierDelete;
        private System.Windows.Forms.DataGridView dataGridViewSupplier;
        private System.Windows.Forms.TextBox txtSupplierAdress;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label13;
    }
}