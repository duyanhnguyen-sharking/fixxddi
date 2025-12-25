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
    public partial class FrmCongBoKhoaHoc : Form
    {
        DataTable dtTacGia = new DataTable();

        string connStr =
        @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
          Database=NigeriaBasketballAssociation;
          Trusted_Connection=True;
          TrustServerCertificate=True;";
        public FrmCongBoKhoaHoc()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvCongBo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tblInput_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlBottom_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

        private void panelRowTitle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvCongBo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCongBo.CurrentRow == null) return;

            var r = dgvCongBo.CurrentRow;

            txtTieuDe.Text = r.Cells["colTieuDe"].Value?.ToString();
            cbLoai.Text = r.Cells["colLoai"].Value?.ToString();
            txtLinhVuc.Text = r.Cells["colLinhVuc"].Value?.ToString();
            numNam.Value = Convert.ToInt32(r.Cells["colNam"].Value);
            numGio.Value = Convert.ToDecimal(r.Cells["colGio"].Value);
            txtTuKhoa.Text = r.Cells["colTuKhoa"].Value?.ToString();
            dtNgayXB.Value = Convert.ToDateTime(r.Cells["colNgayXB"].Value);
            cbNgonNgu.Text = r.Cells["colNgonNgu"].Value?.ToString();

        }
        void LoadCongBo()
        {
            try
            {
                using SqlConnection conn = new SqlConnection(connStr);

                string sql = @"
        SELECT 
            MaCBKH,
            TieuDe,
            LoaiHinh,
            LinhVuc,
            NamCongBo,
            GioKhoaHoc,
            TuKhoa,
            NgayXuatBan,
            NgonNgu
        FROM CongBoKhoaHoc";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCongBo.AutoGenerateColumns = false;
                dgvCongBo.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải công bố khoa học!\n" + ex.Message);
            }
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"INSERT INTO CongBoKhoaHoc
    (TieuDe, LoaiHinh, LinhVuc, TuKhoa,
     NamCongBo, NgayXuatBan, NgonNgu, GioKhoaHoc)
    VALUES
    (@TieuDe,@Loai,@LinhVuc,@TuKhoa,
     @Nam,@Ngay,@NgonNgu,@Gio)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TieuDe", txtTieuDe.Text);
            cmd.Parameters.AddWithValue("@Loai", cbLoai.Text);
            cmd.Parameters.AddWithValue("@LinhVuc", txtLinhVuc.Text);
            cmd.Parameters.AddWithValue("@TuKhoa", txtTuKhoa.Text);
            cmd.Parameters.AddWithValue("@Nam", numNam.Value);
            cmd.Parameters.AddWithValue("@Ngay", dtNgayXB.Value);
            cmd.Parameters.AddWithValue("@NgonNgu", cbNgonNgu.Text);
            cmd.Parameters.AddWithValue("@Gio", numGio.Value);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadCongBo();
            MessageBox.Show("Đã thêm công bố khoa học");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCongBo.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn công bố khoa học cần xóa");
                return;
            }

            int maCBKH = Convert.ToInt32(
                dgvCongBo.CurrentRow.Cells["colMaCBKH"].Value);

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa công bố khoa học này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (rs == DialogResult.No)
                return;

            try
            {
                using SqlConnection conn = new SqlConnection(connStr);
                string sql = "DELETE FROM CongBoKhoaHoc WHERE MaCBKH=@Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", maCBKH);

                conn.Open();
                cmd.ExecuteNonQuery();

                LoadCongBo();
                ClearInput();

                MessageBox.Show("Đã xóa công bố khoa học");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa!\n" + ex.Message);
            }
        }
        void LoadGiangVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"SELECT MaCB, HoTen, DonViCongTac, HocHam, HocVi FROM GiangVien";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbGiangVien.DataSource = dt;
            cbGiangVien.DisplayMember = "HoTen";
            cbGiangVien.ValueMember = "MaCB";
            cbGiangVien.SelectedIndex = -1;
        }
        void InitTacGiaTable()
        {
            dtTacGia.Columns.Add("MaCB", typeof(string));
            dtTacGia.Columns.Add("HoTen");
            dtTacGia.Columns.Add("DonViCongTac");
            dtTacGia.Columns.Add("HocHam");
            dtTacGia.Columns.Add("HocVi");
            dtTacGia.Columns.Add("VaiTro");
            dtTacGia.Columns.Add("TyLeDongGop", typeof(int));

            dgvTacGia.AutoGenerateColumns = false;
            dgvTacGia.DataSource = dtTacGia;
        }

        private void FrmCongBoKhoaHoc_Load(object sender, EventArgs e)
        {
            LoadCongBo();
            LoadGiangVien();
            InitTacGiaTable();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvCongBo.CurrentRow == null) return;

            int ma = Convert.ToInt32(
                dgvCongBo.CurrentRow.Cells["colMaCBKH"].Value);

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"UPDATE CongBoKhoaHoc SET
        TieuDe=@TieuDe,
        LoaiHinh=@Loai,
        LinhVuc=@LinhVuc,
        TuKhoa=@TuKhoa,
        NamCongBo=@Nam,
        NgayXuatBan=@Ngay,
        NgonNgu=@NgonNgu,
        GioKhoaHoc=@Gio
    WHERE MaCBKH=@Ma";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", ma);
            cmd.Parameters.AddWithValue("@TieuDe", txtTieuDe.Text);
            cmd.Parameters.AddWithValue("@Loai", cbLoai.Text);
            cmd.Parameters.AddWithValue("@LinhVuc", txtLinhVuc.Text);
            cmd.Parameters.AddWithValue("@TuKhoa", txtTuKhoa.Text);
            cmd.Parameters.AddWithValue("@Nam", numNam.Value);
            cmd.Parameters.AddWithValue("@Ngay", dtNgayXB.Value);
            cmd.Parameters.AddWithValue("@NgonNgu", cbNgonNgu.Text);
            cmd.Parameters.AddWithValue("@Gio", numGio.Value);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadCongBo();
            MessageBox.Show("Đã cập nhật");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        void ClearInput()
        {
            txtTieuDe.Clear();
            txtLinhVuc.Clear();
            txtTuKhoa.Clear();
            cbLoai.SelectedIndex = -1;
            cbNgonNgu.SelectedIndex = -1;
            numNam.Value = DateTime.Now.Year;
            numGio.Value = 0;
            dtNgayXB.Value = DateTime.Now;
        }

        private void btnThemTacGia_Click(object sender, EventArgs e)
        {
            if (cbGiangVien.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn giảng viên");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtVaiTro.Text))
            {
                MessageBox.Show("Vui lòng nhập vai trò");
                return;
            }

            int tyLe = (int)numTyLe.Value;
            int maCB = Convert.ToInt32(cbGiangVien.SelectedValue);

            // ❌ kiểm tra trùng giảng viên
            foreach (DataRow r in dtTacGia.Rows)
            {
                if ((int)r["MaCB"] == maCB)
                {
                    MessageBox.Show("Giảng viên đã tồn tại trong danh sách");
                    return;
                }
            }

            // ❌ kiểm tra tổng %
            int tong = dtTacGia.AsEnumerable().Sum(r => r.Field<int>("TyLe"));
            if (tong + tyLe > 100)
            {
                MessageBox.Show("Tổng % đóng góp vượt quá 100");
                return;
            }

            // lấy thông tin giảng viên từ ComboBox
            DataRowView gv = (DataRowView)cbGiangVien.SelectedItem;

            dtTacGia.Rows.Add(
                maCB,
                gv["HoTen"].ToString(),
                gv["DonViCongTac"].ToString(),
                gv["HocHam"].ToString(),
                gv["HocVi"].ToString(),
                txtVaiTro.Text,
                tyLe
            );

            lblTongTyLe.Text = (tong + tyLe).ToString();

            // reset input
            cbGiangVien.SelectedIndex = -1;
            txtVaiTro.Clear();
            numTyLe.Value = 0;
        }

        private void btnXoaTacGia_Click(object sender, EventArgs e)
        {
            if (dgvTacGia.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa");
                return;
            }

            dtTacGia.Rows.RemoveAt(dgvTacGia.CurrentRow.Index);

            int tong = dtTacGia.AsEnumerable().Sum(r => r.Field<int>("TyLe"));
            lblTongTyLe.Text = tong.ToString();
        }
    }
}
