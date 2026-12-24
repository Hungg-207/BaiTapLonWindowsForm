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
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataTable dtBang;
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
        private void frmThongKe_Load(object sender, EventArgs e)
        {
            cbbDanhMuc.Items.Clear();
            cbbDanhMuc.Items.Add("Sản phẩm (Ô tô)");
            cbbDanhMuc.Items.Add("Nhân viên");
            cbbDanhMuc.Items.Add("Khách hàng");
            cbbDanhMuc.SelectedIndex = 0;

            LoadSoLuong();
            LoadBang();
            DoiTenCotBang();
        }
        void LoadSoLuong()
        {
            ketnoi();

            cmd = new SqlCommand("SELECT COUNT(*) FROM Oto", cnn);
            int soMauXe = Convert.ToInt32(cmd.ExecuteScalar());

            cmd = new SqlCommand("SELECT ISNULL(SUM(SoLuong), 0) FROM Oto", cnn);
            int tongXe = Convert.ToInt32(cmd.ExecuteScalar());

            cmd = new SqlCommand("SELECT COUNT(*) FROM NhanVien", cnn);
            int soNV = Convert.ToInt32(cmd.ExecuteScalar());

            cmd = new SqlCommand("SELECT COUNT(*) FROM KhachHang", cnn);
            int soKH = Convert.ToInt32(cmd.ExecuteScalar());

            ngatketnoi();

            lblSoSanPham.Text = soMauXe + " mẫu xe (Tổng: " + tongXe + ")";
            lblSoNhanVien.Text = soNV + " nhân viên";
            lblSoKhachHang.Text = soKH + " khách hàng";
        }

        void LoadBang()
        {
            string sql = "";
            if (cbbDanhMuc.SelectedIndex == 0)
                sql = "SELECT MaOto, TenOto, HangSX, NamSX, GiaBan, SoLuong, MaChiNhanh, NhaCungCap FROM Oto";
            else if (cbbDanhMuc.SelectedIndex == 1)
                sql = "SELECT MaNhanVien, HoTen, GioiTinh, DienThoai, ChucVu, TienLuong FROM NhanVien";
            else
                sql = "SELECT MaKhachHang, HoTen, GioiTinh, DienThoai, DiaChi, CapBac FROM KhachHang";

            ketnoi();
            da = new SqlDataAdapter(sql, cnn);
            dtBang = new DataTable();
            da.Fill(dtBang);
            dgvThongKe.DataSource = dtBang;
            DoiTenCotBang();
            ngatketnoi();

            txtTimKiem.Clear();
        }

        private void cbbDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBang();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadSoLuong();
            LoadBang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cbbDanhMuc.SelectedIndex = 0;
            txtTimKiem.Clear();
            LoadSoLuong();
            LoadBang();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dtBang == null) return;
            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");
            if (tuKhoa == "")
            {
                dtBang.DefaultView.RowFilter = "";
            }
            else
            {
                string[] dieuKien = new string[dtBang.Columns.Count];
                for (int i = 0; i < dtBang.Columns.Count; i++)
                {
                    dieuKien[i] = "CONVERT([" + dtBang.Columns[i].ColumnName + "], 'System.String') LIKE '%" + tuKhoa + "%'";
                }
                dtBang.DefaultView.RowFilter = string.Join(" OR ", dieuKien);
            }
        }

        private void lblSoSanPham_Click(object sender, EventArgs e)
        {

        }

        private void lblSoKhachHang_Click(object sender, EventArgs e)
        {

        }

        private void dgvThongKe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        void DoiTenCotBang()
        {
            if (dgvThongKe.Columns["MaOto"] != null) dgvThongKe.Columns["MaOto"].HeaderText = "Mã ô tô";
            if (dgvThongKe.Columns["TenOto"] != null) dgvThongKe.Columns["TenOto"].HeaderText = "Tên ô tô";
            if (dgvThongKe.Columns["HangSX"] != null) dgvThongKe.Columns["HangSX"].HeaderText = "Hãng SX";
            if (dgvThongKe.Columns["NamSX"] != null) dgvThongKe.Columns["NamSX"].HeaderText = "Năm SX";
            if (dgvThongKe.Columns["GiaBan"] != null) dgvThongKe.Columns["GiaBan"].HeaderText = "Giá bán";
            if (dgvThongKe.Columns["SoLuong"] != null) dgvThongKe.Columns["SoLuong"].HeaderText = "Số lượng";
            if (dgvThongKe.Columns["MaChiNhanh"] != null) dgvThongKe.Columns["MaChiNhanh"].HeaderText = "Chi nhánh";
            if (dgvThongKe.Columns["NhaCungCap"] != null) dgvThongKe.Columns["NhaCungCap"].HeaderText = "Nhà cung cấp";

            // Bang NhanVien
            if (dgvThongKe.Columns["MaNhanVien"] != null) dgvThongKe.Columns["MaNhanVien"].HeaderText = "Mã NV";
            if (dgvThongKe.Columns["HoTen"] != null) dgvThongKe.Columns["HoTen"].HeaderText = "Họ tên";
            if (dgvThongKe.Columns["GioiTinh"] != null) dgvThongKe.Columns["GioiTinh"].HeaderText = "Giới tính";
            if (dgvThongKe.Columns["NgaySinh"] != null) dgvThongKe.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            if (dgvThongKe.Columns["DiaChi"] != null) dgvThongKe.Columns["DiaChi"].HeaderText = "Địa chỉ";
            if (dgvThongKe.Columns["DienThoai"] != null) dgvThongKe.Columns["DienThoai"].HeaderText = "Điện thoại";
            if (dgvThongKe.Columns["NgayVaoLam"] != null) dgvThongKe.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
            if (dgvThongKe.Columns["ChucVu"] != null) dgvThongKe.Columns["ChucVu"].HeaderText = "Chức vụ";
            if (dgvThongKe.Columns["TienLuong"] != null)
            {
                dgvThongKe.Columns["TienLuong"].HeaderText = "Tiền lương";
                dgvThongKe.Columns["TienLuong"].DefaultCellStyle.Format = "N0";
            }
            if (dgvThongKe.Columns["TenDangNhap"] != null) dgvThongKe.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgvThongKe.Columns["MatKhau"] != null) dgvThongKe.Columns["MatKhau"].HeaderText = "Mật khẩu";
            if (dgvThongKe.Columns["QuyenHan"] != null) dgvThongKe.Columns["QuyenHan"].HeaderText = "Quyền hạn";

            // Bang KhachHang
            if (dgvThongKe.Columns["MaKhachHang"] != null) dgvThongKe.Columns["MaKhachHang"].HeaderText = "Mã KH";
            if (dgvThongKe.Columns["CapBac"] != null) dgvThongKe.Columns["CapBac"].HeaderText = "Cấp bậc";
        }
    }
}
