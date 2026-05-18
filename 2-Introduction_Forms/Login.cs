using System.Data;
using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;

namespace Day01
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            DesignUI();

         
            bt_login.MouseEnter += (s, e) =>
            {
                bt_login.BackColor = Color.FromArgb(25, 118, 210);
            };

            bt_login.MouseLeave += (s, e) =>
            {
                bt_login.BackColor = Color.FromArgb(33, 150, 243);
            };
        }

        private void DesignUI()
        {
            // Password *
            tb_password.UseSystemPasswordChar = true;

            // Enter = Login
            this.AcceptButton = bt_login;

            // LOGIN BUTTON STYLE
            bt_login.FlatStyle = FlatStyle.Flat;
            bt_login.FlatAppearance.BorderSize = 0;

            // Hover effect
            bt_login.MouseEnter += (s, e) =>
            {
                bt_login.BackColor = Color.FromArgb(25, 118, 210);
            };

            bt_login.MouseLeave += (s, e) =>
            {
                bt_login.BackColor = Color.FromArgb(33, 150, 243);
            };

            // Rounded button
            GraphicsPath pathBtn = new GraphicsPath();
            pathBtn.AddArc(0, 0, 20, 20, 180, 90);
            pathBtn.AddArc(bt_login.Width - 20, 0, 20, 20, 270, 90);
            pathBtn.AddArc(bt_login.Width - 20, bt_login.Height - 20, 20, 20, 0, 90);
            pathBtn.AddArc(0, bt_login.Height - 20, 20, 20, 90, 90);
            pathBtn.CloseAllFigures();

            bt_login.Region = new Region(pathBtn);

            // Rounded Panel
            GraphicsPath pathPanel = new GraphicsPath();
            int radius = 25;

            pathPanel.AddArc(0, 0, radius, radius, 180, 90);
            pathPanel.AddArc(panel1.Width - radius, 0, radius, radius, 270, 90);
            pathPanel.AddArc(panel1.Width - radius, panel1.Height - radius, radius, radius, 0, 90);
            pathPanel.AddArc(0, panel1.Height - radius, radius, radius, 90, 90);
            pathPanel.CloseAllFigures();

            panel1.Region = new Region(pathPanel);

            // Textbox style
            tb_username.Font = new Font("Segoe UI", 12);
            tb_password.Font = new Font("Segoe UI", 12);

            tb_username.BorderStyle = BorderStyle.FixedSingle;
            tb_password.BorderStyle = BorderStyle.FixedSingle;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            if (tb_username.Text.Trim() == "" || tb_password.Text.Trim() == "")
            {
                MessageBox.Show("Please enter username and password",
                    "Empty Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MY_DB db = new MY_DB();
            db.openConnection();

            SqlCommand command = new SqlCommand(
                "SELECT * FROM login WHERE username = @User AND password = @Pass",
                db.conn
            );

            command.Parameters.Add("@User", SqlDbType.VarChar).Value = tb_username.Text;
            command.Parameters.Add("@Pass", SqlDbType.VarChar).Value = tb_password.Text;

            SqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                MessageBox.Show(
                    "Login Success",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Mở form chính
                // MainForm mf = new MainForm();
                // mf.Show();
                // this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Invalid Username Or Password",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            reader.Close();
            db.closeConnection();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}