namespace frmMenu
{
    partial class frmTimKiemSanPham
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.cboChiNhanh = new System.Windows.Forms.ComboBox();
            this.cboTimKiem = new System.Windows.Forms.ComboBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTuKhoa = new System.Windows.Forms.Label();
            this.lblChiNhanh = new System.Windows.Forms.Label();
            this.lblTimTheo = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvOto = new System.Windows.Forms.DataGridView();
            this.colMaOto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenOto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaioto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangSX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNamSX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXuatXu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMauSac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNhaCungCap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChiNhanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOto)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(534, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(358, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "TÌM KIẾM SẢN PHẨM";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnQuayLai);
            this.groupBox1.Controls.Add(this.btnLamMoi);
            this.groupBox1.Controls.Add(this.btnTimKiem);
            this.groupBox1.Controls.Add(this.cboChiNhanh);
            this.groupBox1.Controls.Add(this.cboTimKiem);
            this.groupBox1.Controls.Add(this.txtTimKiem);
            this.groupBox1.Controls.Add(this.lblTuKhoa);
            this.groupBox1.Controls.Add(this.lblChiNhanh);
            this.groupBox1.Controls.Add(this.lblTimTheo);
            this.groupBox1.Location = new System.Drawing.Point(29, 124);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1488, 179);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tìm kiếm sản phẩm";
            // 
            // btnQuayLai
            // 
            this.btnQuayLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnQuayLai.Location = new System.Drawing.Point(710, 112);
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Size = new System.Drawing.Size(104, 30);
            this.btnQuayLai.TabIndex = 8;
            this.btnQuayLai.Text = "Quay lại";
            this.btnQuayLai.UseVisualStyleBackColor = true;
            this.btnQuayLai.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnLamMoi.Location = new System.Drawing.Point(563, 112);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(104, 30);
            this.btnLamMoi.TabIndex = 7;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnTimKiem.Location = new System.Drawing.Point(417, 112);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(104, 30);
            this.btnTimKiem.TabIndex = 6;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.button1_Click);
            // 
            // cboChiNhanh
            // 
            this.cboChiNhanh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cboChiNhanh.FormattingEnabled = true;
            this.cboChiNhanh.Items.AddRange(new object[] {
            "Chi nhánh Hà Nội",
            "Chi nhánh TP HCM"});
            this.cboChiNhanh.Location = new System.Drawing.Point(153, 95);
            this.cboChiNhanh.Name = "cboChiNhanh";
            this.cboChiNhanh.Size = new System.Drawing.Size(183, 28);
            this.cboChiNhanh.TabIndex = 5;
            this.cboChiNhanh.SelectedIndexChanged += new System.EventHandler(this.cboChiNhanh_SelectedIndexChanged);
            // 
            // cboTimKiem
            // 
            this.cboTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cboTimKiem.FormattingEnabled = true;
            this.cboTimKiem.Items.AddRange(new object[] {
            "Mã ô tô",
            "Tên ô tô",
            "Loại ô tô",
            "Hãng sản xuất",
            "Màu sắc",
            "Nhà cung cấp"});
            this.cboTimKiem.Location = new System.Drawing.Point(153, 45);
            this.cboTimKiem.Name = "cboTimKiem";
            this.cboTimKiem.Size = new System.Drawing.Size(183, 28);
            this.cboTimKiem.TabIndex = 4;
            this.cboTimKiem.SelectedIndexChanged += new System.EventHandler(this.cboTimKiem_SelectedIndexChanged);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(464, 42);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(328, 26);
            this.txtTimKiem.TabIndex = 3;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.button1_Click);
            this.txtTimKiem.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimKiem_KeyPress);
            // 
            // lblTuKhoa
            // 
            this.lblTuKhoa.AutoSize = true;
            this.lblTuKhoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuKhoa.Location = new System.Drawing.Point(367, 45);
            this.lblTuKhoa.Name = "lblTuKhoa";
            this.lblTuKhoa.Size = new System.Drawing.Size(81, 20);
            this.lblTuKhoa.TabIndex = 2;
            this.lblTuKhoa.Text = "Từ khóa:";
            // 
            // lblChiNhanh
            // 
            this.lblChiNhanh.AutoSize = true;
            this.lblChiNhanh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChiNhanh.Location = new System.Drawing.Point(39, 103);
            this.lblChiNhanh.Name = "lblChiNhanh";
            this.lblChiNhanh.Size = new System.Drawing.Size(99, 20);
            this.lblChiNhanh.TabIndex = 1;
            this.lblChiNhanh.Text = "Chi nhánh:";
            // 
            // lblTimTheo
            // 
            this.lblTimTheo.AutoSize = true;
            this.lblTimTheo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimTheo.Location = new System.Drawing.Point(39, 45);
            this.lblTimTheo.Name = "lblTimTheo";
            this.lblTimTheo.Size = new System.Drawing.Size(88, 20);
            this.lblTimTheo.TabIndex = 0;
            this.lblTimTheo.Text = "Tìm theo:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvOto);
            this.groupBox2.Location = new System.Drawing.Point(29, 320);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1488, 291);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách sản phẩm";
            // 
            // dgvOto
            // 
            this.dgvOto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOto.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaOto,
            this.colTenOto,
            this.colLoaioto,
            this.colHangSX,
            this.colNamSX,
            this.colXuatXu,
            this.colMauSac,
            this.colGiaBan,
            this.colSoLuong,
            this.colNhaCungCap,
            this.colChiNhanh});
            this.dgvOto.Location = new System.Drawing.Point(43, 40);
            this.dgvOto.Name = "dgvOto";
            this.dgvOto.RowHeadersWidth = 51;
            this.dgvOto.RowTemplate.Height = 24;
            this.dgvOto.Size = new System.Drawing.Size(1429, 231);
            this.dgvOto.TabIndex = 0;
            this.dgvOto.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOto_CellContentClick);
            // 
            // colMaOto
            // 
            this.colMaOto.DataPropertyName = "MaOto";
            this.colMaOto.HeaderText = "Mã ô tô";
            this.colMaOto.MinimumWidth = 6;
            this.colMaOto.Name = "colMaOto";
            this.colMaOto.ReadOnly = true;
            this.colMaOto.Width = 125;
            // 
            // colTenOto
            // 
            this.colTenOto.DataPropertyName = "TenOto";
            this.colTenOto.HeaderText = "Tên ô tô";
            this.colTenOto.MinimumWidth = 6;
            this.colTenOto.Name = "colTenOto";
            this.colTenOto.ReadOnly = true;
            this.colTenOto.Width = 125;
            // 
            // colLoaioto
            // 
            this.colLoaioto.DataPropertyName = "LoaiOto";
            this.colLoaioto.HeaderText = "Loại Ô tô";
            this.colLoaioto.MinimumWidth = 6;
            this.colLoaioto.Name = "colLoaioto";
            this.colLoaioto.ReadOnly = true;
            this.colLoaioto.Width = 125;
            // 
            // colHangSX
            // 
            this.colHangSX.DataPropertyName = "HangSX";
            this.colHangSX.HeaderText = "Hãng sản xuất";
            this.colHangSX.MinimumWidth = 6;
            this.colHangSX.Name = "colHangSX";
            this.colHangSX.ReadOnly = true;
            this.colHangSX.Width = 125;
            // 
            // colNamSX
            // 
            this.colNamSX.DataPropertyName = "NamSX";
            this.colNamSX.HeaderText = "Năm sản xuất";
            this.colNamSX.MinimumWidth = 6;
            this.colNamSX.Name = "colNamSX";
            this.colNamSX.ReadOnly = true;
            this.colNamSX.Width = 125;
            // 
            // colXuatXu
            // 
            this.colXuatXu.DataPropertyName = "XuatXu";
            this.colXuatXu.HeaderText = "Xuất xứ";
            this.colXuatXu.MinimumWidth = 6;
            this.colXuatXu.Name = "colXuatXu";
            this.colXuatXu.ReadOnly = true;
            this.colXuatXu.Width = 125;
            // 
            // colMauSac
            // 
            this.colMauSac.DataPropertyName = "MauSac";
            this.colMauSac.HeaderText = "Màu sắc";
            this.colMauSac.MinimumWidth = 6;
            this.colMauSac.Name = "colMauSac";
            this.colMauSac.ReadOnly = true;
            this.colMauSac.Width = 125;
            // 
            // colGiaBan
            // 
            this.colGiaBan.DataPropertyName = "GiaBan";
            this.colGiaBan.HeaderText = "Giá bán";
            this.colGiaBan.MinimumWidth = 6;
            this.colGiaBan.Name = "colGiaBan";
            this.colGiaBan.ReadOnly = true;
            this.colGiaBan.Width = 125;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.HeaderText = "Số lượng ";
            this.colSoLuong.MinimumWidth = 6;
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            this.colSoLuong.Width = 125;
            // 
            // colNhaCungCap
            // 
            this.colNhaCungCap.DataPropertyName = "NhaCungCap";
            this.colNhaCungCap.HeaderText = "Nhà cung cấp";
            this.colNhaCungCap.MinimumWidth = 6;
            this.colNhaCungCap.Name = "colNhaCungCap";
            this.colNhaCungCap.ReadOnly = true;
            this.colNhaCungCap.Width = 125;
            // 
            // colChiNhanh
            // 
            this.colChiNhanh.DataPropertyName = "ChiNhanh";
            this.colChiNhanh.HeaderText = "Chi nhánh";
            this.colChiNhanh.MinimumWidth = 6;
            this.colChiNhanh.Name = "colChiNhanh";
            this.colChiNhanh.ReadOnly = true;
            this.colChiNhanh.Width = 125;
            // 
            // frmTimKiemSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1556, 651);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "frmTimKiemSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trang tìm kiếm sản phẩm";
            this.Load += new System.EventHandler(this.frmTimKiemSanPham_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.Label lblChiNhanh;
        private System.Windows.Forms.Label lblTimTheo;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.ComboBox cboChiNhanh;
        private System.Windows.Forms.ComboBox cboTimKiem;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvOto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaOto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenOto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaioto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNamSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colXuatXu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMauSac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhaCungCap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChiNhanh;
    }
}