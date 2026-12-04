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
    public partial class frmThongKeBaoCao : Form
    {
        public frmThongKeBaoCao()
        {
            InitializeComponent();
            cbbChonTK.SelectedIndexChanged += cbbChonTK_SelectedIndexChanged;
        }

        SqlConnection cnn;
        SqlCommand cmd;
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
        private void btnQuaylai_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMenu frm = new frmMenu();
            frm.ShowDialog();
        }

        private void frmThongKeBaoCao_Load(object sender, EventArgs e)
        {

        }

        private void cbbChonTK_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cbbChonTK.SelectedIndex;
            string sql = "";

            // Chọn câu SQL tương ứng với mục đang chọn trên cbbChonTK
            if (idx == 0)
            {
                sql = @"SELECT CONVERT(varchar(10), hd.NgayLap, 103) AS Ngay,
                   MONTH(hd.NgayLap) AS Thang,
                   hh.TenHang AS MatHang,
                   hh.NhomHang AS NhomHang,
                   nv.HoTen AS NhanVien,
                   SUM(ct.SoLuong * ct.DonGiaBan) AS DoanhThu
            FROM HoaDon hd
            JOIN ChiTietHoaDon ct ON hd.MaHoaDon = ct.MaHoaDon
            JOIN HangHoa hh ON ct.MaHang = hh.MaHang
            JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
            GROUP BY CONVERT(varchar(10), hd.NgayLap, 103), MONTH(hd.NgayLap), hh.TenHang, hh.NhomHang, nv.HoTen";
            }
            else if (idx == 1)
            {
                sql = @"SELECT hh.MaHang,
                               hh.TenHang,
                               hh.NhomHang,
                               hh.SoLuongTon AS TonKho,
                               ISNULL(SUM(ct.SoLuong), 0) AS TongBan,
                               CASE
                                   WHEN hh.SoLuongTon = 0 THEN N'Đã hết'
                                   WHEN hh.SoLuongTon <= hh.NguongSapHet THEN N'Sắp hết'
                                   ELSE N'Còn hàng'
                               END AS TrangThaiTon,
                               CASE
                                   WHEN ISNULL(SUM(ct.SoLuong), 0) >= 10 THEN N'Bán chạy'
                                   ELSE N'Bán chậm'
                               END AS SucBan
                        FROM HangHoa hh
                        LEFT JOIN ChiTietHoaDon ct ON hh.MaHang = ct.MaHang
                        GROUP BY hh.MaHang, hh.TenHang, hh.NhomHang, hh.SoLuongTon, hh.NguongSapHet";
            }
            else if (idx == 2)
            {
                sql = @"SELECT pn.MaPhieuNhap,
                               CONVERT(varchar(10), pn.NgayNhap, 103) AS NgayNhap,
                               ncc.TenNCC AS NhaCungCap,
                               SUM(ct.SoLuong) AS SoLuongNhap,
                               SUM(ct.SoLuong * ct.DonGiaNhap) AS GiaTriNhap,
                               pn.ChiPhiVanHanh,
                               SUM(ct.SoLuong * ct.DonGiaNhap) + pn.ChiPhiVanHanh AS TongChiPhi
                        FROM PhieuNhap pn
                        JOIN ChiTietPhieuNhap ct ON pn.MaPhieuNhap = ct.MaPhieuNhap
                        JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                        GROUP BY pn.MaPhieuNhap, CONVERT(varchar(10), pn.NgayNhap, 103), ncc.TenNCC, pn.ChiPhiVanHanh";
            }
            else if (idx == 3)
            {
                sql = @"SELECT hd.MaHoaDon,
                               CONVERT(varchar(10), hd.NgayLap, 103) AS NgayLap,
                               kh.HoTen AS KhachHang,
                               ISNULL(SUM(ct.SoLuong), 0) AS SoLuongBan,
                               ISNULL((SELECT SUM(th.SoLuongTra) FROM TraHang th WHERE th.MaHoaDon = hd.MaHoaDon), 0) AS SoLuongTra,
                               SUM(ct.SoLuong * ct.DonGiaBan) AS TienBan,
                               hd.TrangThaiThanhToan AS ThanhToan
                        FROM HoaDon hd
                        JOIN KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
                        JOIN ChiTietHoaDon ct ON hd.MaHoaDon = ct.MaHoaDon
                        GROUP BY hd.MaHoaDon, CONVERT(varchar(10), hd.NgayLap, 103), kh.HoTen, hd.TrangThaiThanhToan";
            }
            else if (idx == 4)
            {
                sql = @"SELECT ISNULL((SELECT SUM(SoLuong * DonGiaBan) FROM ChiTietHoaDon), 0) AS DoanhThu,
                               ISNULL((SELECT SUM(SoLuong * DonGiaNhap) FROM ChiTietPhieuNhap), 0) +
                               ISNULL((SELECT SUM(ChiPhiVanHanh) FROM PhieuNhap), 0) +
                               ISNULL((SELECT SUM(TienHoan) FROM TraHang), 0) AS ChiPhiNhapVaVanHanh,
                               ISNULL((SELECT SUM(SoLuong * DonGiaBan) FROM ChiTietHoaDon), 0) -
                               (ISNULL((SELECT SUM(SoLuong * DonGiaNhap) FROM ChiTietPhieuNhap), 0) +
                                ISNULL((SELECT SUM(ChiPhiVanHanh) FROM PhieuNhap), 0) +
                                ISNULL((SELECT SUM(TienHoan) FROM TraHang), 0)) AS LoiNhuan";
            }
            else if (idx == 5)
            {
                sql = @"SELECT nv.MaNhanVien,
                               nv.HoTen,
                               nv.ChucVu,
                               COUNT(DISTINCT hd.MaHoaDon) AS SoDon,
                               ISNULL(SUM(ct.SoLuong * ct.DonGiaBan), 0) AS DoanhThu,
                               CASE
                                   WHEN COUNT(DISTINCT hd.MaHoaDon) >= 5 THEN N'Hiệu quả cao'
                                   WHEN COUNT(DISTINCT hd.MaHoaDon) >= 1 THEN N'Đạt'
                                   ELSE N'Chưa có đơn'
                               END AS HieuQua
                        FROM NhanVien nv
                        LEFT JOIN HoaDon hd ON nv.MaNhanVien = hd.MaNhanVien
                        LEFT JOIN ChiTietHoaDon ct ON hd.MaHoaDon = ct.MaHoaDon
                        GROUP BY nv.MaNhanVien, nv.HoTen, nv.ChucVu";
            }
            else
            {
                return;
            }

            try
            {
                ketnoi();
                cmd = new SqlCommand(sql, cnn);
                da = new SqlDataAdapter(cmd);
                dt = new DataTable();
                da.Fill(dt);
                dataBaoCao.DataSource = null;
                dataBaoCao.DataSource = dt;
                ngatketnoi();
            }
            catch (Exception ex)
            {
                ngatketnoi();
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message);
            }
        }

        private void btnQuaylai_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            frmMenu frm = new frmMenu();
            frm.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
