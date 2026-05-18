namespace Day01
{
    partial class EditDeleteStudent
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
            dgvStudents = new DataGridView();
            txtMSSV = new TextBox();
            txtFname = new TextBox();
            txtLname = new TextBox();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            txtHometown = new TextBox();
            picStudent = new PictureBox();
            dtpDob = new DateTimePicker();
            txtEmail = new TextBox();
            cboGender = new ComboBox();
            btnChooseImage = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStudent).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(-4, -6);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(510, 513);
            dgvStudents.TabIndex = 0;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // txtMSSV
            // 
            txtMSSV.Location = new Point(512, 178);
            txtMSSV.Margin = new Padding(3, 2, 3, 2);
            txtMSSV.Name = "txtMSSV";
            txtMSSV.Size = new Size(156, 23);
            txtMSSV.TabIndex = 26;
            txtMSSV.Text = "Nhập MSSV";
            // 
            // txtFname
            // 
            txtFname.Location = new Point(512, 231);
            txtFname.Margin = new Padding(3, 2, 3, 2);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(156, 23);
            txtFname.TabIndex = 27;
            txtFname.Text = "Nhập họ và tên đệm";
            // 
            // txtLname
            // 
            txtLname.Location = new Point(512, 281);
            txtLname.Margin = new Padding(3, 2, 3, 2);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(156, 23);
            txtLname.TabIndex = 28;
            txtLname.Text = "Nhập tên";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(711, 134);
            txtPhone.Margin = new Padding(3, 2, 3, 2);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(156, 23);
            txtPhone.TabIndex = 29;
            txtPhone.Text = "Nhập số điện thoại";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(711, 178);
            txtAddress.Margin = new Padding(3, 2, 3, 2);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(156, 23);
            txtAddress.TabIndex = 30;
            txtAddress.Text = "Nhập địa chỉ";
            // 
            // txtHometown
            // 
            txtHometown.Location = new Point(711, 231);
            txtHometown.Margin = new Padding(3, 2, 3, 2);
            txtHometown.Name = "txtHometown";
            txtHometown.Size = new Size(156, 23);
            txtHometown.TabIndex = 31;
            txtHometown.Text = "Nhập quê quán";
            // 
            // picStudent
            // 
            picStudent.AccessibleName = "picStudent";
            picStudent.BackColor = SystemColors.HighlightText;
            picStudent.BackgroundImageLayout = ImageLayout.Center;
            picStudent.BorderStyle = BorderStyle.FixedSingle;
            picStudent.Location = new Point(551, 34);
            picStudent.Margin = new Padding(3, 2, 3, 2);
            picStudent.Name = "picStudent";
            picStudent.Size = new Size(79, 68);
            picStudent.SizeMode = PictureBoxSizeMode.Zoom;
            picStudent.TabIndex = 32;
            picStudent.TabStop = false;
            picStudent.Click += picStudent_Click;
            // 
            // dtpDob
            // 
            dtpDob.CustomFormat = "dd/MM/yyyy";
            dtpDob.Format = DateTimePickerFormat.Custom;
            dtpDob.Location = new Point(711, 49);
            dtpDob.Margin = new Padding(3, 2, 3, 2);
            dtpDob.MaxDate = new DateTime(2008, 12, 31, 0, 0, 0, 0);
            dtpDob.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dtpDob.Name = "dtpDob";
            dtpDob.Size = new Size(156, 23);
            dtpDob.TabIndex = 33;
            dtpDob.Value = new DateTime(2008, 1, 1, 0, 0, 0, 0);
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(512, 336);
            txtEmail.Margin = new Padding(3, 2, 3, 2);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(156, 23);
            txtEmail.TabIndex = 34;
            txtEmail.Text = "Nhập email";
            // 
            // cboGender
            // 
            cboGender.FormattingEnabled = true;
            cboGender.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cboGender.Location = new Point(711, 89);
            cboGender.Margin = new Padding(3, 2, 3, 2);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(156, 23);
            cboGender.TabIndex = 35;
            // 
            // btnChooseImage
            // 
            btnChooseImage.BackColor = SystemColors.ScrollBar;
            btnChooseImage.Location = new Point(512, 117);
            btnChooseImage.Margin = new Padding(3, 2, 3, 2);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(156, 22);
            btnChooseImage.TabIndex = 36;
            btnChooseImage.Text = "Chọn ảnh từ máy tính";
            btnChooseImage.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(660, 406);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(98, 36);
            btnDelete.TabIndex = 37;
            btnDelete.Text = "Xoa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(773, 406);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 36);
            btnEdit.TabIndex = 38;
            btnEdit.Text = "Chinh sua";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // EditDeleteStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(879, 519);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnChooseImage);
            Controls.Add(cboGender);
            Controls.Add(txtEmail);
            Controls.Add(dtpDob);
            Controls.Add(picStudent);
            Controls.Add(txtHometown);
            Controls.Add(txtAddress);
            Controls.Add(txtPhone);
            Controls.Add(txtLname);
            Controls.Add(txtFname);
            Controls.Add(txtMSSV);
            Controls.Add(dgvStudents);
            Name = "EditDeleteStudent";
            Text = "EditDeleteStudent";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private TextBox txtMSSV;
        private TextBox txtFname;
        private TextBox txtLname;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private TextBox txtHometown;
        private PictureBox picStudent;
        private DateTimePicker dtpDob;
        private TextBox txtEmail;
        private ComboBox cboGender;
        private Button btnChooseImage;
        private Button btnDelete;
        private Button btnEdit;
    }
}