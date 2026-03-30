namespace StudentRegistrationSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblStudentID = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblEnrollmentDate = new Label();
            lblPhoneNumber = new Label();
            lblEmail = new Label();
            lblBalance = new Label();
            txtStudentID = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtEnrollmentDate = new TextBox();
            txtPhoneNumber = new TextBox();
            txtEmail = new TextBox();
            txtBalance = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnFind = new Button();
            btnDelete = new Button();
            btnPrint = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblStudentID
            // 
            lblStudentID.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentID.ForeColor = Color.White;
            lblStudentID.Location = new Point(57, 67);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(114, 31);
            lblStudentID.TabIndex = 0;
            lblStudentID.Text = "Student ID";
            // 
            // lblFirstName
            // 
            lblFirstName.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.ForeColor = Color.White;
            lblFirstName.Location = new Point(57, 120);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(114, 31);
            lblFirstName.TabIndex = 2;
            lblFirstName.Text = "First Name";
            // 
            // lblLastName
            // 
            lblLastName.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.ForeColor = Color.White;
            lblLastName.Location = new Point(57, 173);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(114, 31);
            lblLastName.TabIndex = 4;
            lblLastName.Text = "Last Name";
            // 
            // lblEnrollmentDate
            // 
            lblEnrollmentDate.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnrollmentDate.ForeColor = Color.White;
            lblEnrollmentDate.Location = new Point(41, 226);
            lblEnrollmentDate.Name = "lblEnrollmentDate";
            lblEnrollmentDate.Size = new Size(114, 31);
            lblEnrollmentDate.TabIndex = 6;
            lblEnrollmentDate.Text = "Enrollment Date\r\n\r\n\r\n\r\n\r\n";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhoneNumber.ForeColor = Color.White;
            lblPhoneNumber.Location = new Point(400, 67);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(114, 31);
            lblPhoneNumber.TabIndex = 8;
            lblPhoneNumber.Text = "Phone:";
            lblPhoneNumber.Click += lblPhoneNumber_Click;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(400, 120);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(114, 31);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email:";
            // 
            // lblBalance
            // 
            lblBalance.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBalance.ForeColor = Color.White;
            lblBalance.Location = new Point(400, 173);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(114, 31);
            lblBalance.TabIndex = 12;
            lblBalance.Text = "Balance:";
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(171, 67);
            txtStudentID.Margin = new Padding(3, 4, 3, 4);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(171, 27);
            txtStudentID.TabIndex = 1;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(171, 120);
            txtFirstName.Margin = new Padding(3, 4, 3, 4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(171, 27);
            txtFirstName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(171, 173);
            txtLastName.Margin = new Padding(3, 4, 3, 4);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(171, 27);
            txtLastName.TabIndex = 5;
            // 
            // txtEnrollmentDate
            // 
            txtEnrollmentDate.Location = new Point(171, 227);
            txtEnrollmentDate.Margin = new Padding(3, 4, 3, 4);
            txtEnrollmentDate.Name = "txtEnrollmentDate";
            txtEnrollmentDate.Size = new Size(171, 27);
            txtEnrollmentDate.TabIndex = 7;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(514, 67);
            txtPhoneNumber.Margin = new Padding(3, 4, 3, 4);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(171, 27);
            txtPhoneNumber.TabIndex = 9;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(514, 120);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(171, 27);
            txtEmail.TabIndex = 11;
            // 
            // txtBalance
            // 
            txtBalance.Location = new Point(514, 173);
            txtBalance.Margin = new Padding(3, 4, 3, 4);
            txtBalance.Name = "txtBalance";
            txtBalance.Size = new Size(171, 27);
            txtBalance.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(114, 333);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(97, 40);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "ADD";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(229, 333);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(97, 40);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "UPDATE";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(343, 333);
            btnFind.Margin = new Padding(3, 4, 3, 4);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(97, 40);
            btnFind.TabIndex = 16;
            btnFind.Text = "FIND";
            btnFind.Click += btnFind_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(457, 333);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(97, 40);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "DELETE";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(571, 333);
            btnPrint.Margin = new Padding(3, 4, 3, 4);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(97, 40);
            btnPrint.TabIndex = 18;
            btnPrint.Text = "PRINT";
            btnPrint.Click += btnPrint_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(343, 401);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(97, 40);
            btnExit.TabIndex = 19;
            btnExit.Text = "EXIT";
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(857, 467);
            Controls.Add(lblStudentID);
            Controls.Add(txtStudentID);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastName);
            Controls.Add(txtLastName);
            Controls.Add(lblEnrollmentDate);
            Controls.Add(txtEnrollmentDate);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblBalance);
            Controls.Add(txtBalance);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnFind);
            Controls.Add(btnDelete);
            Controls.Add(btnPrint);
            Controls.Add(btnExit);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Student Registration System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentID;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblEnrollmentDate;
        private Label lblPhoneNumber;
        private Label lblEmail;
        private Label lblBalance;
        private TextBox txtStudentID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtEnrollmentDate;
        private TextBox txtPhoneNumber;
        private TextBox txtEmail;
        private TextBox txtBalance;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnFind;
        private Button btnDelete;
        private Button btnPrint;
        private Button btnExit;
    }
}