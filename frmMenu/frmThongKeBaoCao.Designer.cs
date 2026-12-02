namespace frmMenu
{
    partial class frmThongKeBaoCao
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblBaoCao = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnQuaylai = new System.Windows.Forms.Button();
            this.lblChonTK = new System.Windows.Forms.Label();
            this.cbbChonTK = new System.Windows.Forms.ComboBox();
            this.dataBaoCao = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaoCao
            // 
            this.lblBaoCao.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblBaoCao.Font = new System.Drawing.Font("Microsoft Sans Serif", 23.77358F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoCao.ForeColor = System.Drawing.Color.Red;
            this.lblBaoCao.Location = new System.Drawing.Point(330, 19);
            this.lblBaoCao.Name = "lblBaoCao";
            this.lblBaoCao.Size = new System.Drawing.Size(604, 46);
            this.lblBaoCao.TabIndex = 0;
            this.lblBaoCao.Text = "THỐNG KÊ BÁO CÁO DOANH THU";
            this.lblBaoCao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnQuaylai);
            this.panel1.Controls.Add(this.lblChonTK);
            this.panel1.Controls.Add(this.cbbChonTK);
            this.panel1.Controls.Add(this.lblBaoCao);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1297, 177);
            this.panel1.TabIndex = 4;
            // 
            // btnQuaylai
            // 
            this.btnQuaylai.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuaylai.Location = new System.Drawing.Point(1084, 90);
            this.btnQuaylai.Name = "btnQuaylai";
            this.btnQuaylai.Size = new System.Drawing.Size(116, 36);
            this.btnQuaylai.TabIndex = 7;
            this.btnQuaylai.Text = "Quay Lại";
            this.btnQuaylai.UseVisualStyleBackColor = true;
            this.btnQuaylai.Click += new System.EventHandler(this.btnQuaylai_Click_1);
            // 
            // lblChonTK
            // 
            this.lblChonTK.AutoSize = true;
            this.lblChonTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChonTK.Location = new System.Drawing.Point(60, 90);
            this.lblChonTK.Name = "lblChonTK";
            this.lblChonTK.Size = new System.Drawing.Size(215, 25);
            this.lblChonTK.TabIndex = 6;
            this.lblChonTK.Text = "Chọn Loại Thống Kê:";
            // 
            // cbbChonTK
            // 
            this.cbbChonTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.26415F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbChonTK.FormattingEnabled = true;
            this.cbbChonTK.Items.AddRange(new object[] {
            "1. Báo cáo doanh thu (Ngày, Tháng, Mặt hàng, Nhóm, Nhân viên)",
            "2. Báo cáo hàng hóa (Tồn kho, Sắp hết, Đã hết, Bán chạy/chậm)",
            "3. Báo cáo nhập hàng (SL, Giá trị, Nhà cung cấp, Chi phí)",
            "4. Báo cáo bán hàng (Hóa đơn, SL bán, Trả hàng, Thanh toán)\"",
            "5. Báo cáo lợi nhuận (Doanh thu - Chi phí nhập/vận hành)",
            "6. Báo cáo nhân viên (Doanh thu, Số đơn, Hiệu quả)"});
            this.cbbChonTK.Location = new System.Drawing.Point(281, 90);
            this.cbbChonTK.Name = "cbbChonTK";
            this.cbbChonTK.Size = new System.Drawing.Size(770, 33);
            this.cbbChonTK.TabIndex = 5;
            this.cbbChonTK.SelectedIndexChanged += new System.EventHandler(this.cbbChonTK_SelectedIndexChanged);
            // 
            // dataBaoCao
            // 
            this.dataBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataBaoCao.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.22642F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataBaoCao.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataBaoCao.Location = new System.Drawing.Point(0, 175);
            this.dataBaoCao.Name = "dataBaoCao";
            this.dataBaoCao.RowHeadersWidth = 45;
            this.dataBaoCao.Size = new System.Drawing.Size(1297, 451);
            this.dataBaoCao.TabIndex = 3;
            // 
            // frmThongKeBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1297, 626);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataBaoCao);
            this.MaximizeBox = false;
            this.Name = "frmThongKeBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thống Kê Doanh Thu";
            this.Load += new System.EventHandler(this.frmThongKeBaoCao_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataBaoCao)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBaoCao;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnQuaylai;
        private System.Windows.Forms.Label lblChonTK;
        private System.Windows.Forms.ComboBox cbbChonTK;
        private System.Windows.Forms.DataGridView dataBaoCao;
    }
}