namespace LoginRegisterWinform
{
    partial class FrmGiangVien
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
            pnlInput = new Panel();
            panel3 = new Panel();
            dgvGiangVien = new DataGridView();
            colMaCB = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colQueQuan = new DataGridViewTextBoxColumn();
            colDanToc = new DataGridViewTextBoxColumn();
            colTonGiao = new DataGridViewTextBoxColumn();
            colSDT = new DataGridViewTextBoxColumn();
            colTrinhDoCM = new DataGridViewTextBoxColumn();
            colLLCT = new DataGridViewTextBoxColumn();
            colDonVi = new DataGridViewTextBoxColumn();
            colChucVu = new DataGridViewTextBoxColumn();
            colCapBac = new DataGridViewTextBoxColumn();
            colHeSoLuong = new DataGridViewTextBoxColumn();
            colChucDanh = new DataGridViewTextBoxColumn();
            colHocHam = new DataGridViewTextBoxColumn();
            colHocVi = new DataGridViewTextBoxColumn();
            colLinhVuc = new DataGridViewTextBoxColumn();
            colNamDayGioi = new DataGridViewTextBoxColumn();
            pnlTop = new Panel();
            label1 = new Label();
            pnlBottom = new Panel();
            btnBackHome = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            pnlInput.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiangVien).BeginInit();
            pnlTop.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlInput
            // 
            pnlInput.Controls.Add(panel3);
            pnlInput.Controls.Add(pnlTop);
            pnlInput.Dock = DockStyle.Fill;
            pnlInput.Location = new Point(0, 0);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(1853, 684);
            pnlInput.TabIndex = 1;
            pnlInput.Paint += panel1_Paint;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvGiangVien);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 295);
            panel3.Name = "panel3";
            panel3.Size = new Size(1853, 389);
            panel3.TabIndex = 1;
            // 
            // dgvGiangVien
            // 
            dgvGiangVien.AllowUserToDeleteRows = false;
            dgvGiangVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiangVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiangVien.Columns.AddRange(new DataGridViewColumn[] { colMaCB, colHoTen, colGioiTinh, colNgaySinh, colQueQuan, colDanToc, colTonGiao, colSDT, colTrinhDoCM, colLLCT, colDonVi, colChucVu, colCapBac, colHeSoLuong, colChucDanh, colHocHam, colHocVi, colLinhVuc, colNamDayGioi });
            dgvGiangVien.Dock = DockStyle.Fill;
            dgvGiangVien.Location = new Point(0, 0);
            dgvGiangVien.MultiSelect = false;
            dgvGiangVien.Name = "dgvGiangVien";
            dgvGiangVien.RowHeadersWidth = 51;
            dgvGiangVien.Size = new Size(1853, 389);
            dgvGiangVien.TabIndex = 1;
            dgvGiangVien.CellClick += dgvGiangVien_CellClick;
            dgvGiangVien.DataError += dgvGiangVien_DataError;
            dgvGiangVien.RowValidated += dgvGiangVien_RowValidated;
            dgvGiangVien.KeyDown += dgvGiangVien_KeyDown;
            // 
            // colMaCB
            // 
            colMaCB.DataPropertyName = "MaCB";
            colMaCB.HeaderText = "Mã CB";
            colMaCB.MinimumWidth = 6;
            colMaCB.Name = "colMaCB";
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ tên giảng viên";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            // 
            // colGioiTinh
            // 
            colGioiTinh.DataPropertyName = "GioiTinh";
            colGioiTinh.HeaderText = "Giới tính";
            colGioiTinh.MinimumWidth = 6;
            colGioiTinh.Name = "colGioiTinh";
            // 
            // colNgaySinh
            // 
            colNgaySinh.DataPropertyName = "NgaySinh";
            colNgaySinh.HeaderText = "Ngày sinh";
            colNgaySinh.MinimumWidth = 6;
            colNgaySinh.Name = "colNgaySinh";
            // 
            // colQueQuan
            // 
            colQueQuan.DataPropertyName = "QueQuan";
            colQueQuan.HeaderText = "Quê Quán";
            colQueQuan.MinimumWidth = 6;
            colQueQuan.Name = "colQueQuan";
            // 
            // colDanToc
            // 
            colDanToc.DataPropertyName = "DanToc";
            colDanToc.HeaderText = "Dân tộc";
            colDanToc.MinimumWidth = 6;
            colDanToc.Name = "colDanToc";
            // 
            // colTonGiao
            // 
            colTonGiao.DataPropertyName = "TonGiao";
            colTonGiao.HeaderText = "Tôn giáo";
            colTonGiao.MinimumWidth = 6;
            colTonGiao.Name = "colTonGiao";
            // 
            // colSDT
            // 
            colSDT.DataPropertyName = "SDT";
            colSDT.HeaderText = "Số điện thoại";
            colSDT.MinimumWidth = 6;
            colSDT.Name = "colSDT";
            // 
            // colTrinhDoCM
            // 
            colTrinhDoCM.DataPropertyName = "TrinhDoChuyenMon";
            colTrinhDoCM.HeaderText = "Trình độ chuyên môn";
            colTrinhDoCM.MinimumWidth = 6;
            colTrinhDoCM.Name = "colTrinhDoCM";
            // 
            // colLLCT
            // 
            colLLCT.DataPropertyName = "TrinhDoLLCT";
            colLLCT.HeaderText = "Trình độ LLCT";
            colLLCT.MinimumWidth = 6;
            colLLCT.Name = "colLLCT";
            // 
            // colDonVi
            // 
            colDonVi.DataPropertyName = "DonViCongTac";
            colDonVi.HeaderText = "Đơn vị công tác";
            colDonVi.MinimumWidth = 6;
            colDonVi.Name = "colDonVi";
            // 
            // colChucVu
            // 
            colChucVu.DataPropertyName = "ChucVu";
            colChucVu.HeaderText = "Chức vụ";
            colChucVu.MinimumWidth = 6;
            colChucVu.Name = "colChucVu";
            // 
            // colCapBac
            // 
            colCapBac.DataPropertyName = "CapBac";
            colCapBac.HeaderText = "Cấp bậc";
            colCapBac.MinimumWidth = 6;
            colCapBac.Name = "colCapBac";
            // 
            // colHeSoLuong
            // 
            colHeSoLuong.DataPropertyName = "HeSoLuong";
            colHeSoLuong.HeaderText = "Hệ số lương";
            colHeSoLuong.MinimumWidth = 6;
            colHeSoLuong.Name = "colHeSoLuong";
            // 
            // colChucDanh
            // 
            colChucDanh.DataPropertyName = "ChucDanh";
            colChucDanh.HeaderText = "Chức danh";
            colChucDanh.MinimumWidth = 6;
            colChucDanh.Name = "colChucDanh";
            // 
            // colHocHam
            // 
            colHocHam.DataPropertyName = "HocHam";
            colHocHam.HeaderText = "Học hàm";
            colHocHam.MinimumWidth = 6;
            colHocHam.Name = "colHocHam";
            // 
            // colHocVi
            // 
            colHocVi.DataPropertyName = "HocVi";
            colHocVi.HeaderText = "Học vị";
            colHocVi.MinimumWidth = 6;
            colHocVi.Name = "colHocVi";
            // 
            // colLinhVuc
            // 
            colLinhVuc.DataPropertyName = "LinhVucChuyenMon";
            colLinhVuc.HeaderText = "Lĩnh vực chuyên môn";
            colLinhVuc.MinimumWidth = 6;
            colLinhVuc.Name = "colLinhVuc";
            // 
            // colNamDayGioi
            // 
            colNamDayGioi.DataPropertyName = "NamGanNhatDayGioi";
            colNamDayGioi.HeaderText = "Năm gần nhất dạy giỏi";
            colNamDayGioi.MinimumWidth = 6;
            colNamDayGioi.Name = "colNamDayGioi";
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnBackHome);
            pnlTop.Controls.Add(label1);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1853, 295);
            pnlTop.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(921, 9);
            label1.Name = "label1";
            label1.Size = new Size(772, 50);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ THÔNG TIN CÁN BỘ GIẢNG VIÊN";
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnXoa);
            pnlBottom.Controls.Add(btnSua);
            pnlBottom.Controls.Add(btnThem);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 607);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1853, 77);
            pnlBottom.TabIndex = 2;
            pnlBottom.Paint += panel2_Paint;
            // 
            // btnBackHome
            // 
            btnBackHome.BackColor = Color.LightGreen;
            btnBackHome.FlatStyle = FlatStyle.Flat;
            btnBackHome.Location = new Point(29, 28);
            btnBackHome.Name = "btnBackHome";
            btnBackHome.Size = new Size(105, 30);
            btnBackHome.TabIndex = 4;
            btnBackHome.Text = "⬅ Trang chủ";
            btnBackHome.UseVisualStyleBackColor = false;
            btnBackHome.Click += button1_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1322, 15);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 30);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(1241, 15);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 30);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += button2_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(1160, 15);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 30);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // FrmGiangVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1853, 684);
            Controls.Add(pnlBottom);
            Controls.Add(pnlInput);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmGiangVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmGiangVien";
            WindowState = FormWindowState.Maximized;
            FormClosing += FrmGiangVien_FormClosing;
            Load += FrmGiangVien_Load;
            pnlInput.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGiangVien).EndInit();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlInput;
        private Panel pnlBottom;
        private Button btnSua;
        private Button btnThem;
        private Button btnXoa;
        private Panel pnlTop;
        private Panel panel3;
        private DataGridView dgvGiangVien;
        private DataGridViewTextBoxColumn colMaCB;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colQueQuan;
        private DataGridViewTextBoxColumn colDanToc;
        private DataGridViewTextBoxColumn colTonGiao;
        private DataGridViewTextBoxColumn colSDT;
        private DataGridViewTextBoxColumn colTrinhDoCM;
        private DataGridViewTextBoxColumn colLLCT;
        private DataGridViewTextBoxColumn colDonVi;
        private DataGridViewTextBoxColumn colChucVu;
        private DataGridViewTextBoxColumn colCapBac;
        private DataGridViewTextBoxColumn colHeSoLuong;
        private DataGridViewTextBoxColumn colChucDanh;
        private DataGridViewTextBoxColumn colHocHam;
        private DataGridViewTextBoxColumn colHocVi;
        private DataGridViewTextBoxColumn colLinhVuc;
        private DataGridViewTextBoxColumn colNamDayGioi;
        private Button btnBackHome;
        private Label label1;
    }
}