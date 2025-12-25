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
    public partial class FrmKeHoachNCKH : Form
    {
        public FrmKeHoachNCKH()
        {
            InitializeComponent();
        }

        private void FrmKeHoachNCKH_Load(object sender, EventArgs e)
        {
            LoadDeTai();
            LoadNhiemVu();
        }

        void LoadDeTai()
        {
            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
                       Database=NigeriaBasketballAssociation;
                       Trusted_Connection=True;
                       TrustServerCertificate=True;";

            string sql = "SELECT MaDT, TenDeTai FROM DeTaiNCKH";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboDeTai.DataSource = dt;
                cboDeTai.DisplayMember = "TenDeTai";
                cboDeTai.ValueMember = "MaDT";
            }
        }

        void LoadNhiemVu()
        {
            if (cboDeTai.SelectedValue == null) return;

            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
                       Database=NigeriaBasketballAssociation;
                       Trusted_Connection=True;
                       TrustServerCertificate=True;";

            string sql = @"SELECT 
                MaNhiemVu,
                NoiDung,
                KetQuaCanDat,
                ThoiGianBatDau,
                ThoiHanHoanThanh,
                TrangThai
                   FROM NhiemVuDeTai
                   WHERE MaDT = @MaDT";


            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDT", SqlDbType.VarChar, 20)
                               .Value = cboDeTai.SelectedValue.ToString();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNhiemVu.DataSource = dt;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
           Database=NigeriaBasketballAssociation;
           Trusted_Connection=True;
           TrustServerCertificate=True;";

            string sql = @"INSERT INTO NhiemVuNCKH
        (MaDT, NoiDung, KetQuaCanDat, ThoiGianBatDau, ThoiHanHoanThanh, TinhTrang)
        VALUES (@MaDT, @NoiDung, @KetQua, @BatDau, @KetThuc, N'Chưa triển khai')";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDT", cboDeTai.SelectedValue);
                cmd.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text);
                cmd.Parameters.AddWithValue("@KetQua", txtKetQua.Text);
                cmd.Parameters.AddWithValue("@BatDau", dtBatDau.Value.Date);
                cmd.Parameters.AddWithValue("@KetThuc", dtKetThuc.Value.Date);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadNhiemVu();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (dgvNhiemVu.CurrentRow == null) return;

            int maNhiemVu = Convert.ToInt32(
                dgvNhiemVu.CurrentRow.Cells["MaNhiemVu"].Value);

            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
           Database=NigeriaBasketballAssociation;
           Trusted_Connection=True;
           TrustServerCertificate=True;";

            string sql = @"UPDATE NhiemVuNCKH
           SET NoiDung = @NoiDung,
               KetQuaCanDat = @KetQua,
               ThoiGianBatDau = @BatDau,
               ThoiHanHoanThanh = @KetThuc
           WHERE MaNhiemVu = @MaNV";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text);
                cmd.Parameters.AddWithValue("@KetQua", txtKetQua.Text);
                cmd.Parameters.AddWithValue("@BatDau", dtBatDau.Value.Date);
                cmd.Parameters.AddWithValue("@KetThuc", dtKetThuc.Value.Date);
                cmd.Parameters.AddWithValue("@MaNV", maNhiemVu);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadNhiemVu();
        }

        private void cboDeTai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNhiemVu();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

