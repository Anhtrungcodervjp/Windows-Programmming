namespace Day01
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            lb_accountlogin = new Label();
            lb_username = new Label();
            lb_password = new Label();
            tb_username = new TextBox();
            tb_password = new TextBox();
            bt_login = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lb_accountlogin
            // 
            lb_accountlogin.AutoSize = true;
            lb_accountlogin.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lb_accountlogin.ForeColor = Color.FromArgb(30, 30, 30);
            lb_accountlogin.Location = new Point(50, 38);
            lb_accountlogin.Name = "lb_accountlogin";
            lb_accountlogin.Size = new Size(236, 45);
            lb_accountlogin.TabIndex = 0;
            lb_accountlogin.Text = "Account Login";
            // 
            // lb_username
            // 
            lb_username.AutoSize = true;
            lb_username.Font = new Font("Segoe UI", 12F);
            lb_username.ForeColor = Color.Black;
            lb_username.Location = new Point(45, 96);
            lb_username.Name = "lb_username";
            lb_username.Size = new Size(81, 21);
            lb_username.TabIndex = 1;
            lb_username.Text = "Username";
            // 
            // lb_password
            // 
            lb_password.AutoSize = true;
            lb_password.Font = new Font("Segoe UI", 12F);
            lb_password.ForeColor = Color.Black;
            lb_password.Location = new Point(50, 150);
            lb_password.Name = "lb_password";
            lb_password.Size = new Size(76, 21);
            lb_password.TabIndex = 2;
            lb_password.Text = "Password";
            // 
            // tb_username
            // 
            tb_username.BorderStyle = BorderStyle.FixedSingle;
            tb_username.Font = new Font("Segoe UI", 12F);
            tb_username.Location = new Point(50, 120);
            tb_username.Name = "tb_username";
            tb_username.Size = new Size(233, 29);
            tb_username.TabIndex = 3;
            // 
            // tb_password
            // 
            tb_password.BorderStyle = BorderStyle.FixedSingle;
            tb_password.Font = new Font("Segoe UI", 12F);
            tb_password.Location = new Point(50, 175);
            tb_password.Name = "tb_password";
            tb_password.Size = new Size(233, 29);
            tb_password.TabIndex = 4;
            tb_password.UseSystemPasswordChar = true;
            // 
            // bt_login
            // 
            bt_login.BackColor = Color.FromArgb(33, 150, 243);
            bt_login.FlatAppearance.BorderSize = 0;
            bt_login.FlatStyle = FlatStyle.Flat;
            bt_login.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            bt_login.ForeColor = Color.White;
            bt_login.Location = new Point(85, 223);
            bt_login.Name = "bt_login";
            bt_login.Size = new Size(156, 31);
            bt_login.TabIndex = 5;
            bt_login.Text = "LOGIN";
            bt_login.UseVisualStyleBackColor = false;
            bt_login.Click += bt_login_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(558, 500);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(235, 255, 255, 255);
            panel1.Controls.Add(lb_accountlogin);
            panel1.Controls.Add(lb_username);
            panel1.Controls.Add(lb_password);
            panel1.Controls.Add(tb_username);
            panel1.Controls.Add(tb_password);
            panel1.Controls.Add(bt_login);
            panel1.Location = new Point(571, 135);
            panel1.Name = "panel1";
            panel1.Size = new Size(317, 300);
            panel1.TabIndex = 1;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(647, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(176, 117);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 500);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lb_accountlogin;
        private Label lb_username;
        private Label lb_password;
        private TextBox tb_username;
        private TextBox tb_password;
        private Button bt_cancel;
        private Button bt_login;
        private PictureBox pictureBox1;
        private Panel panel1;
        private PictureBox pictureBox2;
    }
}
