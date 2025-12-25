using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace LoginRegisterWinform
{
    public partial class DeTaiNCKH : Form
    {
        string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
        public DeTaiNCKH()
        {
            InitializeComponent();
        }
        void LoadChuNhiem()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT MaCB, HoTen FROM GiangVien", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbChuNhiem.DataSource = dt;
            cbChuNhiem.DisplayMember = "HoTen";
            cbChuNhiem.ValueMember = "MaCB";
            cbChuNhiem.SelectedIndex = -1;
        }
        void LoadDeTai()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM DeTaiNCKH", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDeTai.AutoGenerateColumns = false; 
            dgvDeTai.DataSource = dt;
        }

        private void DeTaiNCKH_Load(object sender, EventArgs e)
        {
            LoadChuNhiem();
            LoadDeTai();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cbChuNhiem.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chủ nhiệm đề tài");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"INSERT INTO DeTaiNCKH
    (MaDT, TenDeTai, DonViChuTri, ThangDangKy, NamDangKy,
     CapNhiemVu, ThoiGianThucHien, SoQuyetDinh, TongGioKhoaHoc, ChuNhiemDT)
    VALUES
    (@Ma,@Ten,@DV,@Thang,@Nam,@Cap,@TG,@So,@Gio,@CN)";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTenDeTai.Text);
            cmd.Parameters.AddWithValue("@DV", txtDonVi.Text);
            cmd.Parameters.AddWithValue("@Thang", numThang.Value);
            cmd.Parameters.AddWithValue("@Nam", numNam.Value);
            cmd.Parameters.AddWithValue("@Cap", cbCapNhiemVu.Text);
            cmd.Parameters.AddWithValue("@TG", numThoiGian.Value);
            cmd.Parameters.AddWithValue("@So", txtSoQD.Text);
            cmd.Parameters.AddWithValue("@Gio", double.Parse(txtTongGio.Text));
            cmd.Parameters.AddWithValue("@CN", cbChuNhiem.SelectedValue);

            conn.Open();
            SqlCommand check = new SqlCommand(
    "SELECT COUNT(*) FROM DeTaiNCKH WHERE MaDT = @Ma", conn);
            check.Parameters.AddWithValue("@Ma", txtMaDT.Text);

            if ((int)check.ExecuteScalar() > 0)
            {
                MessageBox.Show("Mã đề tài đã tồn tại");
                return;
            }
            cmd.ExecuteNonQuery();

            MessageBox.Show("Đã thêm đề tài");
            LoadDeTai();
        }

        private void dgvDeTai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var r = dgvDeTai.Rows[e.RowIndex];

            txtMaDT.Text = r.Cells["MaDT"].Value?.ToString();
            txtTenDeTai.Text = r.Cells["TenDeTai"].Value?.ToString();
            txtDonVi.Text = r.Cells["DonViChuTri"].Value?.ToString();
            cbCapNhiemVu.Text = r.Cells["CapNhiemVu"].Value?.ToString();
            txtSoQD.Text = r.Cells["SoQuyetDinh"].Value?.ToString();
            txtTongGio.Text = r.Cells["TongGioKhoaHoc"].Value?.ToString();

            // NumericUpDown – PHẢI CHECK DBNull
            numThang.Value = r.Cells["ThangDangKy"].Value == DBNull.Value
                ? 1
                : Convert.ToDecimal(r.Cells["ThangDangKy"].Value);

            numNam.Value = r.Cells["NamDangKy"].Value == DBNull.Value
                ? DateTime.Now.Year
                : Convert.ToDecimal(r.Cells["NamDangKy"].Value);

            numThoiGian.Value = r.Cells["ThoiGianThucHien"].Value == DBNull.Value
                ? 1
                : Convert.ToDecimal(r.Cells["ThoiGianThucHien"].Value);

            // ComboBox FK
            if (r.Cells["ChuNhiemDT"].Value != DBNull.Value)
                cbChuNhiem.SelectedValue = r.Cells["ChuNhiemDT"].Value;
            else
                cbChuNhiem.SelectedIndex = -1;

            txtMaDT.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"UPDATE DeTaiNCKH SET
TenDeTai=@Ten, DonViChuTri=@DV,
ThangDangKy=@Thang, NamDangKy=@Nam,
CapNhiemVu=@Cap, ThoiGianThucHien=@TG,
SoQuyetDinh=@So, TongGioKhoaHoc=@Gio,
ChuNhiemDT=@CN
WHERE MaDT=@Ma";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTenDeTai.Text);
            cmd.Parameters.AddWithValue("@DV", txtDonVi.Text);
            cmd.Parameters.AddWithValue("@Thang", numThang.Value);
            cmd.Parameters.AddWithValue("@Nam", numNam.Value);
            cmd.Parameters.AddWithValue("@Cap", cbCapNhiemVu.Text);
            cmd.Parameters.AddWithValue("@TG", numThoiGian.Value);
            cmd.Parameters.AddWithValue("@So", txtSoQD.Text);
            cmd.Parameters.AddWithValue("@Gio",
             string.IsNullOrWhiteSpace(txtTongGio.Text)
                 ? (object)DBNull.Value
                 : double.Parse(txtTongGio.Text));
            cmd.Parameters.AddWithValue("@CN", cbChuNhiem.SelectedValue);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadDeTai();
            MessageBox.Show("Đã cập nhật");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa đề tài này?",
        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd1 = new SqlCommand(
                "DELETE FROM ThanhVienDeTai WHERE MaDT=@Ma", conn);
            cmd1.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd1.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand(
                "DELETE FROM DeTaiNCKH WHERE MaDT=@Ma", conn);
            cmd2.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd2.ExecuteNonQuery();

            LoadDeTai();
            MessageBox.Show("Đã xóa");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // 1️⃣ Xóa TextBox
            txtMaDT.Clear();
            txtTenDeTai.Clear();
            txtDonVi.Clear();
            txtSoQD.Clear();
            txtTongGio.Clear();

            // 2️⃣ Reset ComboBox
            cbChuNhiem.SelectedIndex = -1;
            cbCapNhiemVu.SelectedIndex = -1;

            // 3️⃣ Reset NumericUpDown
            numThang.Value = 1;
            numNam.Value = DateTime.Now.Year;
            numThoiGian.Value = 1;

            // 4️⃣ Cho nhập lại Mã đề tài
            txtMaDT.Enabled = true;

            // 5️⃣ Bỏ chọn DataGridView
            dgvDeTai.ClearSelection();

            // 6️⃣ Focus vào ô đầu tiên
            txtMaDT.Focus();

            MessageBox.Show("Đã làm mới form, sẵn sàng nhập đề tài mới");

            MessageBox.Show("Đã làm mới form");
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
