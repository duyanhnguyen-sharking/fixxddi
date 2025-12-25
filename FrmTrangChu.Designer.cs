namespace LoginRegisterWinform
{
    partial class FrmTrangChu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTrangChu));
            pnlLeft = new Panel();
            lblDangXuat = new Label();
            lblTrangChu = new Label();
            label1 = new Label();
            panel1 = new Panel();
            lblGiaHanNhiemVu = new Label();
            lblNhiemVu = new Label();
            lblThongKeBaoCao = new Label();
            lblTongHopGioNCKH = new Label();
            lblSangCheVanBang = new Label();
            lblCongBoKhoaHoc = new Label();
            lblHoidongdanhgia = new Label();
            lblGiaoTrinhTaiLieu = new Label();
            lblQuanLyCanBo = new Label();
            lblDeTai = new Label();
            panel2 = new Panel();
            pnlLeft.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.AutoScroll = true;
            pnlLeft.BackColor = Color.FromArgb(9, 58, 77);
            pnlLeft.Controls.Add(lblGiaHanNhiemVu);
            pnlLeft.Controls.Add(lblDangXuat);
            pnlLeft.Controls.Add(lblNhiemVu);
            pnlLeft.Controls.Add(lblTrangChu);
            pnlLeft.Controls.Add(lblHoidongdanhgia);
            pnlLeft.Controls.Add(lblDeTai);
            pnlLeft.Controls.Add(lblTongHopGioNCKH);
            pnlLeft.Controls.Add(lblThongKeBaoCao);
            pnlLeft.Controls.Add(label1);
            pnlLeft.Controls.Add(panel1);
            pnlLeft.Controls.Add(lblSangCheVanBang);
            pnlLeft.Controls.Add(lblCongBoKhoaHoc);
            pnlLeft.Controls.Add(lblQuanLyCanBo);
            pnlLeft.Controls.Add(lblGiaoTrinhTaiLieu);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(693, 1200);
            pnlLeft.TabIndex = 0;
            // 
            // lblDangXuat
            // 
            lblDangXuat.Cursor = Cursors.Hand;
            lblDangXuat.Dock = DockStyle.Bottom;
            lblDangXuat.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDangXuat.ForeColor = Color.White;
            lblDangXuat.Location = new Point(0, 1133);
            lblDangXuat.Name = "lblDangXuat";
            lblDangXuat.Padding = new Padding(10, 0, 0, 0);
            lblDangXuat.Size = new Size(693, 67);
            lblDangXuat.TabIndex = 10;
            lblDangXuat.Text = "Đăng xuất";
            lblDangXuat.Click += lblThoat_Click;
            // 
            // lblTrangChu
            // 
            lblTrangChu.Cursor = Cursors.Hand;
            lblTrangChu.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangChu.ForeColor = Color.White;
            lblTrangChu.Location = new Point(3, 159);
            lblTrangChu.Name = "lblTrangChu";
            lblTrangChu.Size = new Size(328, 69);
            lblTrangChu.TabIndex = 7;
            lblTrangChu.Text = "🏠 Trang chủ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(136, 3);
            label1.Name = "label1";
            label1.Size = new Size(522, 120);
            label1.TabIndex = 1;
            label1.Text = "Hệ thống quản lý NCKH\r\nCán bộ, giáo viên";
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(130, 116);
            panel1.TabIndex = 0;
            // 
            // lblGiaHanNhiemVu
            // 
            lblGiaHanNhiemVu.AutoSize = true;
            lblGiaHanNhiemVu.Cursor = Cursors.Hand;
            lblGiaHanNhiemVu.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGiaHanNhiemVu.ForeColor = Color.White;
            lblGiaHanNhiemVu.Location = new Point(13, 985);
            lblGiaHanNhiemVu.Name = "lblGiaHanNhiemVu";
            lblGiaHanNhiemVu.Size = new Size(351, 54);
            lblGiaHanNhiemVu.TabIndex = 11;
            lblGiaHanNhiemVu.Text = "Gia hạn nhiệm vụ";
            lblGiaHanNhiemVu.Click += lblGiaHanNhiemVu_Click;
            // 
            // lblNhiemVu
            // 
            lblNhiemVu.AutoSize = true;
            lblNhiemVu.Cursor = Cursors.Hand;
            lblNhiemVu.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNhiemVu.ForeColor = Color.White;
            lblNhiemVu.Location = new Point(13, 1061);
            lblNhiemVu.Name = "lblNhiemVu";
            lblNhiemVu.Size = new Size(206, 54);
            lblNhiemVu.TabIndex = 13;
            lblNhiemVu.Text = "Nhiệm vụ";
            lblNhiemVu.Click += lblNhiemVu_Click;
            // 
            // lblThongKeBaoCao
            // 
            lblThongKeBaoCao.AutoSize = true;
            lblThongKeBaoCao.Cursor = Cursors.Hand;
            lblThongKeBaoCao.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongKeBaoCao.ForeColor = Color.White;
            lblThongKeBaoCao.Location = new Point(12, 631);
            lblThongKeBaoCao.Name = "lblThongKeBaoCao";
            lblThongKeBaoCao.Size = new Size(453, 54);
            lblThongKeBaoCao.TabIndex = 5;
            lblThongKeBaoCao.Text = "📊 Thống kê – báo cáo";
            lblThongKeBaoCao.Click += lblThongKeBaoCao_Click;
            // 
            // lblTongHopGioNCKH
            // 
            lblTongHopGioNCKH.AutoSize = true;
            lblTongHopGioNCKH.Cursor = Cursors.Hand;
            lblTongHopGioNCKH.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongHopGioNCKH.ForeColor = Color.White;
            lblTongHopGioNCKH.Location = new Point(13, 724);
            lblTongHopGioNCKH.Name = "lblTongHopGioNCKH";
            lblTongHopGioNCKH.Size = new Size(468, 54);
            lblTongHopGioNCKH.TabIndex = 4;
            lblTongHopGioNCKH.Text = "⏱ Tổng hợp giờ NCKH";
            lblTongHopGioNCKH.Click += lblTongHopGioNCKH_Click;
            // 
            // lblSangCheVanBang
            // 
            lblSangCheVanBang.AutoSize = true;
            lblSangCheVanBang.Cursor = Cursors.Hand;
            lblSangCheVanBang.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSangCheVanBang.ForeColor = Color.White;
            lblSangCheVanBang.Location = new Point(12, 523);
            lblSangCheVanBang.Name = "lblSangCheVanBang";
            lblSangCheVanBang.Size = new Size(475, 54);
            lblSangCheVanBang.TabIndex = 3;
            lblSangCheVanBang.Text = "💡 Sáng chế – văn bằng";
            lblSangCheVanBang.Click += lblSangCheVanBang_Click;
            // 
            // lblCongBoKhoaHoc
            // 
            lblCongBoKhoaHoc.AutoSize = true;
            lblCongBoKhoaHoc.Cursor = Cursors.Hand;
            lblCongBoKhoaHoc.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCongBoKhoaHoc.ForeColor = Color.White;
            lblCongBoKhoaHoc.Location = new Point(12, 433);
            lblCongBoKhoaHoc.Name = "lblCongBoKhoaHoc";
            lblCongBoKhoaHoc.Size = new Size(429, 54);
            lblCongBoKhoaHoc.TabIndex = 2;
            lblCongBoKhoaHoc.Text = "📄 Công bố khoa học";
            lblCongBoKhoaHoc.Click += lblCongBoKhoaHoc_Click;
            // 
            // lblHoidongdanhgia
            // 
            lblHoidongdanhgia.AutoSize = true;
            lblHoidongdanhgia.Cursor = Cursors.Hand;
            lblHoidongdanhgia.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoidongdanhgia.ForeColor = Color.White;
            lblHoidongdanhgia.Location = new Point(13, 904);
            lblHoidongdanhgia.Name = "lblHoidongdanhgia";
            lblHoidongdanhgia.Size = new Size(440, 54);
            lblHoidongdanhgia.TabIndex = 12;
            lblHoidongdanhgia.Text = "HỘI ĐỒNG ĐÁNH GIÁ";
            lblHoidongdanhgia.Click += lblHoidongdanhgia_Click;
            // 
            // lblGiaoTrinhTaiLieu
            // 
            lblGiaoTrinhTaiLieu.AutoSize = true;
            lblGiaoTrinhTaiLieu.Cursor = Cursors.Hand;
            lblGiaoTrinhTaiLieu.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGiaoTrinhTaiLieu.ForeColor = Color.White;
            lblGiaoTrinhTaiLieu.Location = new Point(6, 341);
            lblGiaoTrinhTaiLieu.Name = "lblGiaoTrinhTaiLieu";
            lblGiaoTrinhTaiLieu.Size = new Size(447, 54);
            lblGiaoTrinhTaiLieu.TabIndex = 1;
            lblGiaoTrinhTaiLieu.Text = "📘 Giáo trình – tài liệu";
            lblGiaoTrinhTaiLieu.Click += lblGiaoTrinhTaiLieu_Click;
            // 
            // lblQuanLyCanBo
            // 
            lblQuanLyCanBo.AutoSize = true;
            lblQuanLyCanBo.Cursor = Cursors.Hand;
            lblQuanLyCanBo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuanLyCanBo.ForeColor = Color.White;
            lblQuanLyCanBo.Location = new Point(12, 247);
            lblQuanLyCanBo.Name = "lblQuanLyCanBo";
            lblQuanLyCanBo.Size = new Size(609, 54);
            lblQuanLyCanBo.TabIndex = 0;
            lblQuanLyCanBo.Text = "📁 Quản lý cán bộ – giảng viên";
            lblQuanLyCanBo.Click += lblQuanLyCanBo_Click;
            // 
            // lblDeTai
            // 
            lblDeTai.AutoSize = true;
            lblDeTai.Cursor = Cursors.Hand;
            lblDeTai.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeTai.ForeColor = Color.White;
            lblDeTai.Location = new Point(13, 818);
            lblDeTai.Name = "lblDeTai";
            lblDeTai.Size = new Size(139, 54);
            lblDeTai.TabIndex = 6;
            lblDeTai.Text = "Đề Tài";
            lblDeTai.Click += label2_Click_1;
            // 
            // panel2
            // 
            panel2.BackgroundImageLayout = ImageLayout.None;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(693, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1227, 1200);
            panel2.TabIndex = 1;
            // 
            // FrmTrangChu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1920, 1200);
            Controls.Add(panel2);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmTrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmTrangChu";
            WindowState = FormWindowState.Maximized;
            FormClosed += FrmTrangChu_FormClosed;
            Load += FrmTrangChu_Load;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Label lblTrangChu;
        private Label lblThongKeBaoCao;
        private Label lblTongHopGioNCKH;
        private Label lblSangCheVanBang;
        private Label lblCongBoKhoaHoc;
        private Label lblGiaoTrinhTaiLieu;
        private Label lblQuanLyCanBo;
        private Label lblDangXuat;
        private Label lblDeTai;
        private Label lblGiaHanNhiemVu;
        private Label lblHoidongdanhgia;
        private Label lblNhiemVu;
    }
}