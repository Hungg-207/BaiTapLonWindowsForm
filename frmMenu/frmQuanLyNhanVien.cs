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
    public partial class frmQuanLyNhanVien : Form
    {
        public frmQuanLyNhanVien()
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

        private void cbbChucvu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbChucvu.SelectedIndex == 0)
            {
                txtTienluong.Text = "25.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 1)
            {
                txtTienluong.Text = "12.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 2)
            {
                txtTienluong.Text = "11.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 3)
            {
                txtTienluong.Text = "9.500.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 4)
            {
                txtTienluong.Text = "7.500.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 5)
            {
                txtTienluong.Text = "18.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 6)
            {
                txtTienluong.Text = "17.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 7)
            {
                txtTienluong.Text = "13.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 8)
            {
                txtTienluong.Text = "9.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 9)
            {
                txtTienluong.Text = "10.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 10)
            {
                txtTienluong.Text = "7.000.000đ";
            }
            else if (cbbChucvu.SelectedIndex == 11)
            {
                txtTienluong.Text = "6.500.000đ";
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void frmThemNhanVien_Load(object sender, EventArgs e)
        {
            dataDsnv.Rows.Clear();
            ketnoi();
            string sql = "Select * from NhanVien";
            cmd = new SqlCommand(sql, cnn);

            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                dataDsnv.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5], dr[6], dr[7], dr[8], dr[9], dr[10], dr[11]);
            }
            dr.Close();
            ngatketnoi();
        }

        private void grbDsNV_Enter(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ketnoi();
            string maNV = txtMaNV.Text.Trim();
            string hoTen = txtHoten.Text.Trim();
            string gioiTinh = cbbGioitinh.Text.Trim();
            string ngaySinh = dateNgaysinh.Value.ToString("yyyy-MM-dd");
            string diaChi = txtDiachi.Text.Trim();
            string dienThoai = txtSodt.Text.Trim();
            string ngayLam = dateNgaylam.Value.ToString("yyyy-MM-dd");
            string chucVu = cbbChucvu.Text.Trim();
            // Loc chu d va dau cham de SQL hieu la so
            string tienLuong = txtTienluong.Text.Replace("đ", "").Replace(".", "").Trim();
            string tenDN = txtUser.Text.Trim();
            string matKhau = txtPass.Text.Trim();
            string quyenHan = cbbPer.Text.Trim();

            string sql = "insert into NhanVien values('" + maNV + "', N'" + hoTen + "', N'" + gioiTinh + "', '" + ngaySinh + "', N'" + diaChi + "', '" + dienThoai + "', '" + ngayLam + "', N'" + chucVu + "', " + tienLuong + ", '" + tenDN + "', '" + matKhau + "', N'" + quyenHan + "')";
            cmd = new SqlCommand(sql, cnn);
            cmd.ExecuteNonQuery();
            ngatketnoi();

            MessageBox.Show("Thêm thành công");
            frmThemNhanVien_Load(this, EventArgs.Empty);
        }

        private void grbQuanLy_Enter(object sender, EventArgs e)
        {

        }

        private void txtTienluong_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbbPer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateNgaylam_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateNgaysinh_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbbGioitinh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtHoten_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiachi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSodt_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPer_Click(object sender, EventArgs e)
        {

        }

        private void lblPass_Click(object sender, EventArgs e)
        {

        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        private void lblLuong_Click(object sender, EventArgs e)
        {

        }

        private void lblChucvu_Click(object sender, EventArgs e)
        {

        }

        private void lblNgaylam_Click(object sender, EventArgs e)
        {

        }

        private void lblDt_Click(object sender, EventArgs e)
        {

        }

        private void lblDiachi_Click(object sender, EventArgs e)
        {

        }

        private void lblNgaysinh_Click(object sender, EventArgs e)
        {

        }

        private void lblGioitinh_Click(object sender, EventArgs e)
        {

        }

        private void lblHoten_Click(object sender, EventArgs e)
        {

        }

        private void lblMaNv_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaNV.ReadOnly = false;
            txtMaNV.Clear();
            txtHoten.Clear();
            txtDiachi.Clear();
            txtSodt.Clear();
            txtTienluong.Clear();
            txtUser.Clear();
            txtPass.Clear();
            cbbGioitinh.SelectedIndex = -1;
            cbbChucvu.SelectedIndex = -1;
            cbbPer.SelectedIndex = -1;
            dateNgaysinh.Value = DateTime.Today;
            dateNgaylam.Value = DateTime.Today;
            frmThemNhanVien_Load(this, EventArgs.Empty);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            ketnoi();
            string maNV = txtMaNV.Text.Trim();
            string hoTen = txtHoten.Text.Trim();
            string gioiTinh = cbbGioitinh.Text.Trim();
            string ngaySinh = dateNgaysinh.Value.ToString("yyyy-MM-dd");
            string diaChi = txtDiachi.Text.Trim();
            string dienThoai = txtSodt.Text.Trim();
            string ngayLam = dateNgaylam.Value.ToString("yyyy-MM-dd");
            string chucVu = cbbChucvu.Text.Trim();
            string tienLuong = txtTienluong.Text.Replace("đ", "").Replace(".", "").Trim();
            string tenDN = txtUser.Text.Trim();
            string matKhau = txtPass.Text.Trim();
            string quyenHan = cbbPer.Text.Trim();

            string sql = "update NhanVien set HoTen = N'" + hoTen + "', GioiTinh = N'" + gioiTinh + "', NgaySinh = '" + ngaySinh + "', DiaChi = N'" + diaChi + "', DienThoai = '" + dienThoai + "', NgayVaoLam = '" + ngayLam + "', ChucVu = N'" + chucVu + "', TienLuong = " + tienLuong + ", TenDangNhap = '" + tenDN + "', MatKhau = '" + matKhau + "', QuyenHan = N'" + quyenHan + "' where MaNhanVien = '" + maNV + "'";
            cmd = new SqlCommand(sql, cnn);
            cmd.ExecuteNonQuery();
            ngatketnoi();

            MessageBox.Show("Sửa thành công");
            btnLamMoi_Click(this, EventArgs.Empty);
        }

        private void dataDsnv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = dataDsnv.CurrentRow.Index;
            if (i < 0) return;

            txtMaNV.Text = dataDsnv.Rows[i].Cells[0].Value.ToString();
            txtMaNV.ReadOnly = true;
            txtHoten.Text = dataDsnv.Rows[i].Cells[1].Value.ToString();
            cbbGioitinh.Text = dataDsnv.Rows[i].Cells[2].Value.ToString();
            dateNgaysinh.Text = dataDsnv.Rows[i].Cells[3].Value.ToString();
            txtDiachi.Text = dataDsnv.Rows[i].Cells[4].Value.ToString();
            txtSodt.Text = dataDsnv.Rows[i].Cells[5].Value.ToString();
            dateNgaylam.Text = dataDsnv.Rows[i].Cells[6].Value.ToString();
            cbbChucvu.Text = dataDsnv.Rows[i].Cells[7].Value.ToString();
            txtTienluong.Text = dataDsnv.Rows[i].Cells[8].Value.ToString();
            txtUser.Text = dataDsnv.Rows[i].Cells[9].Value.ToString();
            txtPass.Text = dataDsnv.Rows[i].Cells[10].Value.ToString();
            cbbPer.Text = dataDsnv.Rows[i].Cells[11].Value.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            ketnoi();
            string maNV = txtMaNV.Text.Trim();
            string sql = "delete from NhanVien where MaNhanVien = '" + maNV + "'";
            cmd = new SqlCommand(sql, cnn);
            cmd.ExecuteNonQuery();
            ngatketnoi();

            MessageBox.Show("Xóa thành công");
            btnLamMoi_Click(this, EventArgs.Empty);
        }

        private void dataDsnv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}