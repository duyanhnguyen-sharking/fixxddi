namespace LoginRegisterWinform
{
    partial class FrmGiaHanNhiemVu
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
            pnlHeader = new Panel();
            label1 = new Label();
            pnlMain = new Panel();
            pnlRight = new Panel();
            grpLichSuGiaHan = new GroupBox();
            dgvLichSuGiaHan = new DataGridView();
            colLanGiaHan = new DataGridViewTextBoxColumn();
            colLyDo = new DataGridViewTextBoxColumn();
            colThoiGianGiaHan = new DataGridViewTextBoxColumn();
            label9 = new Label();
            grpThongTinGiaHan = new GroupBox();
            label8 = new Label();
            panel5 = new Panel();
            dtpGiaHan = new DateTimePicker();
            label7 = new Label();
            panel4 = new Panel();
            txtLyDo = new TextBox();
            label6 = new Label();
            panel3 = new Panel();
            txtLanGiaHan = new TextBox();
            label5 = new Label();
            panel2 = new Panel();
            txtNoiDung = new TextBox();
            label4 = new Label();
            panel1 = new Panel();
            txtMaNhiemVu = new TextBox();
            label3 = new Label();
            pnlLeft = new Panel();
            dgvNhiemVu = new DataGridView();
            label2 = new Label();
            pnlAction = new Panel();
            btnThoat = new Button();
            btnLamMoi = new Button();
            btnGiaHan = new Button();
            colMaNhiemVu = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlRight.SuspendLayout();
            grpLichSuGiaHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuGiaHan).BeginInit();
            grpThongTinGiaHan.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).BeginInit();
            pnlAction.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.RoyalBlue;
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1065, 78);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(220, 18);
            label1.Name = "label1";
            label1.Size = new Size(625, 38);
            label1.TabIndex = 0;
            label1.Text = "GIA HẠN NHIỆM VỤ NGHIÊN CỨU KHOA HỌC";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlRight);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Dock = DockStyle.Top;
            pnlMain.Location = new Point(0, 78);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(10);
            pnlMain.Size = new Size(1065, 496);
            pnlMain.TabIndex = 1;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(grpLichSuGiaHan);
            pnlRight.Controls.Add(grpThongTinGiaHan);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(520, 10);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(10);
            pnlRight.Size = new Size(535, 476);
            pnlRight.TabIndex = 1;
            // 
            // grpLichSuGiaHan
            // 
            grpLichSuGiaHan.Controls.Add(dgvLichSuGiaHan);
            grpLichSuGiaHan.Controls.Add(label9);
            grpLichSuGiaHan.Dock = DockStyle.Fill;
            grpLichSuGiaHan.Location = new Point(10, 319);
            grpLichSuGiaHan.Name = "grpLichSuGiaHan";
            grpLichSuGiaHan.Size = new Size(515, 147);
            grpLichSuGiaHan.TabIndex = 1;
            grpLichSuGiaHan.TabStop = false;
            // 
            // dgvLichSuGiaHan
            // 
            dgvLichSuGiaHan.AllowUserToAddRows = false;
            dgvLichSuGiaHan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSuGiaHan.BackgroundColor = Color.WhiteSmoke;
            dgvLichSuGiaHan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuGiaHan.Columns.AddRange(new DataGridViewColumn[] { colLanGiaHan, colLyDo, colThoiGianGiaHan });
            dgvLichSuGiaHan.Dock = DockStyle.Fill;
            dgvLichSuGiaHan.Location = new Point(3, 23);
            dgvLichSuGiaHan.Name = "dgvLichSuGiaHan";
            dgvLichSuGiaHan.ReadOnly = true;
            dgvLichSuGiaHan.RowHeadersWidth = 51;
            dgvLichSuGiaHan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSuGiaHan.Size = new Size(509, 121);
            dgvLichSuGiaHan.TabIndex = 1;
            // 
            // colLanGiaHan
            // 
            colLanGiaHan.HeaderText = "Lần gia hạn";
            colLanGiaHan.MinimumWidth = 6;
            colLanGiaHan.Name = "colLanGiaHan";
            colLanGiaHan.ReadOnly = true;
            // 
            // colLyDo
            // 
            colLyDo.HeaderText = "Lý do";
            colLyDo.MinimumWidth = 6;
            colLyDo.Name = "colLyDo";
            colLyDo.ReadOnly = true;
            // 
            // colThoiGianGiaHan
            // 
            colThoiGianGiaHan.HeaderText = "Thời gian gia hạn";
            colThoiGianGiaHan.MinimumWidth = 6;
            colThoiGianGiaHan.Name = "colThoiGianGiaHan";
            colThoiGianGiaHan.ReadOnly = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(188, 3);
            label9.Name = "label9";
            label9.Size = new Size(107, 20);
            label9.TabIndex = 0;
            label9.Text = "Lịch sử gia hạn";
            label9.Click += label9_Click;
            // 
            // grpThongTinGiaHan
            // 
            grpThongTinGiaHan.Controls.Add(label8);
            grpThongTinGiaHan.Controls.Add(panel5);
            grpThongTinGiaHan.Controls.Add(panel4);
            grpThongTinGiaHan.Controls.Add(panel3);
            grpThongTinGiaHan.Controls.Add(panel2);
            grpThongTinGiaHan.Controls.Add(panel1);
            grpThongTinGiaHan.Dock = DockStyle.Top;
            grpThongTinGiaHan.Location = new Point(10, 10);
            grpThongTinGiaHan.Name = "grpThongTinGiaHan";
            grpThongTinGiaHan.Size = new Size(515, 309);
            grpThongTinGiaHan.TabIndex = 0;
            grpThongTinGiaHan.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(188, 0);
            label8.Name = "label8";
            label8.Size = new Size(136, 20);
            label8.TabIndex = 5;
            label8.Text = "Thông tin nhiệm vụ";
            label8.Click += label8_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(dtpGiaHan);
            panel5.Controls.Add(label7);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 261);
            panel5.Name = "panel5";
            panel5.Size = new Size(509, 45);
            panel5.TabIndex = 4;
            // 
            // dtpGiaHan
            // 
            dtpGiaHan.Format = DateTimePickerFormat.Short;
            dtpGiaHan.Location = new Point(208, 10);
            dtpGiaHan.Name = "dtpGiaHan";
            dtpGiaHan.Size = new Size(220, 27);
            dtpGiaHan.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(3, 10);
            label7.Name = "label7";
            label7.Size = new Size(143, 23);
            label7.TabIndex = 4;
            label7.Text = "Thời gian gia hạn";
            // 
            // panel4
            // 
            panel4.Controls.Add(txtLyDo);
            panel4.Controls.Add(label6);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(3, 172);
            panel4.Name = "panel4";
            panel4.Size = new Size(509, 89);
            panel4.TabIndex = 3;
            // 
            // txtLyDo
            // 
            txtLyDo.Location = new Point(208, 17);
            txtLyDo.Multiline = true;
            txtLyDo.Name = "txtLyDo";
            txtLyDo.Size = new Size(220, 55);
            txtLyDo.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(3, 32);
            label6.Name = "label6";
            label6.Size = new Size(112, 23);
            label6.TabIndex = 3;
            label6.Text = "Lý do gia hạn";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtLanGiaHan);
            panel3.Controls.Add(label5);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(3, 130);
            panel3.Name = "panel3";
            panel3.Size = new Size(509, 42);
            panel3.TabIndex = 2;
            // 
            // txtLanGiaHan
            // 
            txtLanGiaHan.Location = new Point(208, 12);
            txtLanGiaHan.Name = "txtLanGiaHan";
            txtLanGiaHan.Size = new Size(220, 27);
            txtLanGiaHan.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(3, 12);
            label5.Name = "label5";
            label5.Size = new Size(99, 23);
            label5.TabIndex = 2;
            label5.Text = "Lần gia hạn";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtNoiDung);
            panel2.Controls.Add(label4);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 64);
            panel2.Name = "panel2";
            panel2.Size = new Size(509, 66);
            panel2.TabIndex = 1;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(208, 6);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(220, 53);
            txtNoiDung.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(3, 23);
            label4.Name = "label4";
            label4.Size = new Size(82, 23);
            label4.TabIndex = 1;
            label4.Text = "Nội dung";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtMaNhiemVu);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 23);
            panel1.Name = "panel1";
            panel1.Size = new Size(509, 41);
            panel1.TabIndex = 0;
            // 
            // txtMaNhiemVu
            // 
            txtMaNhiemVu.Location = new Point(208, 7);
            txtMaNhiemVu.Name = "txtMaNhiemVu";
            txtMaNhiemVu.Size = new Size(220, 27);
            txtMaNhiemVu.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(3, 7);
            label3.Name = "label3";
            label3.Size = new Size(110, 23);
            label3.TabIndex = 0;
            label3.Text = "Mã nhiệm vụ";
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(dgvNhiemVu);
            pnlLeft.Controls.Add(label2);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(10, 10);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(10);
            pnlLeft.Size = new Size(510, 476);
            pnlLeft.TabIndex = 0;
            // 
            // dgvNhiemVu
            // 
            dgvNhiemVu.AllowUserToAddRows = false;
            dgvNhiemVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhiemVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhiemVu.Columns.AddRange(new DataGridViewColumn[] { colMaNhiemVu });
            dgvNhiemVu.Dock = DockStyle.Bottom;
            dgvNhiemVu.Location = new Point(10, 79);
            dgvNhiemVu.Name = "dgvNhiemVu";
            dgvNhiemVu.ReadOnly = true;
            dgvNhiemVu.RowHeadersWidth = 51;
            dgvNhiemVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhiemVu.Size = new Size(490, 387);
            dgvNhiemVu.TabIndex = 1;
            dgvNhiemVu.CellClick += dgvNhiemVu_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(162, 32);
            label2.Name = "label2";
            label2.Size = new Size(163, 25);
            label2.TabIndex = 0;
            label2.Text = "Nhiệm vụ quá hạn";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlAction
            // 
            pnlAction.Controls.Add(btnThoat);
            pnlAction.Controls.Add(btnLamMoi);
            pnlAction.Controls.Add(btnGiaHan);
            pnlAction.Dock = DockStyle.Fill;
            pnlAction.Location = new Point(0, 574);
            pnlAction.Name = "pnlAction";
            pnlAction.Size = new Size(1065, 78);
            pnlAction.TabIndex = 2;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.Gray;
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThoat.ForeColor = SystemColors.Control;
            btnThoat.Location = new Point(643, 19);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(132, 47);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.SteelBlue;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = SystemColors.Control;
            btnLamMoi.Location = new Point(452, 19);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(132, 47);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnGiaHan
            // 
            btnGiaHan.BackColor = Color.Green;
            btnGiaHan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGiaHan.ForeColor = SystemColors.Control;
            btnGiaHan.Location = new Point(267, 19);
            btnGiaHan.Name = "btnGiaHan";
            btnGiaHan.Size = new Size(132, 47);
            btnGiaHan.TabIndex = 0;
            btnGiaHan.Text = "Gia hạn";
            btnGiaHan.UseVisualStyleBackColor = false;
            btnGiaHan.Click += btnGiaHan_Click;
            // 
            // colMaNhiemVu
            // 
            colMaNhiemVu.DataPropertyName = "MaNhiemVu";
            colMaNhiemVu.HeaderText = "Mã nhiệm vụ";
            colMaNhiemVu.MinimumWidth = 6;
            colMaNhiemVu.Name = "colMaNhiemVu";
            colMaNhiemVu.ReadOnly = true;
            // 
            // FrmGiaHanNhiemVu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1065, 652);
            Controls.Add(pnlAction);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Name = "FrmGiaHanNhiemVu";
            Text = "FrmGiaHanNhiemVu";
            Load += FrmGiaHanNhiemVu_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            grpLichSuGiaHan.ResumeLayout(false);
            grpLichSuGiaHan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuGiaHan).EndInit();
            grpThongTinGiaHan.ResumeLayout(false);
            grpThongTinGiaHan.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).EndInit();
            pnlAction.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Panel pnlMain;
        private Panel pnlLeft;
        private DataGridView dgvNhiemVu;
        private Label label2;
        private Panel pnlRight;
        private GroupBox grpThongTinGiaHan;
        private TextBox txtNoiDung;
        private TextBox txtLanGiaHan;
        private TextBox txtLyDo;
        private TextBox txtMaNhiemVu;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private DateTimePicker dtpGiaHan;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Panel panel1;
        private GroupBox grpLichSuGiaHan;
        private Label label8;
        private DataGridView dgvLichSuGiaHan;
        private Label label9;
        private DataGridViewTextBoxColumn colLanGiaHan;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colThoiGianGiaHan;
        private Panel pnlAction;
        private Button btnThoat;
        private Button btnLamMoi;
        private Button btnGiaHan;
        private DataGridViewTextBoxColumn colMaNhiemVu;
    }
}