using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmMenu
{
    public partial class frmQuanLyOtoHN : Form
    {
        private DataTable dtOto = new DataTable();
        private string duongDanAnh = "";
        private DataRow dongDangChon = null;

        public frmQuanLyOtoHN()
        {
            InitializeComponent();
        }

        // Doi ten Database neu can.
        string chuoikn = @"Data Source=localhost;Initial Catalog=QuanLy;Integrated Security=True";

        private void TaiDuLieu()
        {
            string sql = @"SELECT o.MaOto, o.TenOto, o.LoaiOto, o.HangSX,
                o.NamSX, o.XuatXu, o.MauSac, o.GiaNhap, o.GiaBan,
                o.SoLuong, o.NhaCungCap, c.TenChiNhanh AS ChiNhanh,
                o.HinhAnh, o.MaChiNhanh
                FROM Oto o INNER JOIN ChiNhanh c ON o.MaChiNhanh = c.MaChiNhanh";
            using (SqlConnection cnn = new SqlConnection(chuoikn))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cnn))
            {
                DataTable bang = new DataTable();
                da.Fill(bang);
                bang.PrimaryKey = new DataColumn[] { bang.Columns["MaOto"], bang.Columns["MaChiNhanh"] };
                dtOto = bang;
                dgvOto.DataSource = dtOto;
            }
            LamMoi();
        }

        private string MaChiNhanh()
        {
            return cboChiNhanh.SelectedIndex == 0 ? "CN01" : "CN02";
        }

        private void GanThamSo(SqlCommand cmd)
        {
            cmd.Parameters.Add("@MaOto", SqlDbType.VarChar, 10).Value = txtMaOto.Text.Trim();
            cmd.Parameters.Add("@TenOto", SqlDbType.NVarChar, 100).Value = txtTenOto.Text.Trim();
            cmd.Parameters.Add("@LoaiOto", SqlDbType.NVarChar, 50).Value = cboLoaiOto.Text;
            cmd.Parameters.Add("@HangSX", SqlDbType.NVarChar, 50).Value = cboHangSX.Text;
            cmd.Parameters.Add("@NamSX", SqlDbType.Int).Value = (int)nudNamSX.Value;
            cmd.Parameters.Add("@XuatXu", SqlDbType.NVarChar, 50).Value = txtXuatXu.Text.Trim();
            cmd.Parameters.Add("@MauSac", SqlDbType.NVarChar, 30).Value = cboMauSac.Text;
            foreach (string ten in new[] { "@GiaNhap", "@GiaBan" })
            {
                SqlParameter p = cmd.Parameters.Add(ten, SqlDbType.Decimal);
                p.Precision = 18; p.Scale = 2;
                p.Value = decimal.Parse(ten == "@GiaNhap" ? txtGiaNhap.Text : txtGiaBan.Text);
            }
            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = (int)nudSoLuong.Value;
            cmd.Parameters.Add("@NhaCungCap", SqlDbType.NVarChar, 100).Value = cboNhaCungCap.Text;
            cmd.Parameters.Add("@HinhAnh", SqlDbType.NVarChar, 500).Value = string.IsNullOrEmpty(duongDanAnh) ? (object)DBNull.Value : duongDanAnh;
            cmd.Parameters.Add("@MaChiNhanh", SqlDbType.VarChar, 10).Value = MaChiNhanh();
        }

        private void ThucThi(string sql, bool nhapLieu, bool dongCu)
        {
            try
            {
                int n;
                using (SqlConnection cnn = new SqlConnection(chuoikn))
                using (SqlCommand cmd = new SqlCommand(sql, cnn))
                {
                    if (nhapLieu) GanThamSo(cmd);
                    if (dongCu)
                    {
                        cmd.Parameters.Add("@MaCu", SqlDbType.VarChar, 10).Value = dongDangChon["MaOto"];
                        cmd.Parameters.Add("@ChiNhanhCu", SqlDbType.VarChar, 10).Value = dongDangChon["MaChiNhanh"];
                    }
                    cnn.Open();
                    n = cmd.ExecuteNonQuery();
                }
                MessageBox.Show(n > 0 ? "Thao tác thành công!" : "Không tìm thấy bản ghi cần cập nhật!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Number == 2627 || ex.Number == 2601 ? "Mã ô tô đã tồn tại tại chi nhánh này!" : "Lỗi SQL: " + ex.Message);
                return;
            }
            try { TaiDuLieu(); }
            catch (Exception ex) { MessageBox.Show("Không thể tải lại dữ liệu: " + ex.Message); }
        }

        private void frmQuanLyOto_Load(object sender, EventArgs e)
        {
            try
            {
                KhoiTaoComboBox();
                KhoiTaoBang();
                TaiDuLieu();
                CanGiuaGiaoDien();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // Khởi tạo ComboBox
        private void KhoiTaoComboBox()
        {
            cboLoaiOto.Items.Clear();
            cboLoaiOto.Items.AddRange(new string[]
            {
                "Sedan",
                "SUV",
                "Hatchback",
                "MPV",
                "Crossover",
                "Pickup",
                "Coupe",
                "Convertible"
            });

            cboHangSX.Items.Clear();
            cboHangSX.Items.AddRange(new string[]
            {
                "Toyota",
                "Honda",
                "Ford",
                "Hyundai",
                "Kia",
                "Mazda",
                "Mitsubishi",
                "Mercedes-Benz",
                "BMW",
                "Audi",
                "VinFast",
                "Nissan"
            });

            cboMauSac.Items.Clear();
            cboMauSac.Items.AddRange(new string[]
            {
                "Trắng",
                "Đen",
                "Xám",
                "Bạc",
                "Đỏ",
                "Xanh dương",
                "Xanh lá",
                "Nâu",
                "Vàng"
            });

            cboNhaCungCap.Items.Clear();
            cboNhaCungCap.Items.AddRange(new string[]
            {
                "Toyota Việt Nam",
                "Honda Việt Nam",
                "Ford Việt Nam",
                "Hyundai Thành Công",
                "THACO Auto",
                "VinFast"
            });

            cboChiNhanh.Items.Clear();
            cboChiNhanh.Items.AddRange(new string[] { "Chi nhánh Hà Nội", "Chi nhánh TP HCM" });
            cboChiNhanh.DropDownStyle = ComboBoxStyle.DropDownList;
           
          

          

            nudNamSX.Minimum = 1900;
            nudNamSX.Maximum = DateTime.Now.Year + 1;
            nudNamSX.Value = DateTime.Now.Year;

            nudSoLuong.Minimum = 0;
            nudSoLuong.Maximum = 10000;

            picOto.SizeMode = PictureBoxSizeMode.Zoom;
        }

        // Khởi tạo bảng dữ liệu
        private void KhoiTaoBang()
        {
            dgvOto.AutoGenerateColumns = false;

            dgvOto.Columns["colMaOto"].DataPropertyName = "MaOto";
            dgvOto.Columns["colTenOto"].DataPropertyName = "TenOto";
            dgvOto.Columns["colLoaiOto"].DataPropertyName = "LoaiOto";
            dgvOto.Columns["colHangSX"].DataPropertyName = "HangSX";
            dgvOto.Columns["colNamSX"].DataPropertyName = "NamSX";
            dgvOto.Columns["colXuatXu"].DataPropertyName = "XuatXu";
            dgvOto.Columns["colMauSac"].DataPropertyName = "MauSac";
            dgvOto.Columns["colGiaNhap"].DataPropertyName = "GiaNhap";
            dgvOto.Columns["colGiaBan"].DataPropertyName = "GiaBan";
            dgvOto.Columns["colSoLuong"].DataPropertyName = "SoLuong";
            dgvOto.Columns["colNhaCungCap"].DataPropertyName = "NhaCungCap";
            DataGridViewColumn cotChiNhanh = dgvOto.Columns["colChiNhanh"] ?? dgvOto.Columns["colMoTa"];
            if (cotChiNhanh == null) throw new InvalidOperationException("Thiếu cột colChiNhanh trong Designer.");
            cotChiNhanh.HeaderText = "Chi nhánh";
            cotChiNhanh.DataPropertyName = "ChiNhanh";

            dgvOto.Columns["colGiaNhap"].DefaultCellStyle.Format = "N0";
            dgvOto.Columns["colGiaBan"].DefaultCellStyle.Format = "N0";

            dgvOto.DataSource = dtOto;

            dgvOto.ReadOnly = true;
            dgvOto.AllowUserToAddRows = false;
            dgvOto.AllowUserToDeleteRows = false;
            dgvOto.MultiSelect = false;

            dgvOto.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        // Kiểm tra dữ liệu
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaOto.Text))
            {
                MessageBox.Show("Vui lòng nhập mã ô tô!");
                txtMaOto.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenOto.Text))
            {
                MessageBox.Show("Vui lòng nhập tên ô tô!");
                txtTenOto.Focus();
                return false;
            }

            if (cboLoaiOto.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn loại ô tô!");
                cboLoaiOto.Focus();
                return false;
            }

            if (cboHangSX.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn hãng sản xuất!");
                cboHangSX.Focus();
                return false;
            }

            if (cboMauSac.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn màu sắc!");
                cboMauSac.Focus();
                return false;
            }

            if (!decimal.TryParse(txtGiaNhap.Text,
                out decimal giaNhap) || giaNhap <= 0)
            {
                MessageBox.Show("Giá nhập không hợp lệ!");
                txtGiaNhap.Focus();
                return false;
            }

            if (!decimal.TryParse(txtGiaBan.Text,
                out decimal giaBan) || giaBan <= 0)
            {
                MessageBox.Show("Giá bán không hợp lệ!");
                txtGiaBan.Focus();
                return false;
            }

            if (cboNhaCungCap.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!");
                cboNhaCungCap.Focus();
                return false;
            }

            if (cboChiNhanh.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn chi nhánh!");
                return false;
            }
            return true;
        }

        // Thêm ô tô
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;
            ThucThi(@"INSERT INTO Oto (MaOto, TenOto, LoaiOto, HangSX, NamSX, XuatXu,
                MauSac, GiaNhap, GiaBan, SoLuong, NhaCungCap, HinhAnh, MaChiNhanh)
                VALUES (@MaOto, @TenOto, @LoaiOto, @HangSX, @NamSX, @XuatXu,
                @MauSac, @GiaNhap, @GiaBan, @SoLuong, @NhaCungCap, @HinhAnh, @MaChiNhanh)", true, false);
        }

        // Sửa thông tin ô tô
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dongDangChon == null) { MessageBox.Show("Vui lòng chọn ô tô cần sửa!"); return; }
            if (!KiemTraDuLieu()) return;
            ThucThi(@"UPDATE Oto SET TenOto=@TenOto, LoaiOto=@LoaiOto, HangSX=@HangSX,
                NamSX=@NamSX, XuatXu=@XuatXu, MauSac=@MauSac, GiaNhap=@GiaNhap,
                GiaBan=@GiaBan, SoLuong=@SoLuong, NhaCungCap=@NhaCungCap,
                HinhAnh=@HinhAnh, MaChiNhanh=@MaChiNhanh
                WHERE MaOto=@MaCu AND MaChiNhanh=@ChiNhanhCu", true, true);
        }

        // Xóa ô tô
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dongDangChon == null) { MessageBox.Show("Vui lòng chọn ô tô cần xóa!"); return; }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa ô tô này không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                ThucThi("DELETE FROM Oto WHERE MaOto=@MaCu AND MaChiNhanh=@ChiNhanhCu", false, true);
        }

        // Tìm kiếm ô tô
        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        // Lấy thông tin từ dòng được chọn
        private void dgvOto_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView rowView =
                dgvOto.Rows[e.RowIndex].DataBoundItem as DataRowView;

            if (rowView == null)
                return;

            dongDangChon = rowView.Row;

            txtMaOto.Text = dongDangChon["MaOto"].ToString();
            txtTenOto.Text = dongDangChon["TenOto"].ToString();
            cboLoaiOto.Text = dongDangChon["LoaiOto"].ToString();
            cboHangSX.Text = dongDangChon["HangSX"].ToString();

            nudNamSX.Value =
                Convert.ToDecimal(dongDangChon["NamSX"]);

            txtXuatXu.Text = dongDangChon["XuatXu"].ToString();
            cboMauSac.Text = dongDangChon["MauSac"].ToString();

            txtGiaNhap.Text = dongDangChon["GiaNhap"].ToString();
            txtGiaBan.Text = dongDangChon["GiaBan"].ToString();

            nudSoLuong.Value =
                Convert.ToDecimal(dongDangChon["SoLuong"]);

            cboNhaCungCap.Text =
                dongDangChon["NhaCungCap"].ToString();


            cboChiNhanh.SelectedIndex = dongDangChon["MaChiNhanh"].ToString() == "CN01" ? 0 : 1;
            duongDanAnh = dongDangChon["HinhAnh"].ToString();

            HienThiAnh(duongDanAnh);

            txtMaOto.ReadOnly = true;
        }

        // Chọn hình ảnh
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh ô tô";

                ofd.Filter =
                    "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (HienThiAnh(ofd.FileName))
                    {
                        duongDanAnh = ofd.FileName;
                    }
                }
            }
        }

        private bool HienThiAnh(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                XoaAnh();
                return true;
            }

            if (!File.Exists(path))
            {
                XoaAnh();
                MessageBox.Show("Không tìm thấy hình ảnh!");
                return false;
            }

            try
            {
                using (Image anh = Image.FromFile(path))
                {
                    Bitmap anhMoi = new Bitmap(anh);

                    XoaAnh();

                    picOto.Image = anhMoi;
                }

                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Không thể mở hình ảnh!");
                return false;
            }
        }

        private void XoaAnh()
        {
            if (picOto.Image != null)
            {
                Image anhCu = picOto.Image;
                picOto.Image = null;
                anhCu.Dispose();
            }
        }

        // Làm mới thông tin nhập liệu
        private void LamMoiNhapLieu()
        {
            txtMaOto.Clear();
            txtTenOto.Clear();
            txtXuatXu.Clear();
            txtGiaNhap.Clear();
            txtGiaBan.Clear();


            cboLoaiOto.SelectedIndex = -1;
            cboHangSX.SelectedIndex = -1;
            cboMauSac.SelectedIndex = -1;
            cboNhaCungCap.SelectedIndex = -1;
            cboChiNhanh.SelectedIndex = -1;

            nudNamSX.Value = DateTime.Now.Year;
            nudSoLuong.Value = 0;

            duongDanAnh = "";

            XoaAnh();

            dongDangChon = null;

            txtMaOto.ReadOnly = false;

            dgvOto.ClearSelection();
        }

        private void LamMoi()
        {
            LamMoiNhapLieu();

        

            dtOto.DefaultView.RowFilter = "";

            dgvOto.ClearSelection();

            txtMaOto.Focus();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try { TaiDuLieu(); }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // Thoát Form
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                "Bạn có muốn thoát khỏi Form quản lý ô tô không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Các sự kiện đã được Designer tạo trước đó

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtMaOto_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void cboLoaiOto_SelectedIndexChanged(
            object sender, EventArgs e)
        {

        }

        private void dgvOto_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void CanGiuaGiaoDien()
        {
            if (pnlMain == null)
                return;

            pnlMain.Left = Math.Max(0,
                (this.ClientSize.Width - pnlMain.Width) / 2);

            pnlMain.Top = Math.Max(0,
                (this.ClientSize.Height - pnlMain.Height) / 2);
        }

        private void pnlMain_Resize(object sender, EventArgs e)
        {
            CanGiuaGiaoDien();
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            btnThoat_Click(sender, e);
        }

        private void lblTimTheo_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }



        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void cboChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void grpDanhSachOto_Enter(object sender, EventArgs e)
        {

        }

        private void cboNhaCungCap_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnChonAnh_Click_1(object sender, EventArgs e)
        {

        }

        private void nudSoLuong_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cboMauSac_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboHangSX_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {

        }

        private void txtGiaBan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGiaNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtXuatXu_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenOto_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

        private void picOto_Click(object sender, EventArgs e)
        {

        }
    }
}