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
            bt_cancel = new Button();
            bt_login = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lb_accountlogin
            // 
            lb_accountlogin.AutoSize = true;
            lb_accountlogin.Font = new Font("Century Gothic", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_accountlogin.ForeColor = Color.Black;
            lb_accountlogin.Location = new Point(122, 28);
            lb_accountlogin.Name = "lb_accountlogin";
            lb_accountlogin.Size = new Size(267, 42);
            lb_accountlogin.TabIndex = 0;
            lb_accountlogin.Text = "Account Login";
            lb_accountlogin.Click += label1_Click;
            // 
            // lb_username
            // 
            lb_username.AutoSize = true;
            lb_username.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_username.ForeColor = Color.Black;
            lb_username.Location = new Point(21, 87);
            lb_username.Name = "lb_username";
            lb_username.Size = new Size(116, 30);
            lb_username.TabIndex = 1;
            lb_username.Text = "Username:";
            // 
            // lb_password
            // 
            lb_password.AutoSize = true;
            lb_password.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_password.ForeColor = Color.Black;
            lb_password.Location = new Point(29, 131);
            lb_password.Name = "lb_password";
            lb_password.Size = new Size(108, 30);
            lb_password.TabIndex = 2;
            lb_password.Text = "Password:";
            lb_password.Click += label1_Click_1;
            // 
            // tb_username
            // 
            tb_username.Location = new Point(153, 96);
            tb_username.Margin = new Padding(3, 2, 3, 2);
            tb_username.Name = "tb_username";
            tb_username.Size = new Size(211, 23);
            tb_username.TabIndex = 3;
            // 
            // tb_password
            // 
            tb_password.Location = new Point(153, 138);
            tb_password.Margin = new Padding(3, 2, 3, 2);
            tb_password.Name = "tb_password";
            tb_password.Size = new Size(200, 23);
            tb_password.TabIndex = 4;
            // 
            // bt_cancel
            // 
            bt_cancel.Location = new Point(0, 0);
            bt_cancel.Name = "bt_cancel";
            bt_cancel.Size = new Size(75, 23);
            bt_cancel.TabIndex = 9;
            // 
            // bt_login
            // 
            bt_login.BackColor = Color.ForestGreen;
            bt_login.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bt_login.ForeColor = Color.White;
            bt_login.Location = new Point(167, 165);
            bt_login.Margin = new Padding(3, 2, 3, 2);
            bt_login.Name = "bt_login";
            bt_login.Size = new Size(162, 52);
            bt_login.TabIndex = 7;
            bt_login.Text = "Login";
            bt_login.UseVisualStyleBackColor = false;
            bt_login.Click += bt_login_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(884, 463);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lb_accountlogin);
            panel1.Controls.Add(tb_username);
            panel1.Controls.Add(bt_login);
            panel1.Controls.Add(tb_password);
            panel1.Controls.Add(lb_username);
            panel1.Controls.Add(lb_password);
            panel1.Location = new Point(216, 91);
            panel1.Name = "panel1";
            panel1.Size = new Size(504, 268);
            panel1.TabIndex = 10;
            panel1.Paint += panel1_Paint;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(880, 453);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(bt_cancel);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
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
    }
}
