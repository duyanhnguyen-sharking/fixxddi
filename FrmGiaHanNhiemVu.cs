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
    public partial class FrmGiaHanNhiemVu : Form
    {
        string connStr =
        @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";
        public FrmGiaHanNhiemVu()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        void LoadNhiemVuQuaHan()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT MaNhiemVu, NoiDung, MaDT
          FROM NhiemVuNCKH
          WHERE TinhTrang = N'Quá hạn'", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvNhiemVu.DataSource = dt;
        }



        private void FrmGiaHanNhiemVu_Load(object sender, EventArgs e)
        {
            LoadNhiemVuQuaHan();

        }

        private void dgvNhiemVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var r = dgvNhiemVu.Rows[e.RowIndex];

            txtMaNhiemVu.Text = r.Cells["MaNhiemVu"].Value.ToString();
            txtNoiDung.Text = r.Cells["NoiDung"].Value.ToString();

            LoadLanGiaHanMoi();
            LoadLichSuGiaHan();
        }
        void LoadLanGiaHanMoi()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(MAX(LanGiaHan),0) + 1
          FROM GiaHanNhiemVu
          WHERE MaNhiemVu = @Ma", conn);

            cmd.Parameters.AddWithValue("@Ma", txtMaNhiemVu.Text);

            conn.Open();
            int lan = (int)cmd.ExecuteScalar();

            txtLanGiaHan.Text = lan.ToString();
        }
        void LoadLichSuGiaHan()
        {
            if (string.IsNullOrWhiteSpace(txtMaNhiemVu.Text)) return;

            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT LanGiaHan, LyDo, ThoiGianGiaHan
          FROM GiaHanNhiemVu
          WHERE MaNhiemVu = @Ma
          ORDER BY LanGiaHan", conn);

            da.SelectCommand.Parameters.AddWithValue("@Ma", txtMaNhiemVu.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvLichSuGiaHan.DataSource = dt;
        }

        private void btnGiaHan_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaNhiemVu.Text, out int ma))
            {
                MessageBox.Show("Mã nhiệm vụ không hợp lệ");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO GiaHanNhiemVu
          (MaNhiemVu, LanGiaHan, LyDo, ThoiGianGiaHan)
          VALUES (@Ma, @Lan, @LyDo, @TG)", conn);

            cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
            cmd.Parameters.Add("@Lan", SqlDbType.Int).Value = int.Parse(txtLanGiaHan.Text);
            cmd.Parameters.Add("@LyDo", SqlDbType.NVarChar).Value = txtLyDo.Text;
            cmd.Parameters.Add("@TG", SqlDbType.Date).Value = dtpGiaHan.Value.Date;

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Gia hạn thành công");

            LoadLanGiaHanMoi();
            LoadLichSuGiaHan();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaNhiemVu.Clear();
            txtNoiDung.Clear();
            txtLanGiaHan.Clear();
            txtLyDo.Clear();

            dgvLichSuGiaHan.DataSource = null;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
