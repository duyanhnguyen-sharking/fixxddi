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
    public partial class FrmTrangChu : Form
    {
        public FrmTrangChu()
        {
            InitializeComponent();
        }
       


        private void FrmTrangChu_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
        private void lblThoat_Click(object sender, EventArgs e)
        {
            FrmChaoMung frm = new FrmChaoMung();
            frm.Show();
            this.Hide();

        }

        private void FrmTrangChu_Load(object sender, EventArgs e)
        {
            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
        }
        private void lblQuanLyCanBo_Click(object sender, EventArgs e)
        {
            FrmGiangVien frm = new FrmGiangVien();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void lblGiaoTrinhTaiLieu_Click(object sender, EventArgs e)
        {
            FrmGiaoTrinh frm = new FrmGiaoTrinh();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void lblCongBoKhoaHoc_Click(object sender, EventArgs e)
        {
            FrmCongBoKhoaHoc frm = new FrmCongBoKhoaHoc();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void lblSangCheVanBang_Click(object sender, EventArgs e)
        {
            FrmSangChe frm = new FrmSangChe();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            DeTaiNCKH frm = new DeTaiNCKH();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void lblThongKeBaoCao_Click(object sender, EventArgs e)
        {
            FrmThongKeBaoCao frm = new FrmThongKeBaoCao();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void lblTongHopGioNCKH_Click(object sender, EventArgs e)
        {

        }

        private void lblGiaHanNhiemVu_Click(object sender, EventArgs e)
        {
            FrmGiaHanNhiemVu frm = new FrmGiaHanNhiemVu();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void lblHoidongdanhgia_Click(object sender, EventArgs e)
        {
            FrmHoiDongDanhGia frm = new FrmHoiDongDanhGia();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void lblNhiemVu_Click(object sender, EventArgs e)
        {
            FrmKeHoachNCKH frm = new FrmKeHoachNCKH();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
    }
}
