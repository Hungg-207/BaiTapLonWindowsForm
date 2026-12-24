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
    public partial class frmQuanLyKhachHang : Form
    {
        public frmQuanLyKhachHang()
        {
            InitializeComponent();
        }
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataTable dt;
        string chuoikn = @"Data Source=localhost;Initial Catalog=QuanLy;Integrated Security=True";
        void ketnoi()
        {
            cnn = new SqlConnection(chuoikn);
            if (cnn.State == ConnectionState.Closed)
                cnn.Open();
        }
        void ngatketnoi()
        {
            cnn = new SqlConnection(chuoikn);
            if (cnn.State == ConnectionState.Closed)
                cnn.Close();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void frmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            dataDskh.Rows.Clear();
            ketnoi();
            string sql = "Select * from KhachHang";
            //cmd = new SqlCommand();
            //cmd.CommandText = sql;
            //cmd.CommandType = CommandType.Text;
            //cmd.Connection = cnn;
            cmd = new SqlCommand(sql, cnn);

            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                dataDskh.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5], dr[6], dr[7], dr[8]);
            }
            ngatketnoi();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ketnoi();
            string maKH = txtMaKH.Text.Trim();
            string hoTen = txtHoten.Text.Trim();
            string gioiTinh = cbbGioitinh.Text.Trim();
            string ngaySinh = dateNgaysinh.Value.ToString("yyyy-MM-dd");
            string diaChi = txtDiachi.Text.Trim();
            string dienThoai = txtSodt.Text.Trim();
            string capBac = txtCapBac.Text.Trim();
            string tenDN = txtUser.Text.Trim();
            string matKhau = txtPass.Text.Trim();

            string sql = "insert into KhachHang values('" + maKH + "', N'" + hoTen + "', N'" + gioiTinh + "', '" + ngaySinh + "', N'" + diaChi + "', '" + dienThoai + "', N'" + capBac + "', '" + tenDN + "', '" + matKhau + "')";
            cmd = new SqlCommand(sql, cnn);
            cmd.ExecuteNonQuery();
            ngatketnoi();

            MessageBox.Show("Thêm thành công");
            frmQuanLyKhachHang_Load(this, EventArgs.Empty);
        }
        void XoaTrangOThongTin()
        {
            txtMaKH.Clear();
            txtHoten.Clear();
            txtDiachi.Clear();
            txtSodt.Clear();
            txtUser.Clear();
            txtPass.Clear();
            cbbGioitinh.SelectedIndex = -1;
            txtCapBac.Clear();
            dateNgaysinh.Value = DateTime.Today;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                ketnoi();
                string maKH = txtMaKH.Text.Trim();
                string sql = "delete from KhachHang where MaKhachHang = '" + maKH + "'";
                cmd = new SqlCommand(sql, cnn);
                cmd.ExecuteNonQuery();
                ngatketnoi();

                MessageBox.Show("Xóa thành công");
                XoaTrangOThongTin();
                frmQuanLyKhachHang_Load(this, EventArgs.Empty);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            ketnoi();
            string maKH = txtMaKH.Text.Trim();
            string hoTen = txtHoten.Text.Trim();
            string gioiTinh = cbbGioitinh.Text.Trim();
            string ngaySinh = dateNgaysinh.Value.ToString("yyyy-MM-dd");
            string diaChi = txtDiachi.Text.Trim();
            string dienThoai = txtSodt.Text.Trim();
            string capBac = txtCapBac.Text.Trim();
            string tenDN = txtUser.Text.Trim();
            string matKhau = txtPass.Text.Trim();

            string sql = "update KhachHang set HoTen = N'" + hoTen + "', GioiTinh = N'" + gioiTinh + "', NgaySinh = '" + ngaySinh + "', DiaChi = N'" + diaChi + "', DienThoai = '" + dienThoai + "', CapBac = N'" + capBac + "', TenDangNhap = '" + tenDN + "', MatKhau = '" + matKhau + "' where MaKhachHang = '" + maKH + "'";
            cmd = new SqlCommand(sql, cnn);
            cmd.ExecuteNonQuery();
            ngatketnoi();

            MessageBox.Show("Sửa thành công");
            frmQuanLyKhachHang_Load(this, EventArgs.Empty);
        }

        private void dataDskh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = dataDskh.CurrentRow.Index;
            if (i < 0) return;

            // Lay thang du lieu tu dong dang chon
            txtMaKH.Text = dataDskh.Rows[i].Cells[0].Value.ToString().Trim();
            txtHoten.Text = dataDskh.Rows[i].Cells[1].Value.ToString();
            cbbGioitinh.Text = dataDskh.Rows[i].Cells[2].Value.ToString();
            dateNgaysinh.Text = dataDskh.Rows[i].Cells[3].Value.ToString();
            txtDiachi.Text = dataDskh.Rows[i].Cells[4].Value.ToString();
            txtSodt.Text = dataDskh.Rows[i].Cells[5].Value.ToString();
            txtCapBac.Text = dataDskh.Rows[i].Cells[6].Value.ToString();
            txtUser.Text = dataDskh.Rows[i].Cells[7].Value.ToString();
            txtPass.Text = dataDskh.Rows[i].Cells[8].Value.ToString();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtMaKH.ReadOnly = false;
            txtMaKH.Clear();
            txtHoten.Clear();
            txtDiachi.Clear();
            txtSodt.Clear();
            txtUser.Clear();
            txtPass.Clear();
            cbbGioitinh.SelectedIndex = -1;
            txtCapBac.Clear();
            frmQuanLyKhachHang_Load(this, EventArgs.Empty);
        }

        private void grbQuanLy_Enter(object sender, EventArgs e)
        {

        }

        private void dataDskh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
