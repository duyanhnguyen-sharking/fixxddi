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
    public partial class FrmGiaoTrinh : Form
    {

        string connStr =
        @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";
        public FrmGiaoTrinh()
        {
            InitializeComponent();
        }
        void LoadGiaoTrinh()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
    SELECT 
        gt.MaGTrinh,
        gt.TenGTrinh,
        gt.ChuyenNganh,
        gt.CapDoDaoTao,
        gt.Keywords,
        gt.TongGioKhoaHoc,

        gv.HoTen AS GiangVien,
        tg.VaiTro,
        tg.TyLeDongGop
    FROM GiaoTrinh gt
    LEFT JOIN GiaoTrinh_TacGia tg 
        ON gt.MaGTrinh = tg.MaGTrinh
    LEFT JOIN GiangVien gv 
        ON tg.MaCB = gv.MaCB";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvGiaoTrinh.DataSource = dt;
        }

        private void FrmGiaoTrinh_Load(object sender, EventArgs e)
        {
            LoadGiaoTrinh();
            LoadGiangVien();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"INSERT INTO GiaoTrinh
    (MaGTrinh, TenGTrinh, ChuyenNganh, CapDoDaoTao,
     Keywords, TongGioKhoaHoc)
    VALUES
    (@Ma,@Ten,@CN,@Cap,@Key,@Gio)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", txtMaGT.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTenGT.Text);
            cmd.Parameters.AddWithValue("@CN", txtChuyenNganh.Text);
            cmd.Parameters.AddWithValue("@Cap", cbCapDo.Text);
            cmd.Parameters.AddWithValue("@Key", txtKeywords.Text);
            cmd.Parameters.AddWithValue("@Gio", float.Parse(txtTongGio.Text));

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiaoTrinh();
            MessageBox.Show("Đã thêm giáo trình");
        }
        void LoadGiangVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da =
              new SqlDataAdapter("SELECT MaCB, HoTen FROM GiangVien", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbGiangVien.DisplayMember = "HoTen";
            cbGiangVien.ValueMember = "MaCB";
            cbGiangVien.DataSource = dt;
            cbGiangVien.SelectedIndex = -1;

        }

        private void btnThemTacGia_Click(object sender, EventArgs e)
        {

            if (cbGiangVien.SelectedIndex < 0 || cbGiangVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn giảng viên");
                return;
            }


            if (dgvGiaoTrinh.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bôi đen giáo trình");
                return;
            }


            if (string.IsNullOrWhiteSpace(txtVaiTro.Text))
            {
                MessageBox.Show("Vui lòng nhập vai trò");
                return;
            }


            string maGTrinh = dgvGiaoTrinh.SelectedRows[0]
                                .Cells["colMaGT"].Value.ToString();

            string maCB = cbGiangVien.SelectedValue.ToString().Trim();


            using SqlConnection conn = new SqlConnection(connStr);
            string sql = @"INSERT INTO GiaoTrinh_TacGia
                   (MaGTrinh, MaCB, VaiTro, TyLeDongGop)
                   VALUES (@MaGTrinh,@MaCB,@VaiTro,@TyLe)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaGTrinh", maGTrinh);
            cmd.Parameters.AddWithValue("@MaCB", maCB);
            cmd.Parameters.AddWithValue("@VaiTro", txtVaiTro.Text.Trim());
            cmd.Parameters.AddWithValue("@TyLe", numTyLe.Value);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiaoTrinh();

            MessageBox.Show("Đã thêm tác giả");
        }


        private void btnLuuTienDo_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            conn.Open();

            string checkSql = "SELECT COUNT(*) FROM GiaoTrinh WHERE MaGTrinh=@Ma";
            SqlCommand checkCmd = new SqlCommand(checkSql, conn);
            checkCmd.Parameters.AddWithValue("@Ma", txtMaGT.Text);

            int count = (int)checkCmd.ExecuteScalar();

            if (count == 0)
            {
                MessageBox.Show("Giáo trình chưa tồn tại");
                return;
            }

            string sql = @"IF EXISTS (SELECT 1 FROM GiaoTrinh_TienDo WHERE MaGTrinh=@Ma)
    UPDATE GiaoTrinh_TienDo SET
        GiaoNhiemVu=@A, BienSoanNoiDung=@B, ThamDinhNoiDung=@C,
        GopYPhanBien=@D, SuaNoiDungThamDinh=@E, InAnPhatHanh=@F
    WHERE MaGTrinh=@Ma
    ELSE
    INSERT INTO GiaoTrinh_TienDo
    VALUES (@Ma,@A,@B,@C,@D,@E,@F)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", txtMaGT.Text);
            cmd.Parameters.AddWithValue("@A", chkGiaoNV.Checked);
            cmd.Parameters.AddWithValue("@B", chkBienSoan.Checked);
            cmd.Parameters.AddWithValue("@C", chkThamDinh.Checked);
            cmd.Parameters.AddWithValue("@D", chkGopY.Checked);
            cmd.Parameters.AddWithValue("@E", chkSuaND.Checked);
            cmd.Parameters.AddWithValue("@F", chkInAn.Checked);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Đã lưu tiến độ");
        }


        void LoadTacGia()
        {
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabGiaoTrinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabGiaoTrinh.SelectedTab == tabThongTinGT)
            {
                LoadGiaoTrinh();
            }
            else if (tabGiaoTrinh.SelectedTab == tabTacGia)
            {
                LoadTacGia();
            }
        }

        private void dgvGiaoTrinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaGT.Text = dgvGiaoTrinh.Rows[e.RowIndex]
                .Cells["MaGTrinh"].Value.ToString();

            LoadTacGia();
        }

    }
}
