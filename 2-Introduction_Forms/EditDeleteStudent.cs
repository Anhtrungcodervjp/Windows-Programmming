using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day01
{
    public partial class EditDeleteStudent : Form
    {
        public EditDeleteStudent()
        {
            InitializeComponent();

            this.Load += EditDeleteStudent_Load;

            dgvStudents.CellClick += dgvStudents_CellClick;

        }
        private void EditDeleteStudent_Load(object sender, EventArgs e)
        {
            dgvStudents.DataSource = Student.GetStudents();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                txtMSSV.Text = row.Cells["MSSV"].Value.ToString();
                txtFname.Text = row.Cells["Fname"].Value.ToString();
                txtLname.Text = row.Cells["Lname"].Value.ToString();
                dtpDob.Value = Convert.ToDateTime(row.Cells["Dob"].Value);
                cboGender.Text = row.Cells["Gder"].Value.ToString();
                txtMSSV.Enabled = false; // Không cho sửa MSSV
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMSSV.Text)) return;

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên " + txtMSSV.Text + "?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (Student.DeleteStudent(int.Parse(txtMSSV.Text)))
                {
                    MessageBox.Show("Xóa thành công!");
                    dgvStudents.DataSource = Student.GetStudents(); // Refresh
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                Student st = new Student();

                st.MSSV = int.Parse(txtMSSV.Text);

                st.Fname = txtFname.Text;

                st.Lname = txtLname.Text;

                st.Dob = dtpDob.Value;

                st.Gender = cboGender.Text;

                st.Phone = txtPhone.Text;

                st.Address = txtAddress.Text;

                st.Hometown = txtHometown.Text;

                st.Email = txtEmail.Text;

                if (st.EditStudent())
                {
                    MessageBox.Show("Sửa thành công!");

                    dgvStudents.DataSource =
                        Student.GetStudents();
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void picStudent_Click(object sender, EventArgs e)
        {

        }
    }
}
