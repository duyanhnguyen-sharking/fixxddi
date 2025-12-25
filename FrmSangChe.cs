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
    public partial class FrmSangChe : Form
    {

        public FrmSangChe()
        {
            InitializeComponent();
        }
        string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";

        private void pnlVanBang_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void cboTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTinhTrang.Text == "Chấp nhận")
            {
                pnlVanBang.Visible = true;
            }
            else
            {
                pnlVanBang.Visible = false;
            }
        }
        void LoadTinhTrang()
        {
            cbTinhTrang.Items.Clear();
            cbTinhTrang.Items.Add("Chờ duyệt");
            cbTinhTrang.Items.Add("Chấp nhận");
            cbTinhTrang.Items.Add("Từ chối");
            cbTinhTrang.SelectedIndex = 0;
        }
        void LoadSangChe()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM SangChe", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDanhSachSangChe.DataSource = dt;

        }
        void LoadGiangVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da =
                new SqlDataAdapter("SELECT MaCB, HoTen FROM GiangVien", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbGiangVien.DataSource = dt;
            cbGiangVien.DisplayMember = "HoTen";
            cbGiangVien.ValueMember = "MaCB";
            cbGiangVien.SelectedIndex = -1;
        }




        private void FrmSangChe_Load(object sender, EventArgs e)
        {
            LoadTinhTrang();
            LoadSangChe();
            LoadGiangVien();
            pnlVanBang.Visible = false;
        }

        private void dgvSangChe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvTacGia.CurrentRow;

            txtMaSC.Text = r.Cells["MaSC"].Value.ToString();
            txtTenSC.Text = r.Cells["TenSangChe"].Value.ToString();
            txtSoDon.Text = r.Cells["SoDonDangKy"].Value.ToString();
            txtCoQuan.Text = r.Cells["CoQuanNop"].Value.ToString();
            dtNgayNop.Value = Convert.ToDateTime(r.Cells["NgayNop"].Value);
            cbTinhTrang.Text = r.Cells["TinhTrang"].Value.ToString();

            // Văn bằng
            bool chapNhan = cbTinhTrang.Text == "Chấp nhận";
            pnlVanBang.Visible = chapNhan;

            if (chapNhan)
            {
                // Số văn bằng
                txtSoVanBang.Text = r.Cells["SoVanBang"].Value == DBNull.Value
                    ? ""
                    : r.Cells["SoVanBang"].Value.ToString();

                // Ngày cấp
                if (r.Cells["NgayCap"].Value != DBNull.Value)
                    dtNgayCap.Value = Convert.ToDateTime(r.Cells["NgayCap"].Value);
                else
                    dtNgayCap.Checked = false;

                // Ngày công bố
                if (r.Cells["NgayCongBo"].Value != DBNull.Value)
                    dtNgayCongBo.Value = Convert.ToDateTime(r.Cells["NgayCongBo"].Value);
                else
                    dtNgayCongBo.Checked = false;

                // Hiệu lực từ
                if (r.Cells["NgayBatDau"].Value != DBNull.Value)
                    dtBatDau.Value = Convert.ToDateTime(r.Cells["NgayBatDau"].Value);
                else
                    dtBatDau.Checked = false;

                // Hiệu lực đến
                if (r.Cells["NgayKetThuc"].Value != DBNull.Value)
                    dtKetThuc.Value = Convert.ToDateTime(r.Cells["NgayKetThuc"].Value);
                else
                    dtKetThuc.Checked = false;
            }


            LoadTacGiaSangChe();
        }
        void LoadTacGiaSangChe()
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text)) return;

            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT tg.MaCB, gv.HoTen, tg.VaiTro
      FROM SangChe_TacGia tg
      JOIN GiangVien gv ON tg.MaCB = gv.MaCB
      WHERE tg.MaSC = @Ma", conn);

            da.SelectCommand.Parameters.AddWithValue("@Ma", txtMaSC.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvTacGia.DataSource = dt;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text))
            {
                MessageBox.Show("Chưa chọn sáng chế");
                return;
            }

            if (cbGiangVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn giảng viên");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"INSERT INTO SangChe_TacGia (MaSC, MaCB, VaiTro)
                   VALUES (@SC, @CB, @VT)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SC", txtMaSC.Text);
            cmd.Parameters.AddWithValue("@CB", cbGiangVien.SelectedValue);
            cmd.Parameters.AddWithValue("@VT", txtVaiTro.Text);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadTacGiaSangChe(); // ❗ BẮT BUỘC
            MessageBox.Show("Đã thêm tác giả");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text))
            {
                MessageBox.Show("Chưa chọn sáng chế");
                return;
            }

            if (MessageBox.Show("Xóa sáng chế này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            // ❗ XÓA CON TRƯỚC
            SqlCommand cmd1 = new SqlCommand(
                "DELETE FROM SangChe_TacGia WHERE MaSC=@Ma", conn);
            cmd1.Parameters.AddWithValue("@Ma", txtMaSC.Text);
            cmd1.ExecuteNonQuery();

            // ❗ XÓA CHA
            SqlCommand cmd2 = new SqlCommand(
                "DELETE FROM SangChe WHERE MaSC=@Ma", conn);
            cmd2.Parameters.AddWithValue("@Ma", txtMaSC.Text);
            cmd2.ExecuteNonQuery();

            LoadSangChe();
            MessageBox.Show("Đã xóa");
        }
        void LoadDanhSachSangChe()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
            MaSC,
            TenSangChe,
            SoDonDangKy,
            CoQuanNop,
            NgayNop,
            TinhTrang
          FROM SangChe", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDanhSachSangChe.DataSource = dt;
        }

        private void btnThem2_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"INSERT INTO SangChe
    (MaSC, TenSangChe, SoDonDangKy, CoQuanNop, NgayNop, TinhTrang)
    VALUES
    (@Ma, @Ten, @So, @CQ, @Ngay, @TT)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", txtMaSC.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTenSC.Text);
            cmd.Parameters.AddWithValue("@So", txtSoDon.Text);
            cmd.Parameters.AddWithValue("@CQ", txtCoQuanNop.Text);
            cmd.Parameters.AddWithValue("@Ngay", dtNgayNop.Value);
            cmd.Parameters.AddWithValue("@TT", cbTinhTrang.Text);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadDanhSachSangChe();
            MessageBox.Show("Đã thêm sáng chế");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text))
            {
                MessageBox.Show("Chưa chọn sáng chế");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"UPDATE SangChe SET
        TenSangChe=@Ten,
        SoDonDangKy=@So,
        CoQuanNop=@CQ,
        NgayNop=@Nop,
        TinhTrang=@TT
        WHERE MaSC=@Ma";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", txtMaSC.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTenSC.Text);
            cmd.Parameters.AddWithValue("@So", txtSoDon.Text);
            cmd.Parameters.AddWithValue("@CQ", txtCoQuanNop.Text);
            cmd.Parameters.AddWithValue("@Nop", dtNgayNop.Value);
            cmd.Parameters.AddWithValue("@TT", cbTinhTrang.Text);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadSangChe();
            MessageBox.Show("Đã cập nhật");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnXoa2_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachSangChe.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sáng chế cần xóa");
                return;
            }

            string maSC = dgvDanhSachSangChe.CurrentRow
                            .Cells["colMaSC"].Value.ToString();

            if (MessageBox.Show("Xóa sáng chế này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();
            SqlCommand cmd1 = new SqlCommand(
                "DELETE FROM SangChe_TacGia WHERE MaSC=@Ma", conn);
            cmd1.Parameters.AddWithValue("@Ma", maSC);
            cmd1.ExecuteNonQuery();
            SqlCommand cmd2 = new SqlCommand(
                "DELETE FROM SangChe WHERE MaSC=@Ma", conn);
            cmd2.Parameters.AddWithValue("@Ma", maSC);
            cmd2.ExecuteNonQuery();

            LoadDanhSachSangChe();
            MessageBox.Show("Đã xóa sáng chế");
        }
        private void dgvDanhSachSangChe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var r = dgvDanhSachSangChe.Rows[e.RowIndex];

            txtMaSC.Text = r.Cells["colMaSC"].Value.ToString();
            txtTenSC.Text = r.Cells["colTenSC"].Value.ToString();
            txtSoDon.Text = r.Cells["colSoDon"].Value.ToString();
            txtCoQuanNop.Text = r.Cells["colCoQuan"].Value.ToString();
            dtNgayNop.Value = Convert.ToDateTime(r.Cells["colNgayNop"].Value);
            cbTinhTrang.Text = r.Cells["colTinhTrang"].Value.ToString();

            txtMaSC.Enabled = false; 
        }

        private void btnQuaylai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
