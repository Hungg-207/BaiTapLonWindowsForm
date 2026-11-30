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
        string chuoikn = @"Data Source=HUNGGDAY\SQLEXPRESS;Initial Catalog=QuanLy;Integrated Security=True;User ID=sa";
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
                this.Hide();
            }
        }

        private void frmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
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
                cmd.Parameters.AddWithValue("@CapBac", cbbCapbac.Text.Trim());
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
    }
}
