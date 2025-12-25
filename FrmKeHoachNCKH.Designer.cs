namespace LoginRegisterWinform
{
    partial class FrmKeHoachNCKH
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
            cboDeTai = new ComboBox();
            txtNoiDung = new TextBox();
            dtBatDau = new DateTimePicker();
            btnThem = new Button();
            dgvNhiemVu = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtKetQua = new TextBox();
            dtKetThuc = new DateTimePicker();
            label6 = new Label();
            btnCapNhat = new Button();
            btnQuayLai = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).BeginInit();
            SuspendLayout();
            // 
            // cboDeTai
            // 
            cboDeTai.FormattingEnabled = true;
            cboDeTai.Location = new Point(184, 297);
            cboDeTai.Name = "cboDeTai";
            cboDeTai.Size = new Size(273, 23);
            cboDeTai.TabIndex = 0;
            cboDeTai.SelectedIndexChanged += cboDeTai_SelectedIndexChanged;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Cursor = Cursors.IBeam;
            txtNoiDung.Location = new Point(184, 327);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(273, 23);
            txtNoiDung.TabIndex = 1;
            // 
            // dtBatDau
            // 
            dtBatDau.Location = new Point(184, 382);
            dtBatDau.Name = "dtBatDau";
            dtBatDau.Size = new Size(273, 23);
            dtBatDau.TabIndex = 2;
            // 
            // btnThem
            // 
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(500, 319);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(122, 31);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // dgvNhiemVu
            // 
            dgvNhiemVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhiemVu.Location = new Point(1, 39);
            dgvNhiemVu.Name = "dgvNhiemVu";
            dgvNhiemVu.Size = new Size(801, 252);
            dgvNhiemVu.TabIndex = 4;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 299);
            label1.Name = "label1";
            label1.Size = new Size(166, 21);
            label1.TabIndex = 5;
            label1.Text = "Đề Tài";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 326);
            label2.Name = "label2";
            label2.Size = new Size(166, 21);
            label2.TabIndex = 6;
            label2.Text = "Nội Dung Nhiệm Vụ";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 355);
            label3.Name = "label3";
            label3.Size = new Size(166, 21);
            label3.TabIndex = 7;
            label3.Text = "Kết Quả Cần Đạt";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 384);
            label4.Name = "label4";
            label4.Size = new Size(166, 21);
            label4.TabIndex = 8;
            label4.Text = "Thời Gian Bắt Đầu";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 414);
            label5.Name = "label5";
            label5.Size = new Size(166, 21);
            label5.TabIndex = 9;
            label5.Text = "Thời Hạn Hoàn Thành";
            // 
            // txtKetQua
            // 
            txtKetQua.Cursor = Cursors.IBeam;
            txtKetQua.Location = new Point(184, 356);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(273, 23);
            txtKetQua.TabIndex = 10;
            // 
            // dtKetThuc
            // 
            dtKetThuc.Location = new Point(184, 411);
            dtKetThuc.Name = "dtKetThuc";
            dtKetThuc.Size = new Size(273, 23);
            dtKetThuc.TabIndex = 11;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(217, -1);
            label6.Name = "label6";
            label6.Size = new Size(368, 37);
            label6.TabIndex = 12;
            label6.Text = "Nhiệm vụ NCKH";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Cursor = Cursors.Hand;
            btnCapNhat.FlatStyle = FlatStyle.Popup;
            btnCapNhat.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapNhat.Location = new Point(500, 356);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(122, 31);
            btnCapNhat.TabIndex = 13;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnQuayLai
            // 
            btnQuayLai.BackColor = SystemColors.GradientActiveCaption;
            btnQuayLai.Cursor = Cursors.Hand;
            btnQuayLai.FlatStyle = FlatStyle.Popup;
            btnQuayLai.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuayLai.Location = new Point(500, 393);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new Size(122, 31);
            btnQuayLai.TabIndex = 14;
            btnQuayLai.Text = "Quay Lại";
            btnQuayLai.UseVisualStyleBackColor = false;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // FrmKeHoachNCKH
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnQuayLai);
            Controls.Add(btnCapNhat);
            Controls.Add(label6);
            Controls.Add(dtKetThuc);
            Controls.Add(txtKetQua);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvNhiemVu);
            Controls.Add(btnThem);
            Controls.Add(dtBatDau);
            Controls.Add(txtNoiDung);
            Controls.Add(cboDeTai);
            Name = "FrmKeHoachNCKH";
            Text = "FrmKeHoachNCKH";
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboDeTai;
        private TextBox txtNoiDung;
        private DateTimePicker dtBatDau;
        private Button btnThem;
        private DataGridView dgvNhiemVu;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtKetQua;
        private DateTimePicker dtKetThuc;
        private Label label6;
        private Button btnCapNhat;
        private Button btnQuayLai;
    }
}