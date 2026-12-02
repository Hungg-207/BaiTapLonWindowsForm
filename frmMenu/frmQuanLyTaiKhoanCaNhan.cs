using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmMenu
{
    public partial class frmQuanLyTaiKhoanCaNhan : Form
    {
        public frmQuanLyTaiKhoanCaNhan()
        {
            InitializeComponent();
        }

        private void frmQuanLyTaiKhoanCaNhan_Load(object sender, EventArgs e)
        {

        }

        private void btnHienPass_Click(object sender, EventArgs e)
        {
            if (txtPass.UseSystemPasswordChar)
            {
                txtPass.UseSystemPasswordChar = false;
                
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
               
            }
        }

        private void btnHienPass2_Click(object sender, EventArgs e)
        {
            if (txtPassnew.UseSystemPasswordChar)
            {
                txtPassnew.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassnew.UseSystemPasswordChar = true;
            }
        }

        private void btnHienPass3_Click(object sender, EventArgs e)
        {
            if (txtPassXn.UseSystemPasswordChar)
            {
                txtPassXn.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassXn.UseSystemPasswordChar = true;
            }
        }
    }
}
