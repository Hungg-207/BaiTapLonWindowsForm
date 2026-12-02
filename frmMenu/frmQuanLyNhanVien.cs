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

        string chuoikn = @"Data Source=HUNGGDAY\SQLEXPRESS;Initial Catalog=QuanLy;Integrated Security=True;User ID=sa";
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
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên và Họ tên.");
                return;
            }

            try
            {
                ketnoi();
                string sql = @"INSERT INTO NhanVien 
    (MaNhanVien, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai, NgayVaoLam, ChucVu, TienLuong, TenDangNhap, MatKhau, QuyenHan)
    VALUES 
    (@MaNV, @HoTen, @GioiTinh, @NgaySinh, @DiaChi, @DienThoai, @NgayVaoLam, @ChucVu, @TienLuong, @TenDangNhap, @MatKhau, @QuyenHan)";

                cmd = new SqlCommand(sql, cnn);

                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text.Trim());
                cmd.Parameters.AddWithValue("@HoTen", txtHoten.Text.Trim());
                cmd.Parameters.AddWithValue("@GioiTinh", cbbGioitinh.Text.Trim());
                cmd.Parameters.AddWithValue("@NgaySinh", dateNgaysinh.Value.Date);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiachi.Text.Trim());
                cmd.Parameters.AddWithValue("@DienThoai", txtSodt.Text.Trim());
                cmd.Parameters.AddWithValue("@NgayVaoLam", dateNgaylam.Value.Date);
                cmd.Parameters.AddWithValue("@ChucVu", cbbChucvu.Text.Trim());
                cmd.Parameters.AddWithValue("@TienLuong", decimal.Parse(txtTienluong.Text.Replace("đ", "").Replace(".", "").Trim()));
                cmd.Parameters.AddWithValue("@TenDangNhap", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@MatKhau", txtPass.Text.Trim());
                cmd.Parameters.AddWithValue("@QuyenHan", cbbPer.Text.Trim());

                int kq = cmd.ExecuteNonQuery();
                ngatketnoi();

                if (kq > 0)
                {
                    MessageBox.Show("Thêm nhân viên thành công.");
                    frmThemNhanVien_Load(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                ngatketnoi();
                MessageBox.Show("Lỗi khi thêm khach: " + ex.Message);
            }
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
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên và nhập Họ tên.");
                return;
            }

            // Lọc chữ đ và dấu chấm trước khi ép kiểu lương
            string luongText = txtTienluong.Text.Replace("đ", "").Replace(".", "").Trim();
            decimal luong = 0;
            decimal.TryParse(luongText, out luong);

            try
            {
                ketnoi();
                string sql = @"UPDATE NhanVien 
                     SET HoTen = @HoTen,
                         GioiTinh = @GioiTinh,
                         NgaySinh = @NgaySinh,
                         DiaChi = @DiaChi,
                         DienThoai = @DienThoai,
                         NgayVaoLam = @NgayVaoLam,
                         ChucVu = @ChucVu,
                         TienLuong = @TienLuong,
                         TenDangNhap = @TenDangNhap,
                         MatKhau = @MatKhau,
                         QuyenHan = @QuyenHan
                     WHERE MaNhanVien = @MaNV";

                cmd = new SqlCommand(sql, cnn);
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text.Trim());
                cmd.Parameters.AddWithValue("@HoTen", txtHoten.Text.Trim());
                cmd.Parameters.AddWithValue("@GioiTinh", cbbGioitinh.Text.Trim());
                cmd.Parameters.AddWithValue("@NgaySinh", dateNgaysinh.Value.Date);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiachi.Text.Trim());
                cmd.Parameters.AddWithValue("@DienThoai", txtSodt.Text.Trim());
                cmd.Parameters.AddWithValue("@NgayVaoLam", dateNgaylam.Value.Date);
                cmd.Parameters.AddWithValue("@ChucVu", cbbChucvu.Text.Trim());
                cmd.Parameters.AddWithValue("@TienLuong", luong);
                cmd.Parameters.AddWithValue("@TenDangNhap", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@MatKhau", txtPass.Text.Trim());
                cmd.Parameters.AddWithValue("@QuyenHan", cbbPer.Text.Trim());

                int kq = cmd.ExecuteNonQuery();
                ngatketnoi();

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công.");
                    btnLamMoi_Click(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy mã nhân viên để sửa.");
                }
            }
            catch (Exception ex)
            {
                ngatketnoi();
                MessageBox.Show("Lỗi khi sửa nhân viên: " + ex.Message);
            }
        }

        private void dataDsnv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataDsnv.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            txtMaNV.Text = row.Cells[0].Value.ToString().Trim();
            txtMaNV.ReadOnly = true;

            txtHoten.Text = row.Cells[1].Value?.ToString();
            cbbGioitinh.Text = row.Cells[2].Value?.ToString();

            if (DateTime.TryParse(row.Cells[3].Value?.ToString(), out DateTime ngaySinh))
                dateNgaysinh.Value = ngaySinh;

            txtDiachi.Text = row.Cells[4].Value?.ToString();
            txtSodt.Text = row.Cells[5].Value?.ToString();

            if (DateTime.TryParse(row.Cells[6].Value?.ToString(), out DateTime ngayLam))
                dateNgaylam.Value = ngayLam;

            cbbChucvu.Text = row.Cells[7].Value?.ToString();
            txtTienluong.Text = row.Cells[8].Value?.ToString();
            txtUser.Text = row.Cells[9].Value?.ToString();
            txtPass.Text = row.Cells[10].Value?.ToString();
            cbbPer.Text = row.Cells[11].Value?.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (string.IsNullOrWhiteSpace(maNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa nhân viên có mã " + maNV + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                // Xóa nhân viên theo cột MaNhanVien trong SQL Server
                ketnoi();
                string sql = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNV";
                cmd = new SqlCommand(sql, cnn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                int kq = cmd.ExecuteNonQuery();
                ngatketnoi();

                if (kq > 0)
                {
                    MessageBox.Show("Xóa nhân viên thành công.");
                    btnLamMoi_Click(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy mã nhân viên để xóa.");
                }
            }
            catch (Exception ex)
            {
                ngatketnoi();
                MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message);
            }
        }

        private void dataDsnv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}