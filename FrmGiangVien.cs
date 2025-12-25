using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;



namespace LoginRegisterWinform
{
    public partial class FrmGiangVien : Form
    {
        string connStr =
@"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";

        public FrmGiangVien()
        {
            InitializeComponent();

        }
        void LoadGiangVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM GiangVien", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvGiangVien.AutoGenerateColumns = false; // QUAN TRỌNG
            dgvGiangVien.DataSource = dt;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void FrmGiangVien_Load(object sender, EventArgs e)
        {
            LoadGiangVien();


        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = dgvGiangVien.CurrentRow;

            if (r == null || r.IsNewRow)
            {
                MessageBox.Show("Vui lòng nhập dữ liệu giảng viên");
                return;
            }

            if (r.Cells["colMaCB"].Value == null ||
                string.IsNullOrWhiteSpace(r.Cells["colMaCB"].Value.ToString()))
            {
                MessageBox.Show("Mã cán bộ không được để trống");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            // CHECK TRÙNG
            SqlCommand check = new SqlCommand(
                "SELECT COUNT(*) FROM GiangVien WHERE MaCB=@Ma", conn);
            check.Parameters.AddWithValue("@Ma", r.Cells["colMaCB"].Value);

            if ((int)check.ExecuteScalar() > 0)
            {
                MessageBox.Show("Mã cán bộ đã tồn tại");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"
INSERT INTO GiangVien
(MaCB, HoTen, GioiTinh, NgaySinh, QueQuan, DanToc, TonGiao,
 SDT, TrinhDoChuyenMon, TrinhDoLLCT, DonViCongTac, ChucVu,
 CapBac, HeSoLuong, ChucDanh, HocHam, HocVi,
 LinhVucChuyenMon, NamGanNhatDayGioi)
VALUES
(@Ma,@Ten,@GT,@NS,@QQ,@DT,@TG,@SDT,@CM,@LL,@DV,@CV,
 @CB,@HSL,@CD,@HH,@HV,@LV,@Nam)", conn);

            cmd.Parameters.AddWithValue("@Ma", r.Cells["colMaCB"].Value);
            cmd.Parameters.AddWithValue("@Ten", r.Cells["colHoTen"].Value ?? "");
            cmd.Parameters.AddWithValue("@GT", r.Cells["colGioiTinh"].Value ?? "");
            cmd.Parameters.AddWithValue("@NS", r.Cells["colNgaySinh"].Value ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@QQ", r.Cells["colQueQuan"].Value ?? "");
            cmd.Parameters.AddWithValue("@DT", r.Cells["colDanToc"].Value ?? "");
            cmd.Parameters.AddWithValue("@TG", r.Cells["colTonGiao"].Value ?? "");
            cmd.Parameters.AddWithValue("@SDT", r.Cells["colSDT"].Value ?? "");
            cmd.Parameters.AddWithValue("@CM", r.Cells["colTrinhDoCM"].Value ?? "");
            cmd.Parameters.AddWithValue("@LL", r.Cells["colLLCT"].Value ?? "");
            cmd.Parameters.AddWithValue("@DV", r.Cells["colDonVi"].Value ?? "");
            cmd.Parameters.AddWithValue("@CV", r.Cells["colChucVu"].Value ?? "");
            cmd.Parameters.AddWithValue("@CB", r.Cells["colCapBac"].Value ?? "");
            cmd.Parameters.AddWithValue("@HSL", r.Cells["colHeSoLuong"].Value ?? 0);
            cmd.Parameters.AddWithValue("@CD", r.Cells["colChucDanh"].Value ?? "");
            cmd.Parameters.AddWithValue("@HH", r.Cells["colHocHam"].Value ?? "");
            cmd.Parameters.AddWithValue("@HV", r.Cells["colHocVi"].Value ?? "");
            cmd.Parameters.AddWithValue("@LV", r.Cells["colLinhVuc"].Value ?? "");
            cmd.Parameters.AddWithValue("@Nam", r.Cells["colNamDayGioi"].Value ?? 0);

            cmd.ExecuteNonQuery();

            LoadGiangVien();
            MessageBox.Show("Đã thêm giảng viên");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvGiangVien.CurrentRow == null || dgvGiangVien.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn giảng viên cần sửa");
                return;
            }

            DataGridViewRow r = dgvGiangVien.CurrentRow;

            if (r.Cells["colMaCB"].Value == null)
            {
                MessageBox.Show("Không xác định được Mã cán bộ");
                return;
            }

            string maCB = r.Cells["colMaCB"].Value.ToString();

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
UPDATE GiangVien SET
    HoTen = @Ten,
    GioiTinh = @GT,
    NgaySinh = @NS,
    QueQuan = @QQ,
    DanToc = @DT,
    TonGiao = @TG,
    SDT = @SDT,
    TrinhDoChuyenMon = @CM,
    TrinhDoLLCT = @LL,
    DonViCongTac = @DV,
    ChucVu = @CV,
    CapBac = @CB,
    HeSoLuong = @HSL,
    ChucDanh = @CD,
    HocHam = @HH,
    HocVi = @HV,
    LinhVucChuyenMon = @LV,
    NamGanNhatDayGioi = @Nam
WHERE MaCB = @Ma
";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Ma", maCB);
            cmd.Parameters.AddWithValue("@Ten", r.Cells["colHoTen"].Value ?? "");
            cmd.Parameters.AddWithValue("@GT", r.Cells["colGioiTinh"].Value ?? "");
            cmd.Parameters.AddWithValue("@NS", r.Cells["colNgaySinh"].Value ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@QQ", r.Cells["colQueQuan"].Value ?? "");
            cmd.Parameters.AddWithValue("@DT", r.Cells["colDanToc"].Value ?? "");
            cmd.Parameters.AddWithValue("@TG", r.Cells["colTonGiao"].Value ?? "");
            cmd.Parameters.AddWithValue("@SDT", r.Cells["colSDT"].Value ?? "");
            cmd.Parameters.AddWithValue("@CM", r.Cells["colTrinhDoCM"].Value ?? "");
            cmd.Parameters.AddWithValue("@LL", r.Cells["colLLCT"].Value ?? "");
            cmd.Parameters.AddWithValue("@DV", r.Cells["colDonVi"].Value ?? "");
            cmd.Parameters.AddWithValue("@CV", r.Cells["colChucVu"].Value ?? "");
            cmd.Parameters.AddWithValue("@CB", r.Cells["colCapBac"].Value ?? "");
            cmd.Parameters.AddWithValue("@HSL", r.Cells["colHeSoLuong"].Value ?? 0);
            cmd.Parameters.AddWithValue("@CD", r.Cells["colChucDanh"].Value ?? "");
            cmd.Parameters.AddWithValue("@HH", r.Cells["colHocHam"].Value ?? "");
            cmd.Parameters.AddWithValue("@HV", r.Cells["colHocVi"].Value ?? "");
            cmd.Parameters.AddWithValue("@LV", r.Cells["colLinhVuc"].Value ?? "");
            cmd.Parameters.AddWithValue("@Nam", r.Cells["colNamDayGioi"].Value ?? 0);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiangVien();
            MessageBox.Show("Đã cập nhật thông tin giảng viên");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGiangVien.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng click vào ô bên trái để chọn dòng cần xóa",
                    "Chưa chọn dòng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DataGridViewRow r = dgvGiangVien.SelectedRows[0];
            string maCB = r.Cells["colMaCB"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(maCB))
            {
                MessageBox.Show("Mã cán bộ không hợp lệ");
                return;
            }

            if (MessageBox.Show(
                $"Xóa giảng viên [{maCB}] ?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            ) == DialogResult.No)
                return;

            using SqlConnection conn = new SqlConnection(connStr);
            using SqlCommand cmd = new SqlCommand(
                "DELETE FROM GiangVien WHERE MaCB = @Ma", conn);

            cmd.Parameters.AddWithValue("@Ma", maCB);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiangVien();
            MessageBox.Show("Đã xóa giảng viên");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvGiangVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvGiangVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // chặn Enter mặc định

                int col = dgvGiangVien.CurrentCell.ColumnIndex;
                int row = dgvGiangVien.CurrentCell.RowIndex;

                // Nếu chưa phải cột cuối → qua cột tiếp theo
                if (col < dgvGiangVien.Columns.Count - 1)
                {
                    dgvGiangVien.CurrentCell =
                        dgvGiangVien.Rows[row].Cells[col + 1];
                }
                else
                {
                    // Nếu là cột cuối → xuống dòng dưới, về cột đầu
                    dgvGiangVien.CurrentCell =
                        dgvGiangVien.Rows[row + 1].Cells[0];
                }
            }
        }

        private void dgvGiangVien_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show(
        "Dữ liệu nhập không hợp lệ!\n\n" +
        "• Cột Ngày sinh: nhập theo dạng dd/MM/yyyy\n" +
        "• Không nhập chữ vào cột ngày / số",
        "Lỗi nhập dữ liệu",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning
    );

            e.ThrowException = false;
        }

        private void dgvGiangVien_RowValidated(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmGiangVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show(
        "Bạn có chắc muốn thoát? Dữ liệu chưa lưu sẽ bị mất",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

            if (dr == DialogResult.No)
                e.Cancel = true;
        }
    }
}
