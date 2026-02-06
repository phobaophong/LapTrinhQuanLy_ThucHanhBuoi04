using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class frmSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyTimKiem = false;
        bool xuLySua = false;
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã sản phẩm (dùng cho Sửa và Xóa)
        string hinhAnhTam = "";
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net5.0-windows", "Images");

        public frmSanPham()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;
            btnDoiAnh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            //btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        public static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Chuyển về chữ thường
            text = text.ToLower().Trim();

            // Bỏ dấu tiếng Việt
            string normalized = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();

            foreach (char c in normalized)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
                    != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            text = sb.ToString().Normalize(NormalizationForm.FormC);

            // Xóa ký tự đặc biệt
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");

            // Đổi khoảng trắng thành dấu -
            text = Regex.Replace(text, @"\s+", "-").Trim('-');

            return text;
        }
        public void LayLoaiSanPhamVaoComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }
        public void LayHangSanXuatVaoComboBox()
        {
            // Tương tự LayLoaiSanPhamVaoComboBox()
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                MoTa = r.MoTa,
                HinhAnh = r.HinhAnh
            }).ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;
            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", false, DataSourceUpdateMode.Never);

            // Tương tự đối với cboHangSanXuat
            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID", false, DataSourceUpdateMode.Never);

            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", false, DataSourceUpdateMode.Never);

            // Tương tự đối với txtMoTa
            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);

            // Tương tự đối với numDonGia
            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value != null && !string.IsNullOrEmpty(e.Value.ToString()))
                {
                    e.Value = Path.Combine(imagesFolder, e.Value.ToString());
                }
                else
                {
                    e.Value = null; // hoặc ảnh mặc định
                }
            };
            picHinhAnh.DataBindings.Add(hinhAnh);
            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            xuLyThem = true;
            xuLyTimKiem = false;
            xuLySua = false;
            BatTatChucNang(true);
            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            xuLyTimKiem = false;
            xuLySua = true;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {

            if (xuLyTimKiem)
            {
                // ================= TÌM KIẾM =================
                var query = context.SanPham.AsQueryable();

                // Tìm theo tên sản phẩm
                if (!string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                {
                    query = query.Where(sp => sp.TenSanPham.Contains(txtTenSanPham.Text));
                }

                // Lọc theo hãng sản xuất
                if (cboHangSanXuat.SelectedValue != null)
                {
                    int hangID = (int)cboHangSanXuat.SelectedValue;
                    query = query.Where(sp => sp.HangSanXuatID == hangID);
                }

                // Lọc theo loại sản phẩm
                if (cboLoaiSanPham.SelectedValue != null)
                {
                    int loaiID = (int)cboLoaiSanPham.SelectedValue;
                    query = query.Where(sp => sp.LoaiSanPhamID == loaiID);
                }

                // Hiển thị kết quả lên DataGridView
                dataGridView.DataSource = query.ToList();
            }
            else if (string.IsNullOrWhiteSpace(cboLoaiSanPham.Text))
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    SanPham sp = new SanPham();

                    sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                    sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                    sp.TenSanPham = txtTenSanPham.Text;
                    sp.DonGia = (int)numDonGia.Value;
                    sp.SoLuong = (int)numSoLuong.Value;
                    sp.HinhAnh = picHinhAnh.ImageLocation;
                    sp.MoTa = txtMoTa.Text;

                    context.SanPham.Add(sp);
                    context.SaveChanges();
                    frmSanPham_Load(sender, e);
                }
                else if (xuLySua)
                {
                    SanPham sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                        sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                        sp.TenSanPham = txtTenSanPham.Text;
                        sp.DonGia = (int)numDonGia.Value;
                        sp.SoLuong = (int)numSoLuong.Value;
                        sp.HinhAnh = picHinhAnh.ImageLocation;
                        sp.MoTa = txtMoTa.Text;

                        context.SaveChanges();
                        frmSanPham_Load(sender, e);
                    }
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa sản phẩm " + txtTenSanPham.Text + "?", "Xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                }
                context.SaveChanges();
                frmSanPham_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {

            frmSanPham_Load(sender, e);

        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh sản phẩm";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                string ext = Path.GetExtension(openFileDialog.FileName);
                string tenAnh = GenerateSlug(fileName) + ext;

                string fileSavePath = Path.Combine(imagesFolder, tenAnh);
                File.Copy(openFileDialog.FileName, fileSavePath, true);

                picHinhAnh.ImageLocation = fileSavePath;

                if (xuLyThem)
                {
                    hinhAnhTam = tenAnh;
                }
                else if (xuLySua)
                {
                    id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
                    SanPham sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        sp.HinhAnh = tenAnh;
                        context.SaveChanges();
                    }
                }
            }


        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh")
            {
                if (e.Value == null || string.IsNullOrEmpty(e.Value.ToString()))
                {
                    e.Value = null;
                    return;
                }

                string imagePath = Path.Combine(imagesFolder, e.Value.ToString());

                if (!File.Exists(imagePath))
                {
                    e.Value = null;
                    return;
                }

                // ĐỌC FILE KHÔNG LOCK
                byte[] bytes = File.ReadAllBytes(imagePath);

                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    using (Image img = Image.FromStream(ms))
                    {
                        e.Value = new Bitmap(img, 24, 24);
                    }
                }
            }
        }


        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            xuLyTimKiem = true;
            xuLyThem = false;
            xuLySua = false;
            BatTatChucNang(true);
            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;

            txtTenSanPham.Focus();

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXoayAnh_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image == null || string.IsNullOrEmpty(picHinhAnh.ImageLocation))
            {
                MessageBox.Show("Chưa có hình ảnh để xoay!", "Thông báo");
                return;
            }

            string path = picHinhAnh.ImageLocation;

            // 1️⃣ Đọc file ảnh vào byte[] (KHÔNG LOCK)
            byte[] imageBytes = File.ReadAllBytes(path);

            Bitmap bmp;
            using (var ms = new MemoryStream(imageBytes))
            {
                bmp = new Bitmap(ms);
            }

            // 2️⃣ Xoay ảnh
            bmp.RotateFlip(RotateFlipType.Rotate90FlipNone);

            // 3️⃣ Giải phóng PictureBox
            picHinhAnh.Image?.Dispose();
            picHinhAnh.Image = null;

            // 4️⃣ Ghi đè file
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                bmp.Save(fs, ImageFormat.Png); // hoặc ImageFormat.Jpeg
            }

            // 5️⃣ Hiển thị lại
            picHinhAnh.Image = new Bitmap(bmp);
            bmp.Dispose();
        }
    }
}
