namespace LoginRegisterWinform
{
    partial class FrmCongBoKhoaHoc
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvCongBo = new DataGridView();
            colMaCBKH = new DataGridViewTextBoxColumn();
            colTieuDe = new DataGridViewTextBoxColumn();
            colLoaiHinh = new DataGridViewTextBoxColumn();
            colLinhVuc = new DataGridViewTextBoxColumn();
            colNam = new DataGridViewTextBoxColumn();
            colTuKhoa = new DataGridViewTextBoxColumn();
            colNgonNgu = new DataGridViewTextBoxColumn();
            colNgayXB = new DataGridViewTextBoxColumn();
            colGioKH = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            panel2 = new Panel();
            pnlContent = new Panel();
            tabThongTinCongBo = new TabControl();
            tabThongTinChung = new TabPage();
            panelRowTitle = new Panel();
            numGio = new NumericUpDown();
            numNam = new NumericUpDown();
            lblGio = new Label();
            dtNgayXB = new DateTimePicker();
            cbNgonNgu = new ComboBox();
            txtTuKhoa = new TextBox();
            lblNgayXB = new Label();
            lblNgonNgu = new Label();
            lblTukhoa = new Label();
            lblNam = new Label();
            txtLinhVuc = new TextBox();
            lblLinhvuc = new Label();
            cbLoai = new ComboBox();
            lblLoai = new Label();
            txtTieuDe = new TextBox();
            lblTieuDe = new Label();
            tabTacGia = new TabPage();
            panel6 = new Panel();
            btnXoaTacGia = new Button();
            btnThemTacGia = new Button();
            numTyLe = new NumericUpDown();
            txtVaiTro = new TextBox();
            cbGiangVien = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel4 = new Panel();
            label5 = new Label();
            lblTongTyLe = new Label();
            label4 = new Label();
            panel5 = new Panel();
            dgvTacGia = new DataGridView();
            colHoTen = new DataGridViewTextBoxColumn();
            colDonViCongTac = new DataGridViewTextBoxColumn();
            colHocHam = new DataGridViewTextBoxColumn();
            colHocVi = new DataGridViewTextBoxColumn();
            colVaiTro = new DataGridViewTextBoxColumn();
            colTyLeDongGop = new DataGridViewTextBoxColumn();
            tabTapChiHoiNghi = new TabPage();
            grpTapChi = new GroupBox();
            grpHoiNghi = new GroupBox();
            txtDOI_HoiNghi = new TextBox();
            txtISBN = new TextBox();
            txtNhaXB = new TextBox();
            txtDiaDiem = new TextBox();
            dtpThoiGianHN = new DateTimePicker();
            txtTenHoiNghi = new TextBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            txtDOI_TapChi = new TextBox();
            label9 = new Label();
            cbXepHang = new ComboBox();
            label8 = new Label();
            txtISSN = new TextBox();
            label7 = new Label();
            txtTenTapChi = new TextBox();
            label6 = new Label();
            panel3 = new Panel();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCongBo).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlContent.SuspendLayout();
            tabThongTinCongBo.SuspendLayout();
            tabThongTinChung.SuspendLayout();
            panelRowTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            tabTacGia.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTyLe).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).BeginInit();
            tabTapChiHoiNghi.SuspendLayout();
            grpTapChi.SuspendLayout();
            grpHoiNghi.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCongBo
            // 
            dgvCongBo.AllowUserToAddRows = false;
            dgvCongBo.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(243, 244, 246);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCongBo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCongBo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCongBo.Columns.AddRange(new DataGridViewColumn[] { colMaCBKH, colTieuDe, colLoaiHinh, colLinhVuc, colNam, colTuKhoa, colNgonNgu, colNgayXB, colGioKH });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCongBo.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCongBo.Dock = DockStyle.Fill;
            dgvCongBo.EnableHeadersVisualStyles = false;
            dgvCongBo.GridColor = Color.FromArgb(229, 231, 235);
            dgvCongBo.Location = new Point(10, 10);
            dgvCongBo.MultiSelect = false;
            dgvCongBo.Name = "dgvCongBo";
            dgvCongBo.RowHeadersVisible = false;
            dgvCongBo.RowHeadersWidth = 51;
            dgvCongBo.ScrollBars = ScrollBars.Vertical;
            dgvCongBo.Size = new Size(1900, 257);
            dgvCongBo.TabIndex = 4;
            dgvCongBo.CellClick += dgvCongBo_CellClick;
            // 
            // colMaCBKH
            // 
            colMaCBKH.DataPropertyName = "MaCBKH";
            colMaCBKH.HeaderText = "Mã";
            colMaCBKH.MinimumWidth = 6;
            colMaCBKH.Name = "colMaCBKH";
            colMaCBKH.ReadOnly = true;
            colMaCBKH.Width = 60;
            // 
            // colTieuDe
            // 
            colTieuDe.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTieuDe.DataPropertyName = "TieuDe";
            colTieuDe.HeaderText = "Tiêu đề";
            colTieuDe.MinimumWidth = 6;
            colTieuDe.Name = "colTieuDe";
            colTieuDe.ReadOnly = true;
            // 
            // colLoaiHinh
            // 
            colLoaiHinh.DataPropertyName = "LoaiHinh";
            colLoaiHinh.HeaderText = "Loại";
            colLoaiHinh.MinimumWidth = 6;
            colLoaiHinh.Name = "colLoaiHinh";
            colLoaiHinh.ReadOnly = true;
            colLoaiHinh.Width = 135;
            // 
            // colLinhVuc
            // 
            colLinhVuc.DataPropertyName = "LinhVuc";
            colLinhVuc.HeaderText = "Lĩnh vực";
            colLinhVuc.MinimumWidth = 6;
            colLinhVuc.Name = "colLinhVuc";
            colLinhVuc.ReadOnly = true;
            colLinhVuc.Width = 130;
            // 
            // colNam
            // 
            colNam.DataPropertyName = "NamCongBo";
            colNam.HeaderText = "Năm";
            colNam.MinimumWidth = 6;
            colNam.Name = "colNam";
            colNam.ReadOnly = true;
            colNam.Width = 135;
            // 
            // colTuKhoa
            // 
            colTuKhoa.DataPropertyName = "TuKhoa";
            colTuKhoa.HeaderText = "Từ khóa";
            colTuKhoa.MinimumWidth = 6;
            colTuKhoa.Name = "colTuKhoa";
            colTuKhoa.Width = 125;
            // 
            // colNgonNgu
            // 
            colNgonNgu.DataPropertyName = "NgonNgu";
            colNgonNgu.HeaderText = "Ngôn ngữ";
            colNgonNgu.MinimumWidth = 6;
            colNgonNgu.Name = "colNgonNgu";
            colNgonNgu.Width = 125;
            // 
            // colNgayXB
            // 
            colNgayXB.DataPropertyName = "NgayXuatBan";
            colNgayXB.HeaderText = " Ngày XB";
            colNgayXB.MinimumWidth = 6;
            colNgayXB.Name = "colNgayXB";
            colNgayXB.Width = 125;
            // 
            // colGioKH
            // 
            colGioKH.DataPropertyName = "GioKhoaHoc";
            colGioKH.HeaderText = "Giờ";
            colGioKH.MinimumWidth = 6;
            colGioKH.Name = "colGioKH";
            colGioKH.ReadOnly = true;
            colGioKH.Width = 130;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1920, 125);
            panel1.TabIndex = 5;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(13, 110, 253);
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 1;
            btnBack.Text = "Trở lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(11, 60, 93);
            lblTitle.Location = new Point(269, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(426, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CÔNG BỐ KHOA HỌC";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvCongBo);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 125);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(1920, 277);
            panel2.TabIndex = 6;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(tabThongTinCongBo);
            pnlContent.Controls.Add(panel3);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 402);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(15);
            pnlContent.Size = new Size(1920, 798);
            pnlContent.TabIndex = 7;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // tabThongTinCongBo
            // 
            tabThongTinCongBo.Controls.Add(tabThongTinChung);
            tabThongTinCongBo.Controls.Add(tabTacGia);
            tabThongTinCongBo.Controls.Add(tabTapChiHoiNghi);
            tabThongTinCongBo.Dock = DockStyle.Fill;
            tabThongTinCongBo.Location = new Point(15, 15);
            tabThongTinCongBo.Name = "tabThongTinCongBo";
            tabThongTinCongBo.SelectedIndex = 0;
            tabThongTinCongBo.Size = new Size(1890, 729);
            tabThongTinCongBo.TabIndex = 4;
            // 
            // tabThongTinChung
            // 
            tabThongTinChung.Controls.Add(panelRowTitle);
            tabThongTinChung.Location = new Point(4, 29);
            tabThongTinChung.Name = "tabThongTinChung";
            tabThongTinChung.Padding = new Padding(3);
            tabThongTinChung.Size = new Size(1882, 696);
            tabThongTinChung.TabIndex = 0;
            tabThongTinChung.Text = "Thông tin công bố ";
            tabThongTinChung.UseVisualStyleBackColor = true;
            // 
            // panelRowTitle
            // 
            panelRowTitle.BackColor = Color.Transparent;
            panelRowTitle.Controls.Add(numGio);
            panelRowTitle.Controls.Add(numNam);
            panelRowTitle.Controls.Add(lblGio);
            panelRowTitle.Controls.Add(dtNgayXB);
            panelRowTitle.Controls.Add(cbNgonNgu);
            panelRowTitle.Controls.Add(txtTuKhoa);
            panelRowTitle.Controls.Add(lblNgayXB);
            panelRowTitle.Controls.Add(lblNgonNgu);
            panelRowTitle.Controls.Add(lblTukhoa);
            panelRowTitle.Controls.Add(lblNam);
            panelRowTitle.Controls.Add(txtLinhVuc);
            panelRowTitle.Controls.Add(lblLinhvuc);
            panelRowTitle.Controls.Add(cbLoai);
            panelRowTitle.Controls.Add(lblLoai);
            panelRowTitle.Controls.Add(txtTieuDe);
            panelRowTitle.Controls.Add(lblTieuDe);
            panelRowTitle.Dock = DockStyle.Fill;
            panelRowTitle.Location = new Point(3, 3);
            panelRowTitle.Name = "panelRowTitle";
            panelRowTitle.Padding = new Padding(0, 5, 0, 5);
            panelRowTitle.Size = new Size(1876, 690);
            panelRowTitle.TabIndex = 1;
            panelRowTitle.Paint += panelRowTitle_Paint;
            // 
            // numGio
            // 
            numGio.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numGio.Location = new Point(219, 644);
            numGio.Name = "numGio";
            numGio.Size = new Size(150, 38);
            numGio.TabIndex = 17;
            // 
            // numNam
            // 
            numNam.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numNam.Location = new Point(219, 294);
            numNam.Maximum = new decimal(new int[] { 4000, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(170, 38);
            numNam.TabIndex = 16;
            // 
            // lblGio
            // 
            lblGio.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblGio.Location = new Point(35, 630);
            lblGio.Name = "lblGio";
            lblGio.Size = new Size(114, 60);
            lblGio.TabIndex = 15;
            lblGio.Text = "Giờ";
            lblGio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtNgayXB
            // 
            dtNgayXB.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtNgayXB.Location = new Point(219, 570);
            dtNgayXB.Name = "dtNgayXB";
            dtNgayXB.Size = new Size(324, 38);
            dtNgayXB.TabIndex = 13;
            // 
            // cbNgonNgu
            // 
            cbNgonNgu.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbNgonNgu.FormattingEnabled = true;
            cbNgonNgu.Location = new Point(219, 481);
            cbNgonNgu.Name = "cbNgonNgu";
            cbNgonNgu.Size = new Size(271, 39);
            cbNgonNgu.TabIndex = 12;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTuKhoa.Location = new Point(219, 377);
            txtTuKhoa.Margin = new Padding(0);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.Size = new Size(588, 38);
            txtTuKhoa.TabIndex = 11;
            // 
            // lblNgayXB
            // 
            lblNgayXB.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblNgayXB.Location = new Point(14, 547);
            lblNgayXB.Name = "lblNgayXB";
            lblNgayXB.Size = new Size(166, 60);
            lblNgayXB.TabIndex = 10;
            lblNgayXB.Text = "Ngày XB";
            lblNgayXB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNgonNgu
            // 
            lblNgonNgu.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblNgonNgu.Location = new Point(11, 458);
            lblNgonNgu.Name = "lblNgonNgu";
            lblNgonNgu.Size = new Size(190, 56);
            lblNgonNgu.TabIndex = 9;
            lblNgonNgu.Text = "Ngôn ngữ";
            lblNgonNgu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTukhoa
            // 
            lblTukhoa.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblTukhoa.Location = new Point(14, 363);
            lblTukhoa.Name = "lblTukhoa";
            lblTukhoa.Size = new Size(187, 58);
            lblTukhoa.TabIndex = 8;
            lblTukhoa.Text = "Từ khóa";
            lblTukhoa.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNam
            // 
            lblNam.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblNam.Location = new Point(35, 278);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(142, 58);
            lblNam.TabIndex = 7;
            lblNam.Text = "Năm";
            lblNam.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtLinhVuc
            // 
            txtLinhVuc.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLinhVuc.Location = new Point(219, 201);
            txtLinhVuc.Margin = new Padding(0);
            txtLinhVuc.Name = "txtLinhVuc";
            txtLinhVuc.Size = new Size(745, 38);
            txtLinhVuc.TabIndex = 5;
            // 
            // lblLinhvuc
            // 
            lblLinhvuc.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblLinhvuc.Location = new Point(35, 188);
            lblLinhvuc.Name = "lblLinhvuc";
            lblLinhvuc.Size = new Size(156, 51);
            lblLinhvuc.TabIndex = 4;
            lblLinhvuc.Text = "Lĩnh vực";
            lblLinhvuc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cbLoai
            // 
            cbLoai.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbLoai.FormattingEnabled = true;
            cbLoai.Location = new Point(219, 122);
            cbLoai.Name = "cbLoai";
            cbLoai.Size = new Size(488, 39);
            cbLoai.TabIndex = 3;
            // 
            // lblLoai
            // 
            lblLoai.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblLoai.Location = new Point(35, 100);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(127, 54);
            lblLoai.TabIndex = 2;
            lblLoai.Text = "Loại";
            lblLoai.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTieuDe
            // 
            txtTieuDe.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTieuDe.Location = new Point(219, 40);
            txtTieuDe.Margin = new Padding(0);
            txtTieuDe.Name = "txtTieuDe";
            txtTieuDe.Size = new Size(1337, 38);
            txtTieuDe.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            lblTieuDe.Location = new Point(35, 23);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(156, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Tiêu đề";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            lblTieuDe.Click += lblTieuDe_Click;
            // 
            // tabTacGia
            // 
            tabTacGia.Controls.Add(panel6);
            tabTacGia.Controls.Add(panel4);
            tabTacGia.Controls.Add(panel5);
            tabTacGia.Location = new Point(4, 29);
            tabTacGia.Name = "tabTacGia";
            tabTacGia.Padding = new Padding(3);
            tabTacGia.Size = new Size(1882, 696);
            tabTacGia.TabIndex = 1;
            tabTacGia.Text = "Tác giả";
            tabTacGia.UseVisualStyleBackColor = true;
            // 
            // panel6
            // 
            panel6.Controls.Add(btnXoaTacGia);
            panel6.Controls.Add(btnThemTacGia);
            panel6.Controls.Add(numTyLe);
            panel6.Controls.Add(txtVaiTro);
            panel6.Controls.Add(cbGiangVien);
            panel6.Controls.Add(label3);
            panel6.Controls.Add(label2);
            panel6.Controls.Add(label1);
            panel6.Dock = DockStyle.Left;
            panel6.Location = new Point(3, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(1049, 589);
            panel6.TabIndex = 11;
            // 
            // btnXoaTacGia
            // 
            btnXoaTacGia.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXoaTacGia.Location = new Point(665, 412);
            btnXoaTacGia.Name = "btnXoaTacGia";
            btnXoaTacGia.Size = new Size(229, 88);
            btnXoaTacGia.TabIndex = 15;
            btnXoaTacGia.Text = "Xóa tác giả";
            btnXoaTacGia.UseVisualStyleBackColor = true;
            btnXoaTacGia.Click += btnXoaTacGia_Click;
            // 
            // btnThemTacGia
            // 
            btnThemTacGia.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThemTacGia.Location = new Point(279, 412);
            btnThemTacGia.Name = "btnThemTacGia";
            btnThemTacGia.Size = new Size(229, 88);
            btnThemTacGia.TabIndex = 14;
            btnThemTacGia.Text = "Thêm tác giả";
            btnThemTacGia.UseVisualStyleBackColor = true;
            btnThemTacGia.Click += btnThemTacGia_Click;
            // 
            // numTyLe
            // 
            numTyLe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numTyLe.Location = new Point(470, 234);
            numTyLe.Name = "numTyLe";
            numTyLe.Size = new Size(435, 51);
            numTyLe.TabIndex = 13;
            // 
            // txtVaiTro
            // 
            txtVaiTro.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVaiTro.Location = new Point(470, 127);
            txtVaiTro.Name = "txtVaiTro";
            txtVaiTro.Size = new Size(435, 51);
            txtVaiTro.TabIndex = 12;
            // 
            // cbGiangVien
            // 
            cbGiangVien.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGiangVien.FormattingEnabled = true;
            cbGiangVien.Location = new Point(470, 30);
            cbGiangVien.Name = "cbGiangVien";
            cbGiangVien.Size = new Size(435, 53);
            cbGiangVien.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 19.8000011F);
            label3.Location = new Point(131, 239);
            label3.Name = "label3";
            label3.Size = new Size(246, 46);
            label3.TabIndex = 10;
            label3.Text = "Tỷ lệ đóng góp";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F);
            label2.Location = new Point(131, 132);
            label2.Name = "label2";
            label2.Size = new Size(117, 46);
            label2.TabIndex = 9;
            label2.Text = "Vai trò";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F);
            label1.Location = new Point(131, 30);
            label1.Name = "label1";
            label1.Size = new Size(177, 46);
            label1.TabIndex = 8;
            label1.Text = "Giảng viên";
            // 
            // panel4
            // 
            panel4.Controls.Add(label5);
            panel4.Controls.Add(lblTongTyLe);
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(3, 592);
            panel4.Name = "panel4";
            panel4.Size = new Size(1049, 101);
            panel4.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F);
            label5.Location = new Point(564, 29);
            label5.Name = "label5";
            label5.Size = new Size(43, 41);
            label5.TabIndex = 5;
            label5.Text = "%";
            // 
            // lblTongTyLe
            // 
            lblTongTyLe.AutoSize = true;
            lblTongTyLe.Font = new Font("Segoe UI", 18F);
            lblTongTyLe.Location = new Point(449, 29);
            lblTongTyLe.Name = "lblTongTyLe";
            lblTongTyLe.Size = new Size(97, 41);
            lblTongTyLe.TabIndex = 4;
            lblTongTyLe.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F);
            label4.Location = new Point(162, 29);
            label4.Name = "label4";
            label4.Size = new Size(268, 41);
            label4.TabIndex = 3;
            label4.Text = "Tổng % đóng góp:";
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvTacGia);
            panel5.Dock = DockStyle.Right;
            panel5.Location = new Point(1052, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(827, 690);
            panel5.TabIndex = 10;
            // 
            // dgvTacGia
            // 
            dgvTacGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTacGia.Columns.AddRange(new DataGridViewColumn[] { colHoTen, colDonViCongTac, colHocHam, colHocVi, colVaiTro, colTyLeDongGop });
            dgvTacGia.Dock = DockStyle.Fill;
            dgvTacGia.Location = new Point(0, 0);
            dgvTacGia.Name = "dgvTacGia";
            dgvTacGia.RowHeadersWidth = 51;
            dgvTacGia.Size = new Size(827, 690);
            dgvTacGia.TabIndex = 8;
            dgvTacGia.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ tên";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            colHoTen.Width = 125;
            // 
            // colDonViCongTac
            // 
            colDonViCongTac.DataPropertyName = "DonViCongTac";
            colDonViCongTac.HeaderText = "Đơn vị công tác";
            colDonViCongTac.MinimumWidth = 6;
            colDonViCongTac.Name = "colDonViCongTac";
            colDonViCongTac.ReadOnly = true;
            colDonViCongTac.Width = 125;
            // 
            // colHocHam
            // 
            colHocHam.DataPropertyName = "HocHam";
            colHocHam.HeaderText = "Học hàm";
            colHocHam.MinimumWidth = 6;
            colHocHam.Name = "colHocHam";
            colHocHam.ReadOnly = true;
            colHocHam.Width = 125;
            // 
            // colHocVi
            // 
            colHocVi.DataPropertyName = "HocVi";
            colHocVi.HeaderText = "Học vị";
            colHocVi.MinimumWidth = 6;
            colHocVi.Name = "colHocVi";
            colHocVi.ReadOnly = true;
            colHocVi.Width = 125;
            // 
            // colVaiTro
            // 
            colVaiTro.DataPropertyName = "VaiTro";
            colVaiTro.HeaderText = "Vai trò";
            colVaiTro.MinimumWidth = 6;
            colVaiTro.Name = "colVaiTro";
            colVaiTro.ReadOnly = true;
            colVaiTro.Width = 125;
            // 
            // colTyLeDongGop
            // 
            colTyLeDongGop.DataPropertyName = "TyLeDongGop";
            colTyLeDongGop.HeaderText = "Tỷ lệ đóng góp ";
            colTyLeDongGop.MinimumWidth = 6;
            colTyLeDongGop.Name = "colTyLeDongGop";
            colTyLeDongGop.ReadOnly = true;
            colTyLeDongGop.Width = 125;
            // 
            // tabTapChiHoiNghi
            // 
            tabTapChiHoiNghi.Controls.Add(grpTapChi);
            tabTapChiHoiNghi.Location = new Point(4, 29);
            tabTapChiHoiNghi.Name = "tabTapChiHoiNghi";
            tabTapChiHoiNghi.Size = new Size(1882, 696);
            tabTapChiHoiNghi.TabIndex = 2;
            tabTapChiHoiNghi.Text = "Tạp chí / Hội nghị";
            tabTapChiHoiNghi.UseVisualStyleBackColor = true;
            // 
            // grpTapChi
            // 
            grpTapChi.Controls.Add(grpHoiNghi);
            grpTapChi.Controls.Add(txtDOI_TapChi);
            grpTapChi.Controls.Add(label9);
            grpTapChi.Controls.Add(cbXepHang);
            grpTapChi.Controls.Add(label8);
            grpTapChi.Controls.Add(txtISSN);
            grpTapChi.Controls.Add(label7);
            grpTapChi.Controls.Add(txtTenTapChi);
            grpTapChi.Controls.Add(label6);
            grpTapChi.Location = new Point(184, 46);
            grpTapChi.Name = "grpTapChi";
            grpTapChi.Size = new Size(887, 576);
            grpTapChi.TabIndex = 0;
            grpTapChi.TabStop = false;
            grpTapChi.Visible = false;
            // 
            // grpHoiNghi
            // 
            grpHoiNghi.Controls.Add(txtDOI_HoiNghi);
            grpHoiNghi.Controls.Add(txtISBN);
            grpHoiNghi.Controls.Add(txtNhaXB);
            grpHoiNghi.Controls.Add(txtDiaDiem);
            grpHoiNghi.Controls.Add(dtpThoiGianHN);
            grpHoiNghi.Controls.Add(txtTenHoiNghi);
            grpHoiNghi.Controls.Add(label15);
            grpHoiNghi.Controls.Add(label14);
            grpHoiNghi.Controls.Add(label13);
            grpHoiNghi.Controls.Add(label12);
            grpHoiNghi.Controls.Add(label11);
            grpHoiNghi.Controls.Add(label10);
            grpHoiNghi.Location = new Point(0, 20);
            grpHoiNghi.Name = "grpHoiNghi";
            grpHoiNghi.Size = new Size(886, 550);
            grpHoiNghi.TabIndex = 8;
            grpHoiNghi.TabStop = false;
            grpHoiNghi.Visible = false;
            // 
            // txtDOI_HoiNghi
            // 
            txtDOI_HoiNghi.Font = new Font("Segoe UI", 18F);
            txtDOI_HoiNghi.Location = new Point(430, 390);
            txtDOI_HoiNghi.Name = "txtDOI_HoiNghi";
            txtDOI_HoiNghi.Size = new Size(371, 47);
            txtDOI_HoiNghi.TabIndex = 11;
            // 
            // txtISBN
            // 
            txtISBN.Font = new Font("Segoe UI", 18F);
            txtISBN.Location = new Point(430, 319);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(371, 47);
            txtISBN.TabIndex = 10;
            // 
            // txtNhaXB
            // 
            txtNhaXB.Font = new Font("Segoe UI", 18F);
            txtNhaXB.Location = new Point(430, 248);
            txtNhaXB.Name = "txtNhaXB";
            txtNhaXB.Size = new Size(371, 47);
            txtNhaXB.TabIndex = 9;
            // 
            // txtDiaDiem
            // 
            txtDiaDiem.Font = new Font("Segoe UI", 18F);
            txtDiaDiem.Location = new Point(430, 176);
            txtDiaDiem.Name = "txtDiaDiem";
            txtDiaDiem.Size = new Size(371, 47);
            txtDiaDiem.TabIndex = 8;
            // 
            // dtpThoiGianHN
            // 
            dtpThoiGianHN.Font = new Font("Segoe UI", 18F);
            dtpThoiGianHN.Location = new Point(430, 99);
            dtpThoiGianHN.Name = "dtpThoiGianHN";
            dtpThoiGianHN.Size = new Size(371, 47);
            dtpThoiGianHN.TabIndex = 7;
            // 
            // txtTenHoiNghi
            // 
            txtTenHoiNghi.Font = new Font("Segoe UI", 18F);
            txtTenHoiNghi.Location = new Point(430, 32);
            txtTenHoiNghi.Name = "txtTenHoiNghi";
            txtTenHoiNghi.Size = new Size(371, 47);
            txtTenHoiNghi.TabIndex = 6;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 18F);
            label15.Location = new Point(36, 390);
            label15.Name = "label15";
            label15.Size = new Size(70, 41);
            label15.TabIndex = 5;
            label15.Text = "DOI";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 18F);
            label14.Location = new Point(36, 319);
            label14.Name = "label14";
            label14.Size = new Size(81, 41);
            label14.TabIndex = 4;
            label14.Text = "ISBN";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 18F);
            label13.Location = new Point(36, 248);
            label13.Name = "label13";
            label13.Size = new Size(194, 41);
            label13.TabIndex = 3;
            label13.Text = "Nhà xuất bản";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 18F);
            label12.Location = new Point(36, 176);
            label12.Name = "label12";
            label12.Size = new Size(136, 41);
            label12.TabIndex = 2;
            label12.Text = "Địa điểm";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F);
            label11.Location = new Point(29, 99);
            label11.Name = "label11";
            label11.Size = new Size(248, 41);
            label11.TabIndex = 1;
            label11.Text = "Thời gian tổ chức";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F);
            label10.Location = new Point(29, 28);
            label10.Name = "label10";
            label10.Size = new Size(181, 41);
            label10.TabIndex = 0;
            label10.Text = "Tên hội nghị";
            // 
            // txtDOI_TapChi
            // 
            txtDOI_TapChi.Font = new Font("Segoe UI", 19.8000011F);
            txtDOI_TapChi.Location = new Point(338, 358);
            txtDOI_TapChi.Name = "txtDOI_TapChi";
            txtDOI_TapChi.Size = new Size(435, 51);
            txtDOI_TapChi.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 19.8000011F);
            label9.Location = new Point(78, 270);
            label9.Name = "label9";
            label9.Size = new Size(79, 46);
            label9.TabIndex = 6;
            label9.Text = "DOI";
            // 
            // cbXepHang
            // 
            cbXepHang.Font = new Font("Segoe UI", 19.8000011F);
            cbXepHang.FormattingEnabled = true;
            cbXepHang.Location = new Point(338, 267);
            cbXepHang.Name = "cbXepHang";
            cbXepHang.Size = new Size(435, 53);
            cbXepHang.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 19.8000011F);
            label8.Location = new Point(78, 358);
            label8.Name = "label8";
            label8.Size = new Size(162, 46);
            label8.TabIndex = 4;
            label8.Text = "Xếp hạng";
            // 
            // txtISSN
            // 
            txtISSN.Font = new Font("Segoe UI", 19.8000011F);
            txtISSN.Location = new Point(338, 156);
            txtISSN.Name = "txtISSN";
            txtISSN.Size = new Size(435, 51);
            txtISSN.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 19.8000011F);
            label7.Location = new Point(78, 156);
            label7.Name = "label7";
            label7.Size = new Size(90, 46);
            label7.TabIndex = 2;
            label7.Text = "ISSN";
            // 
            // txtTenTapChi
            // 
            txtTenTapChi.Font = new Font("Segoe UI", 19.8000011F);
            txtTenTapChi.Location = new Point(338, 54);
            txtTenTapChi.Name = "txtTenTapChi";
            txtTenTapChi.Size = new Size(435, 51);
            txtTenTapChi.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 19.8000011F);
            label6.Location = new Point(68, 54);
            label6.Name = "label6";
            label6.Size = new Size(182, 46);
            label6.TabIndex = 0;
            label6.Text = "Tên tạp chí";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnXoa);
            panel3.Controls.Add(btnSua);
            panel3.Controls.Add(btnThem);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(15, 744);
            panel3.Name = "panel3";
            panel3.Size = new Size(1890, 39);
            panel3.TabIndex = 2;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1081, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 27);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "🗑 Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(981, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 27);
            btnSua.TabIndex = 1;
            btnSua.Text = "✎ Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(881, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 27);
            btnThem.TabIndex = 0;
            btnThem.Text = "+ Thêm ";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // FrmCongBoKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1920, 1200);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCongBoKhoaHoc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCongBoKhoaHoc";
            WindowState = FormWindowState.Maximized;
            Load += FrmCongBoKhoaHoc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCongBo).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            tabThongTinCongBo.ResumeLayout(false);
            tabThongTinChung.ResumeLayout(false);
            panelRowTitle.ResumeLayout(false);
            panelRowTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            tabTacGia.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTyLe).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).EndInit();
            tabTapChiHoiNghi.ResumeLayout(false);
            grpTapChi.ResumeLayout(false);
            grpTapChi.PerformLayout();
            grpHoiNghi.ResumeLayout(false);
            grpHoiNghi.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCongBo;
        private Panel panel1;
        private Button btnBack;
        private Label lblTitle;
        private Panel panel2;
        private Panel pnlContent;
        private Panel panelRowTitle;
        private Panel panel3;
        private Label lblTieuDe;
        private TextBox txtTieuDe;
        private TextBox txtLinhVuc;
        private Label lblLinhvuc;
        private ComboBox cbLoai;
        private Label lblLoai;
        private Label lblNgayXB;
        private Label lblNgonNgu;
        private Label lblTukhoa;
        private Label lblNam;
        private TextBox txtTuKhoa;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DateTimePicker dtNgayXB;
        private ComboBox cbNgonNgu;
        private NumericUpDown numGio;
        private NumericUpDown numNam;
        private Label lblGio;
        private DataGridViewTextBoxColumn colMaCBKH;
        private DataGridViewTextBoxColumn colTieuDe;
        private DataGridViewTextBoxColumn colLoaiHinh;
        private DataGridViewTextBoxColumn colLinhVuc;
        private DataGridViewTextBoxColumn colNam;
        private DataGridViewTextBoxColumn colTuKhoa;
        private DataGridViewTextBoxColumn colNgonNgu;
        private DataGridViewTextBoxColumn colNgayXB;
        private DataGridViewTextBoxColumn colGioKH;
        private TabControl tabThongTinCongBo;
        private TabPage tabThongTinChung;
        private TabPage tabTacGia;
        private TabPage tabTapChiHoiNghi;
        private DataGridView dgvTacGia;
        private Panel panel5;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colDonViCongTac;
        private DataGridViewTextBoxColumn colHocHam;
        private DataGridViewTextBoxColumn colHocVi;
        private DataGridViewTextBoxColumn colVaiTro;
        private DataGridViewTextBoxColumn colTyLeDongGop;
        private GroupBox grpTapChi;
        private GroupBox grpHoiNghi;
        private TextBox txtDOI_TapChi;
        private Label label9;
        private ComboBox cbXepHang;
        private Label label8;
        private TextBox txtISSN;
        private Label label7;
        private TextBox txtTenTapChi;
        private Label label6;
        private Label label11;
        private Label label10;
        private TextBox txtDOI_HoiNghi;
        private TextBox txtISBN;
        private TextBox txtNhaXB;
        private TextBox txtDiaDiem;
        private DateTimePicker dtpThoiGianHN;
        private TextBox txtTenHoiNghi;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Panel panel6;
        private Button btnXoaTacGia;
        private Button btnThemTacGia;
        private NumericUpDown numTyLe;
        private TextBox txtVaiTro;
        private ComboBox cbGiangVien;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel4;
        private Label label5;
        private Label lblTongTyLe;
        private Label label4;
    }
}