using QuanLyBanHang.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {

        }

        private void btnFormLoaiSanPham_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLoaiSanPham frm = new frmLoaiSanPham();
            frm.ShowDialog();
            this.Show();
        }

        private void btnFormHangSanXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmHangSanXuat frm = new frmHangSanXuat();
            frm.ShowDialog();
            this.Show();
        }

        private void btnFormKhachHang_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmKhachHang frm = new frmKhachHang();
            frm.ShowDialog();
            this.Show();
        }

        private void btnFormNhanVien_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNhanVien frm = new frmNhanVien();
            frm.ShowDialog();
            this.Show();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSanPham frm = new frmSanPham();
            frm.ShowDialog();
            this.Show();
        }

        private void btnFormHoaDon_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmHoaDon frm = new frmHoaDon();    
            frm.ShowDialog();
            this.Show();
        }
    }
}
