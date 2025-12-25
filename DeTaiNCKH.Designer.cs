namespace LoginRegisterWinform
{
    partial class DeTaiNCKH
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
            panel1 = new Panel();
            pnlInfo = new Panel();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            pnlForm = new Panel();
            panel13 = new Panel();
            txtTongGio = new TextBox();
            label11 = new Label();
            panel12 = new Panel();
            txtSoQD = new TextBox();
            label10 = new Label();
            panel11 = new Panel();
            numThoiGian = new NumericUpDown();
            label9 = new Label();
            panel10 = new Panel();
            cbCapNhiemVu = new ComboBox();
            label8 = new Label();
            panel9 = new Panel();
            numNam = new NumericUpDown();
            label7 = new Label();
            panel8 = new Panel();
            numThang = new NumericUpDown();
            label6 = new Label();
            panel7 = new Panel();
            cbChuNhiem = new ComboBox();
            label5 = new Label();
            panel6 = new Panel();
            txtDonVi = new TextBox();
            label4 = new Label();
            panel5 = new Panel();
            txtTenDeTai = new TextBox();
            label3 = new Label();
            rowMaDT = new Panel();
            txtMaDT = new TextBox();
            label2 = new Label();
            pnlAction1 = new Panel();
            dgvDeTai = new DataGridView();
            pnlAction = new Panel();
            btnQuayLai = new Button();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            pnlHeader.SuspendLayout();
            panel1.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlForm.SuspendLayout();
            panel13.SuspendLayout();
            panel12.SuspendLayout();
            panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiGian).BeginInit();
            panel10.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            rowMaDT.SuspendLayout();
            pnlAction1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeTai).BeginInit();
            pnlAction.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 136, 229);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1920, 118);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(250, 31);
            label1.Name = "label1";
            label1.Size = new Size(572, 38);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ ĐỀ TÀI NGHIÊN CỨU KHOA HỌC";
            // 
            // panel1
            // 
            panel1.Controls.Add(pnlInfo);
            panel1.Controls.Add(pnlForm);
            panel1.Controls.Add(pnlAction1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 118);
            panel1.Name = "panel1";
            panel1.Size = new Size(1920, 1082);
            panel1.TabIndex = 1;
            // 
            // pnlInfo
            // 
            pnlInfo.BackColor = Color.White;
            pnlInfo.Controls.Add(label16);
            pnlInfo.Controls.Add(label15);
            pnlInfo.Controls.Add(label14);
            pnlInfo.Controls.Add(label13);
            pnlInfo.Controls.Add(label12);
            pnlInfo.Dock = DockStyle.Fill;
            pnlInfo.Location = new Point(1303, 0);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Padding = new Padding(10);
            pnlInfo.Size = new Size(617, 873);
            pnlInfo.TabIndex = 2;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label16.Location = new Point(23, 149);
            label16.Name = "label16";
            label16.Size = new Size(135, 28);
            label16.TabIndex = 4;
            label16.Text = "Tổng giờ ≥ 0";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label15.Location = new Point(23, 116);
            label15.Name = "label15";
            label15.Size = new Size(131, 28);
            label15.TabIndex = 3;
            label15.Text = "Năm ≥ 2000";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label14.Location = new Point(23, 84);
            label14.Name = "label14";
            label14.Size = new Size(140, 28);
            label14.TabIndex = 2;
            label14.Text = "Tháng: 1 – 12";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label13.Location = new Point(23, 52);
            label13.Name = "label13";
            label13.Size = new Size(288, 28);
            label13.TabIndex = 1;
            label13.Text = "Chủ nhiệm phải là giảng viên";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(13, 11);
            label12.Name = "label12";
            label12.Size = new Size(112, 31);
            label12.TabIndex = 0;
            label12.Text = "📌 Lưu ý";
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(panel13);
            pnlForm.Controls.Add(panel12);
            pnlForm.Controls.Add(panel11);
            pnlForm.Controls.Add(panel10);
            pnlForm.Controls.Add(panel9);
            pnlForm.Controls.Add(panel8);
            pnlForm.Controls.Add(panel7);
            pnlForm.Controls.Add(panel6);
            pnlForm.Controls.Add(panel5);
            pnlForm.Controls.Add(rowMaDT);
            pnlForm.Dock = DockStyle.Left;
            pnlForm.Location = new Point(0, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(11);
            pnlForm.Size = new Size(1303, 873);
            pnlForm.TabIndex = 1;
            // 
            // panel13
            // 
            panel13.Controls.Add(txtTongGio);
            panel13.Controls.Add(label11);
            panel13.Dock = DockStyle.Top;
            panel13.Location = new Point(11, 651);
            panel13.Name = "panel13";
            panel13.Size = new Size(1281, 71);
            panel13.TabIndex = 9;
            // 
            // txtTongGio
            // 
            txtTongGio.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTongGio.Location = new Point(292, 18);
            txtTongGio.Name = "txtTongGio";
            txtTongGio.Size = new Size(986, 38);
            txtTongGio.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(5, 18);
            label11.Name = "label11";
            label11.Size = new Size(281, 41);
            label11.TabIndex = 10;
            label11.Text = "Tổng giờ khoa học";
            // 
            // panel12
            // 
            panel12.Controls.Add(txtSoQD);
            panel12.Controls.Add(label10);
            panel12.Dock = DockStyle.Top;
            panel12.Location = new Point(11, 580);
            panel12.Name = "panel12";
            panel12.Size = new Size(1281, 71);
            panel12.TabIndex = 8;
            // 
            // txtSoQD
            // 
            txtSoQD.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoQD.Location = new Point(214, 14);
            txtSoQD.Name = "txtSoQD";
            txtSoQD.Size = new Size(1064, 38);
            txtSoQD.TabIndex = 10;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(8, 14);
            label10.Name = "label10";
            label10.Size = new Size(214, 41);
            label10.TabIndex = 9;
            label10.Text = "Số quyết định";
            // 
            // panel11
            // 
            panel11.Controls.Add(numThoiGian);
            panel11.Controls.Add(label9);
            panel11.Dock = DockStyle.Top;
            panel11.Location = new Point(11, 509);
            panel11.Name = "panel11";
            panel11.Size = new Size(1281, 71);
            panel11.TabIndex = 7;
            // 
            // numThoiGian
            // 
            numThoiGian.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numThoiGian.Location = new Point(278, 15);
            numThoiGian.Name = "numThoiGian";
            numThoiGian.Size = new Size(1000, 38);
            numThoiGian.TabIndex = 9;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(1, 12);
            label9.Name = "label9";
            label9.Size = new Size(271, 41);
            label9.TabIndex = 8;
            label9.Text = "Thời gian (Tháng)";
            // 
            // panel10
            // 
            panel10.Controls.Add(cbCapNhiemVu);
            panel10.Controls.Add(label8);
            panel10.Dock = DockStyle.Top;
            panel10.Location = new Point(11, 438);
            panel10.Name = "panel10";
            panel10.Size = new Size(1281, 71);
            panel10.TabIndex = 6;
            // 
            // cbCapNhiemVu
            // 
            cbCapNhiemVu.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCapNhiemVu.FormattingEnabled = true;
            cbCapNhiemVu.Location = new Point(220, 11);
            cbCapNhiemVu.Name = "cbCapNhiemVu";
            cbCapNhiemVu.Size = new Size(1058, 39);
            cbCapNhiemVu.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(8, 6);
            label8.Name = "label8";
            label8.Size = new Size(210, 41);
            label8.TabIndex = 7;
            label8.Text = "Cấp nhiệm vụ";
            // 
            // panel9
            // 
            panel9.Controls.Add(numNam);
            panel9.Controls.Add(label7);
            panel9.Dock = DockStyle.Top;
            panel9.Location = new Point(11, 367);
            panel9.Name = "panel9";
            panel9.Size = new Size(1281, 71);
            panel9.TabIndex = 5;
            // 
            // numNam
            // 
            numNam.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numNam.Location = new Point(206, 12);
            numNam.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(1072, 38);
            numNam.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(1, 6);
            label7.Name = "label7";
            label7.Size = new Size(199, 41);
            label7.TabIndex = 6;
            label7.Text = "Năm đăng kí";
            // 
            // panel8
            // 
            panel8.Controls.Add(numThang);
            panel8.Controls.Add(label6);
            panel8.Dock = DockStyle.Top;
            panel8.Location = new Point(11, 296);
            panel8.Name = "panel8";
            panel8.Size = new Size(1281, 71);
            panel8.TabIndex = 4;
            // 
            // numThang
            // 
            numThang.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numThang.Location = new Point(230, 13);
            numThang.Name = "numThang";
            numThang.Size = new Size(1048, 38);
            numThang.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 13);
            label6.Name = "label6";
            label6.Size = new Size(221, 41);
            label6.TabIndex = 5;
            label6.Text = "Tháng đăng kí";
            // 
            // panel7
            // 
            panel7.Controls.Add(cbChuNhiem);
            panel7.Controls.Add(label5);
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(11, 225);
            panel7.Name = "panel7";
            panel7.Size = new Size(1281, 71);
            panel7.TabIndex = 3;
            // 
            // cbChuNhiem
            // 
            cbChuNhiem.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbChuNhiem.FormattingEnabled = true;
            cbChuNhiem.Location = new Point(266, 16);
            cbChuNhiem.Name = "cbChuNhiem";
            cbChuNhiem.Size = new Size(1012, 39);
            cbChuNhiem.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(5, 14);
            label5.Name = "label5";
            label5.Size = new Size(257, 41);
            label5.TabIndex = 4;
            label5.Text = "Chủ nhiệm đề tài";
            // 
            // panel6
            // 
            panel6.Controls.Add(txtDonVi);
            panel6.Controls.Add(label4);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(11, 154);
            panel6.Name = "panel6";
            panel6.Size = new Size(1281, 71);
            panel6.TabIndex = 2;
            // 
            // txtDonVi
            // 
            txtDonVi.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDonVi.Location = new Point(220, 19);
            txtDonVi.Name = "txtDonVi";
            txtDonVi.Size = new Size(1058, 38);
            txtDonVi.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(8, 16);
            label4.Name = "label4";
            label4.Size = new Size(209, 41);
            label4.TabIndex = 3;
            label4.Text = "Đơn vị chủ trì";
            // 
            // panel5
            // 
            panel5.Controls.Add(txtTenDeTai);
            panel5.Controls.Add(label3);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(11, 83);
            panel5.Name = "panel5";
            panel5.Size = new Size(1281, 71);
            panel5.TabIndex = 1;
            // 
            // txtTenDeTai
            // 
            txtTenDeTai.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenDeTai.Location = new Point(163, 14);
            txtTenDeTai.Name = "txtTenDeTai";
            txtTenDeTai.Size = new Size(1115, 38);
            txtTenDeTai.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(1, 7);
            label3.Name = "label3";
            label3.Size = new Size(155, 41);
            label3.TabIndex = 2;
            label3.Text = "Tên đề tài";
            // 
            // rowMaDT
            // 
            rowMaDT.Controls.Add(txtMaDT);
            rowMaDT.Controls.Add(label2);
            rowMaDT.Dock = DockStyle.Top;
            rowMaDT.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rowMaDT.Location = new Point(11, 11);
            rowMaDT.Name = "rowMaDT";
            rowMaDT.Size = new Size(1281, 72);
            rowMaDT.TabIndex = 0;
            // 
            // txtMaDT
            // 
            txtMaDT.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaDT.Location = new Point(174, 17);
            txtMaDT.Name = "txtMaDT";
            txtMaDT.Size = new Size(1104, 38);
            txtMaDT.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 14);
            label2.Name = "label2";
            label2.Size = new Size(151, 41);
            label2.TabIndex = 0;
            label2.Text = "Mã đề tài";
            // 
            // pnlAction1
            // 
            pnlAction1.BackColor = Color.FromArgb(238, 238, 238);
            pnlAction1.Controls.Add(dgvDeTai);
            pnlAction1.Controls.Add(pnlAction);
            pnlAction1.Dock = DockStyle.Bottom;
            pnlAction1.Location = new Point(0, 873);
            pnlAction1.Name = "pnlAction1";
            pnlAction1.Size = new Size(1920, 209);
            pnlAction1.TabIndex = 0;
            // 
            // dgvDeTai
            // 
            dgvDeTai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeTai.Dock = DockStyle.Fill;
            dgvDeTai.Location = new Point(0, 40);
            dgvDeTai.Name = "dgvDeTai";
            dgvDeTai.ReadOnly = true;
            dgvDeTai.RowHeadersWidth = 51;
            dgvDeTai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeTai.Size = new Size(1920, 169);
            dgvDeTai.TabIndex = 1;
            dgvDeTai.CellClick += dgvDeTai_CellClick;
            // 
            // pnlAction
            // 
            pnlAction.Controls.Add(btnQuayLai);
            pnlAction.Controls.Add(btnLamMoi);
            pnlAction.Controls.Add(btnXoa);
            pnlAction.Controls.Add(btnSua);
            pnlAction.Controls.Add(btnThem);
            pnlAction.Dock = DockStyle.Top;
            pnlAction.Location = new Point(0, 0);
            pnlAction.Name = "pnlAction";
            pnlAction.Size = new Size(1920, 40);
            pnlAction.TabIndex = 0;
            // 
            // btnQuayLai
            // 
            btnQuayLai.BackColor = Color.Cyan;
            btnQuayLai.FlatStyle = FlatStyle.Flat;
            btnQuayLai.Location = new Point(1673, 6);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new Size(121, 29);
            btnQuayLai.TabIndex = 4;
            btnQuayLai.Text = "Quay lại";
            btnQuayLai.UseVisualStyleBackColor = false;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(224, 224, 224);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Location = new Point(1481, 6);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(121, 29);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = SystemColors.ButtonHighlight;
            btnXoa.Location = new Point(1275, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(121, 29);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(255, 224, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Location = new Point(1079, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(121, 29);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(128, 255, 128);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Location = new Point(877, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(121, 29);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // DeTaiNCKH
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1920, 1200);
            Controls.Add(panel1);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DeTaiNCKH";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DeTaiNCKH";
            WindowState = FormWindowState.Maximized;
            Load += DeTaiNCKH_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            panel1.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfo.PerformLayout();
            pnlForm.ResumeLayout(false);
            panel13.ResumeLayout(false);
            panel13.PerformLayout();
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiGian).EndInit();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            rowMaDT.ResumeLayout(false);
            rowMaDT.PerformLayout();
            pnlAction1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDeTai).EndInit();
            pnlAction.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Panel panel1;
        private Panel pnlInfo;
        private Panel pnlForm;
        private Panel panel7;
        private Panel panel6;
        private Panel panel5;
        private Panel rowMaDT;
        private Panel pnlAction1;
        private Panel panel13;
        private Panel panel12;
        private Panel panel11;
        private Panel panel10;
        private Panel panel9;
        private Panel panel8;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtMaDT;
        private Label label2;
        private NumericUpDown numNam;
        private NumericUpDown numThang;
        private ComboBox cbChuNhiem;
        private TextBox txtDonVi;
        private TextBox txtTenDeTai;
        private TextBox txtTongGio;
        private TextBox txtSoQD;
        private NumericUpDown numThoiGian;
        private ComboBox cbCapNhiemVu;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private DataGridView dgvDeTai;
        private Panel pnlAction;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnQuayLai;
    }
}