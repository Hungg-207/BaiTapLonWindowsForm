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
            if (string.IsNullOrWhiteSpace(txtMaKH.Text) || string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã khách hàng và Họ tên.");
                return;
            }

            try
            {
                ketnoi();
                string sql = @"INSERT INTO KhachHang 
            (MaKhachHang, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai, CapBac, TenDangNhap, MatKhau)
            VALUES 
            (@MaKhachHang, @HoTen, @GioiTinh, @NgaySinh, @DiaChi, @DienThoai, @CapBac, @TenDangNhap, @MatKhau)";

                cmd = new SqlCommand(sql, cnn);

                cmd.Parameters.AddWithValue("@MaKhachHang", txtMaKH.Text.Trim());
                cmd.Parameters.AddWithValue("@HoTen", txtHoten.Text.Trim());
                cmd.Parameters.AddWithValue("@GioiTinh", cbbGioitinh.Text.Trim());
                cmd.Parameters.AddWithValue("@NgaySinh", dateNgaysinh.Value.Date);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiachi.Text.Trim());
                cmd.Parameters.AddWithValue("@DienThoai", txtSodt.Text.Trim());
                cmd.Parameters.AddWithValue("@CapBac", txtCapBac.Text.Trim());
                cmd.Parameters.AddWithValue("@TenDangNhap", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@MatKhau", txtPass.Text.Trim());

                int kq = cmd.ExecuteNonQuery();
                ngatketnoi();

                if (kq > 0)
                {
                    MessageBox.Show("Thêm khách hàng thành công.");
                    frmQuanLyKhachHang_Load(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                ngatketnoi();
                MessageBox.Show("Lỗi khi thêm khách hàng: " + ex.Message);
            }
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
            string maKH = txtMaKH.Text.Trim();
            if (string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa khách hàng có mã " + maKH + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                ketnoi();
                string sql = "DELETE FROM KhachHang WHERE MaKhachHang = @MaKhachHang";
                cmd = new SqlCommand(sql, cnn);
                cmd.Parameters.AddWithValue("@MaKhachHang", maKH);

                int kq = cmd.ExecuteNonQuery();
                ngatketnoi();

                if (kq > 0)
                {
                    MessageBox.Show("Xóa khách hàng thành công.");
                    XoaTrangOThongTin();
                    frmQuanLyKhachHang_Load(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy mã khách hàng [" + maKH + "] để xóa.");
                }
            }
            catch (Exception ex)
            {
                ngatketnoi();
                MessageBox.Show("Lỗi khi xóa khách hàng: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text) ||
                string.IsNullOrWhiteSpace(txtHoten.Text) ||
                string.IsNullOrWhiteSpace(txtUser.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng và nhập đầy đủ thông tin bắt buộc.");
                return;
            }

            try
            {
                ketnoi();
                string sql = @"UPDATE KhachHang 
                     SET HoTen = @HoTen,
                         GioiTinh = @GioiTinh,
                         NgaySinh = @NgaySinh,
                         DiaChi = @DiaChi,
                         DienThoai = @DienThoai,
                         CapBac = @CapBac,
                         TenDangNhap = @TenDangNhap,
                         MatKhau = @MatKhau
                     WHERE MaKhachHang = @MaKhachHang";

                cmd = new SqlCommand(sql, cnn);
                cmd.Parameters.AddWithValue("@MaKhachHang", txtMaKH.Text.Trim());
                cmd.Parameters.AddWithValue("@HoTen", txtHoten.Text.Trim());
                cmd.Parameters.AddWithValue("@GioiTinh", cbbGioitinh.Text.Trim());
                cmd.Parameters.AddWithValue("@NgaySinh", dateNgaysinh.Value.Date);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiachi.Text.Trim());
                cmd.Parameters.AddWithValue("@DienThoai", txtSodt.Text.Trim());
                cmd.Parameters.AddWithValue("@CapBac", txtCapBac.Text.Trim());
                cmd.Parameters.AddWithValue("@TenDangNhap", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@MatKhau", txtPass.Text.Trim());

                int kq = cmd.ExecuteNonQuery();
                ngatketnoi();

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công.");
                    frmQuanLyKhachHang_Load(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy mã khách hàng để sửa.");
                }
            }
            catch (Exception ex)
            {
                ngatketnoi();
                MessageBox.Show("Lỗi khi sửa khách hàng: " + ex.Message);
            }
        }

        private void dataDskh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataDskh.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            txtMaKH.Text = row.Cells[0].Value.ToString().Trim();
            txtMaKH.ReadOnly = true; // Giữ cố định mã khóa chính khi sửa

            txtHoten.Text = row.Cells[1].Value?.ToString();
            cbbGioitinh.Text = row.Cells[2].Value?.ToString();

            if (DateTime.TryParse(row.Cells[3].Value?.ToString(), out DateTime ngaySinh))
                dateNgaysinh.Value = ngaySinh;

            txtDiachi.Text = row.Cells[4].Value?.ToString();
            txtSodt.Text = row.Cells[5].Value?.ToString();
            txtCapBac.Text = row.Cells[6].Value?.ToString();
            txtUser.Text = row.Cells[7].Value?.ToString();
            txtPass.Text = row.Cells[8].Value?.ToString();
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
