using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmMenu
{
    public partial class frmTimKiemSanPham : Form
    {
        public frmTimKiemSanPham()
        {
            InitializeComponent();
        }
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataTable dtOto = new DataTable();

        string chuoikn = @"Data Source=localhost;Initial Catalog=QuanLy;Integrated Security=True";

        void ketnoi()
        {
            if (cnn == null)
                cnn = new SqlConnection(chuoikn);

            if (cnn.State == ConnectionState.Closed)
                cnn.Open();
        }

        void ngatketnoi()
        {
            if (cnn != null && cnn.State == ConnectionState.Open)
                cnn.Close();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        private void frmTimKiemSanPham_Load(object sender, EventArgs e)
        {
            cboTimKiem.Items.Clear();
            cboChiNhanh.Items.Clear();
            cboTimKiem.Items.AddRange(new string[]
            {
                "Mã ô tô","Tên ô tô","Loại ô tô","Hãng sản xuất", "Màu sắc","Nhà cung cấp"
            });

            cboChiNhanh.Items.AddRange(new string[]
            {
            "Tất cả","Chi nhánh Hà Nội","Chi nhánh TP HCM"
            });

            cboTimKiem.SelectedIndex = 0;
            cboChiNhanh.SelectedIndex = 0;

            ketnoi();

            string sql = @"SELECT o.MaOto, o.TenOto, o.LoaiOto,
               o.HangSX, o.NamSX, o.XuatXu, o.MauSac,
               o.GiaBan, o.SoLuong, o.NhaCungCap,
               c.TenChiNhanh AS ChiNhanh
               FROM Oto o
               INNER JOIN ChiNhanh c
               ON o.MaChiNhanh = c.MaChiNhanh";

            da = new SqlDataAdapter(sql, cnn);

            dtOto.Clear();
            da.Fill(dtOto);

            dgvOto.AutoGenerateColumns = false;
            dgvOto.DataSource = dtOto;

            ngatketnoi();
            dgvOto.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ketnoi();

            string tenCot = "";

            switch (cboTimKiem.SelectedIndex)
            {
                case 0:
                    tenCot = "MaOto";
                    break;

                case 1:
                    tenCot = "TenOto";
                    break;

                case 2:
                    tenCot = "LoaiOto";
                    break;

                case 3:
                    tenCot = "HangSX";
                    break;

                case 4:
                    tenCot = "MauSac";
                    break;

                case 5:
                    tenCot = "NhaCungCap";
                    break;
            }

            string sql = @"SELECT o.*, c.TenChiNhanh AS ChiNhanh
                   FROM Oto o
                   INNER JOIN ChiNhanh c
                   ON o.MaChiNhanh = c.MaChiNhanh
                   WHERE o." + tenCot + " LIKE @TuKhoa";

            if (cboChiNhanh.SelectedIndex == 1)
                sql += " AND o.MaChiNhanh = 'CN01'";

            if (cboChiNhanh.SelectedIndex == 2)
                sql += " AND o.MaChiNhanh = 'CN02'";

            cmd = new SqlCommand(sql, cnn);

            cmd.Parameters.AddWithValue("@TuKhoa",
                "%" + txtTimKiem.Text.Trim() + "%");

            da = new SqlDataAdapter(cmd);

            dtOto.Clear();
            da.Fill(dtOto);

            dgvOto.DataSource = dtOto;

            ngatketnoi();

            dgvOto.Visible = true;

            if (dtOto.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy sản phẩm!");
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
         
            txtTimKiem.Clear();

            cboTimKiem.SelectedIndex = 0;
            cboChiNhanh.SelectedIndex = 0;

            ketnoi();

            string sql = @"SELECT o.*, c.TenChiNhanh AS ChiNhanh
                   FROM Oto o
                   INNER JOIN ChiNhanh c
                   ON o.MaChiNhanh = c.MaChiNhanh";

            da = new SqlDataAdapter(sql, cnn);

            dtOto.Clear();
            da.Fill(dtOto);

            dgvOto.Visible = false;
            dgvOto.DataSource = dtOto;

            ngatketnoi();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            this.button1_Click(sender, e);
        }

        private void cboTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvOto_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
