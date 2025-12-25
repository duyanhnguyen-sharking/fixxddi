using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System.IO;
using OfficeOpenXml.Style;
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
    public partial class FrmThongKeBaoCao : Form
    {
        string connStr =
@"Server=LAPTOP-GSBALD78\SQLEXPRESS;
Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";
        public FrmThongKeBaoCao()
        {
            InitializeComponent();
        }

        private void FrmThongKeBaoCao_Load(object sender, EventArgs e)
        {
            LoadNamDangKy();
            LoadThongKeTong();
            LoadDanhSachDeTai();
        }
        void LoadNamDangKy()
        {
            cbNam.Items.Clear();
            cbNam.Items.Add("Tất cả");

            for (int i = 2020; i <= DateTime.Now.Year; i++)
                cbNam.Items.Add(i);

            cbNam.SelectedIndex = 0;
        }
        void LoadThongKeTong()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"SELECT
    COUNT(*) AS TongDeTai,
    ISNULL(SUM(TongGioKhoaHoc),0) AS TongGio,
    COUNT(DISTINCT ChuNhiemDT) AS TongChuNhiem
FROM DeTaiNCKH";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                lblTongDeTai.Text = dt.Rows[0]["TongDeTai"].ToString();
                lblTongGio.Text = dt.Rows[0]["TongGio"].ToString();
                lblChuNhiem.Text = dt.Rows[0]["TongChuNhiem"].ToString();
            }
        }
        /*
        void LoadDanhSachDeTai()
        {
        }
        */
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachDeTai();
        }

        void LoadDanhSachDeTai()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
SELECT
    MaDT,
    TenDeTai,
    DonViChuTri,
    ChuNhiemDT,
    NamDangKy,
    CapNhiemVu,
    ThoiGianThucHien,
    TongGioKhoaHoc
FROM DeTaiNCKH";

            if (cbNam.SelectedIndex > 0)
                sql += " WHERE NamDangKy = @Nam";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            if (cbNam.SelectedIndex > 0)
                da.SelectCommand.Parameters.AddWithValue("@Nam", cbNam.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvThongKe.DataSource = dt;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cbNam.SelectedIndex = 0;
            LoadThongKeTong();
            LoadDanhSachDeTai();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dgvThongKe.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!");
                return;
            }

            // ⚠️ BẮT BUỘC cho EPPlus 7+
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "ThongKe_NCKH.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (var package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("BÁO CÁO NCKH");

                    int row = 1;
                    ws.Cells[row, 1].Value = "BÁO CÁO THỐNG KÊ NCKH";
                    ws.Cells[row, 1, row, dgvThongKe.Columns.Count].Merge = true;
                    ws.Cells[row, 1].Style.Font.Size = 18;
                    ws.Cells[row, 1].Style.Font.Bold = true;
                    ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    row += 2;
                    ws.Cells[row, 1].Value = "Tổng đề tài:";
                    ws.Cells[row, 2].Value = lblTongDeTai.Text;
                    ws.Cells[row + 1, 1].Value = "Tổng giờ NCKH:";
                    ws.Cells[row + 1, 2].Value = lblTongGio.Text;
                    ws.Cells[row + 2, 1].Value = "Năm:";
                    ws.Cells[row + 2, 2].Value = cbNam.Text;
                    ws.Cells[row, 1, row + 2, 1].Style.Font.Bold = true;
                    row += 4;
                    for (int i = 0; i < dgvThongKe.Columns.Count; i++)
                    {
                        ws.Cells[row, i + 1].Value = dgvThongKe.Columns[i].HeaderText;
                        ws.Cells[row, i + 1].Style.Font.Bold = true;
                        ws.Cells[row, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[row, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        ws.Cells[row, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }
                    row++;
                    foreach (DataGridViewRow dgvr in dgvThongKe.Rows)
                    {
                        if (dgvr.IsNewRow) continue;

                        for (int i = 0; i < dgvThongKe.Columns.Count; i++)
                        {
                            ws.Cells[row, i + 1].Value = dgvr.Cells[i].Value?.ToString();
                            ws.Cells[row, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }
                        row++;
                    }
                    ws.Cells.AutoFitColumns();
                    File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                }

                MessageBox.Show("Xuất báo cáo Excel thành công!");
            }
        }
    }
}
