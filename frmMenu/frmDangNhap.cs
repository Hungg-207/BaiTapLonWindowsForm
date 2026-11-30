using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmMenu
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
            panelLogin.Parent = pictureBoxBg;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDangKy frm = new frmDangKy();
            frm.ShowDialog();
            this.Close();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            this.Hide();
            errorProvider1.Clear();
            /*
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                errorProvider1.SetError(txtUser, "Vui lòng nhập tài khoản!");
                txtUser.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                errorProvider1.SetError(txtPass, "Vui lòng nhập mật khẩu!");
                txtPass.Focus();
                return;
            }
            */
            frmMenu frm = new frmMenu();
            frm.ShowDialog();
            
        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            int r = 20;
            int d = r * 2;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(p.Width - d, 0, d, d, 270, 90);
            path.AddArc(p.Width - d, p.Height - d, d, d, 0, 90);
            path.AddArc(0, p.Height - d, d, d, 90, 90);
            path.CloseFigure();

            p.Region = new Region(path);

            // Vẽ nền bán trong suốt và viền nhẹ cho khung đăng nhập
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(170, 20, 32, 48)))
            using (Pen pen = new Pen(Color.FromArgb(110, 140, 200, 255), 1.5f))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}

