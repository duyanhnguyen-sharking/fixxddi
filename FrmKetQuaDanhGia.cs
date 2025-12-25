using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginRegisterWinform
{
    public partial class FrmKetQuaDanhGia : Form
    {
        private string _maHoiDong;
        private string _maCB;

        string connStr =
            @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
              Database=NigeriaBasketballAssociation;
              Trusted_Connection=True;
              TrustServerCertificate=True;";
        public FrmKetQuaDanhGia()
        {
            InitializeComponent();
            
        }
        public FrmKetQuaDanhGia(string maHoiDong, string MaCB) : this()
        {
            _maHoiDong = maHoiDong;
            _maCB =  MaCB;
        }
    

        private void FrmKetQuaDanhGia_Load(object sender, EventArgs e)
        {
            LoadHoiDong();
            LoadBangKetQua(_maHoiDong);
            CapNhatTongHop(_maHoiDong);

            if (!KiemTraQuyenDanhGia())
            {
                rdoThongQua.Enabled = false;
                rdoKhongThongQua.Enabled = false;
                btnLuuDanhGia.Enabled = false;

                MessageBox.Show("Chỉ Tiến sĩ / PGS / GS mới được đánh giá");
            }

        }
        private void LoadHoiDong()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            string sql = "SELECT MaHoiDong FROM HoiDong";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboHoiDong.DataSource = dt;
            cboHoiDong.DisplayMember = "MaHoiDong";
            cboHoiDong.ValueMember = "MaHoiDong";
        }
        private void dgvKetQuaDanhGia_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvKetQuaDanhGia.Columns[e.ColumnIndex].Name == "colKetQua"
        && e.Value != null)
            {
                string kq = e.Value.ToString();

                if (kq == "Thông qua")
                {
                    e.CellStyle.BackColor = Color.FromArgb(46, 204, 113);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (kq == "Không thông qua")
                {
                    e.CellStyle.BackColor = Color.FromArgb(231, 76, 60);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            
        }

        private void cboHoiDong_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnXemKetQua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maHoiDong))
            {
                MessageBox.Show("Vui lòng chọn hội đồng");
                return;
            }

            LoadBangKetQua(_maHoiDong);
            CapNhatTongHop(_maHoiDong);
        }
        private void LoadBangKetQua(string maHoiDong)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                SELECT 
                    tv.MaCB,
                    gv.HoTen,
                    tv.ChucDanhHoiDong,
                    dg.KetQua
                FROM ThanhVienHoiDong tv
                JOIN GiangVien gv ON tv.MaCB = gv.MaCB
                LEFT JOIN DanhGiaHoiDong dg
                    ON tv.MaHoiDong = dg.MaHoiDong AND tv.MaCB = dg.MaCB
                WHERE tv.MaHoiDong = @MaHD";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHoiDong);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvKetQuaDanhGia.DataSource = dt;

        }

        private void dgvKetQuaDanhGia_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void btnLuuDanhGia_Click(object sender, EventArgs e)
        {
            if (!rdoThongQua.Checked && !rdoKhongThongQua.Checked)
            {
                MessageBox.Show("Vui lòng chọn kết quả đánh giá");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                IF EXISTS (
                    SELECT 1 FROM DanhGiaHoiDong
                    WHERE MaHoiDong = @MaHD AND MaCB = @MaCB
                )
                UPDATE DanhGiaHoiDong
                SET KetQua = @KetQua
                WHERE MaHoiDong = @MaHD AND MaCB = @MaCB
                ELSE
                INSERT INTO DanhGiaHoiDong(MaHoiDong, MaCB, KetQua)
                VALUES (@MaHD, @MaCB, @KetQua)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", _maHoiDong);
            cmd.Parameters.AddWithValue("@MaCB", _maCB);
            cmd.Parameters.AddWithValue("@KetQua",
                rdoThongQua.Checked ? "Thông qua" : "Không thông qua");

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadBangKetQua(_maHoiDong);
            CapNhatTongHop(_maHoiDong);
        }
        private void CapNhatTongHop(string maHoiDong)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                SELECT 
                    COUNT(*) AS TongPhieu,
                    SUM(CASE WHEN KetQua = N'Thông qua' THEN 1 ELSE 0 END) AS ThongQua
                FROM DanhGiaHoiDong
                WHERE MaHoiDong = @MaHD";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHoiDong);

            conn.Open();
            SqlDataReader rd = cmd.ExecuteReader();

            if (rd.Read())
            {
                int tong = rd.GetInt32(0);
                int thongQua = rd.IsDBNull(1) ? 0 : rd.GetInt32(1);

                lblTongPhieu.Text = $"Tổng phiếu: {tong}";
                lblThongQua.Text = $"Thông qua: {thongQua}";

                if (thongQua >= 3)
                {
                    lblKetLuan.Text = "KẾT LUẬN: ĐẠT";
                    lblKetLuan.ForeColor = Color.Green;
                }
                else
                {
                    lblKetLuan.Text = "KẾT LUẬN: KHÔNG ĐẠT";
                    lblKetLuan.ForeColor = Color.Red;
                }

                lblKetLuan.Font = new Font(lblKetLuan.Font, FontStyle.Bold);
            }
        }
        private bool KiemTraQuyenDanhGia()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            string sql = @"
        SELECT HocVi
        FROM GiangVien
        WHERE MaCB = @MaCB
    ";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaCB", _maCB);

            conn.Open();
            object hv = cmd.ExecuteScalar();

            if (hv == null) return false;

            string hocVi = hv.ToString();

            return hocVi == "Tiến sĩ"
                || hocVi == "PGS"
                || hocVi == "GS";
        }
    }
}
