namespace QuanLyBanHang
{
    partial class frmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            button1 = new Button();
            button2 = new Button();
            btnFormHoaDon = new Button();
            btnSanPham = new Button();
            btnFormNhanVien = new Button();
            btnFormKhachHang = new Button();
            btnFormHangSanXuat = new Button();
            btnFormLoaiSanPham = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(btnFormHoaDon);
            groupBox1.Controls.Add(btnSanPham);
            groupBox1.Controls.Add(btnFormNhanVien);
            groupBox1.Controls.Add(btnFormKhachHang);
            groupBox1.Controls.Add(btnFormHangSanXuat);
            groupBox1.Controls.Add(btnFormLoaiSanPham);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(461, 301);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chọn form:";
            // 
            // button1
            // 
            button1.Location = new Point(232, 208);
            button1.Name = "button1";
            button1.Size = new Size(218, 54);
            button1.TabIndex = 7;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(8, 208);
            button2.Name = "button2";
            button2.Size = new Size(218, 54);
            button2.TabIndex = 6;
            button2.Text = "Khách Hàng";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnFormHoaDon
            // 
            btnFormHoaDon.Location = new Point(232, 148);
            btnFormHoaDon.Name = "btnFormHoaDon";
            btnFormHoaDon.Size = new Size(218, 54);
            btnFormHoaDon.TabIndex = 5;
            btnFormHoaDon.Text = "Hóa Đơn";
            btnFormHoaDon.UseVisualStyleBackColor = true;
            btnFormHoaDon.Click += btnFormHoaDon_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.Location = new Point(232, 88);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(218, 54);
            btnSanPham.TabIndex = 4;
            btnSanPham.Text = "Sản Phẩm";
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // btnFormNhanVien
            // 
            btnFormNhanVien.Location = new Point(232, 28);
            btnFormNhanVien.Name = "btnFormNhanVien";
            btnFormNhanVien.Size = new Size(218, 54);
            btnFormNhanVien.TabIndex = 3;
            btnFormNhanVien.Text = "Nhân Viên";
            btnFormNhanVien.UseVisualStyleBackColor = true;
            btnFormNhanVien.Click += btnFormNhanVien_Click;
            // 
            // btnFormKhachHang
            // 
            btnFormKhachHang.Location = new Point(8, 148);
            btnFormKhachHang.Name = "btnFormKhachHang";
            btnFormKhachHang.Size = new Size(218, 54);
            btnFormKhachHang.TabIndex = 2;
            btnFormKhachHang.Text = "Khách Hàng";
            btnFormKhachHang.UseVisualStyleBackColor = true;
            btnFormKhachHang.Click += btnFormKhachHang_Click;
            // 
            // btnFormHangSanXuat
            // 
            btnFormHangSanXuat.Location = new Point(8, 88);
            btnFormHangSanXuat.Name = "btnFormHangSanXuat";
            btnFormHangSanXuat.Size = new Size(218, 54);
            btnFormHangSanXuat.TabIndex = 1;
            btnFormHangSanXuat.Text = "Hãng Sản Xuất";
            btnFormHangSanXuat.UseVisualStyleBackColor = true;
            btnFormHangSanXuat.Click += btnFormHangSanXuat_Click;
            // 
            // btnFormLoaiSanPham
            // 
            btnFormLoaiSanPham.Location = new Point(8, 28);
            btnFormLoaiSanPham.Name = "btnFormLoaiSanPham";
            btnFormLoaiSanPham.Size = new Size(218, 54);
            btnFormLoaiSanPham.TabIndex = 0;
            btnFormLoaiSanPham.Text = "Loại Sản Phẩm";
            btnFormLoaiSanPham.UseVisualStyleBackColor = true;
            btnFormLoaiSanPham.Click += btnFormLoaiSanPham_Click;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(481, 341);
            Controls.Add(groupBox1);
            Name = "frmMenu";
            Text = "Menu";
            Load += frmMenu_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnFormHoaDon;
        private Button btnSanPham;
        private Button btnFormNhanVien;
        private Button btnFormKhachHang;
        private Button btnFormHangSanXuat;
        private Button btnFormLoaiSanPham;
        private Button button1;
        private Button button2;
    }
}