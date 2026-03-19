using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class SanPhamForm : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id;

        string imagesFolder = Path.Combine(Application.StartupPath, "Images");

        ImageList imageList = new ImageList();

        public SanPhamForm()
        {
            InitializeComponent();

            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            imageList.ImageSize = new Size(64, 64);
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            cboLoaiSanPham.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void LayLoaiSanPham()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPhams.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }

        private void LayHangSanXuat()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        private void SanPhamForm_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiSanPham();
            LayHangSanXuat();

            dataGridView.AutoGenerateColumns = false;

            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPhams.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPhams.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuats.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;

            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID");

            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID");


            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", false, DataSourceUpdateMode.Never);

            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                e.Value = Path.Combine(imagesFolder, e.Value.ToString());
            };
            picHinhAnh.DataBindings.Add(hinhAnh);

            dataGridView.DataSource = bindingSource;
        }

        private void NapImageList(dynamic list)
        {
            imageList.Images.Clear();

            foreach (var sp in list)
            {
                if (!string.IsNullOrEmpty(sp.HinhAnh))
                {
                    string path = Path.Combine(imagesFolder, sp.HinhAnh);
                    if (File.Exists(path))
                        imageList.Images.Add(Image.FromFile(path));
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            cboLoaiSanPham.SelectedIndex = -1;
            cboHangSanXuat.SelectedIndex = -1;
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (numSoLuong.Value <= 0 || (int)numDonGia.Value <= 0)
            {
                MessageBox.Show("Số lượng và đơn giá phải > 0");
                return;
            }

            if (xuLyThem)
            {
                SanPham sp = new SanPham();

                sp.TenSanPham = txtTenSanPham.Text;
                sp.MoTa = txtMoTa.Text;
                sp.SoLuong = (int)numSoLuong.Value;
                sp.DonGia = (int)numDonGia.Value;

                sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;

                context.SanPhams.Add(sp);
            }
            else
            {
                SanPham sp = context.SanPhams.Find(id);

                if (sp != null)
                {
                    sp.TenSanPham = txtTenSanPham.Text;
                    sp.MoTa = txtMoTa.Text;
                    sp.SoLuong = (int)numSoLuong.Value;
                    sp.DonGia = (int)numDonGia.Value;

                    sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                    sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                }
            }

            context.SaveChanges();
            SanPhamForm_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

            var sp = context.SanPhams.Find(id);

            if (sp != null)
            {
                context.SanPhams.Remove(sp);
                context.SaveChanges();
            }

            SanPhamForm_Load(sender, e);
        }

        // ===== CHỌN ẢNH =====

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image|*.jpg;*.png;*.jpeg";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string name = Guid.NewGuid() + Path.GetExtension(dlg.FileName);
                string savePath = Path.Combine(imagesFolder, name);

                File.Copy(dlg.FileName, savePath);

                picHinhAnh.Image = Image.FromFile(savePath);

                var sp = context.SanPhams.Find(id);
                if (sp != null)
                {
                    sp.HinhAnh = name;
                    context.SaveChanges();
                }
            }
        }

        // ===== XOAY ẢNH =====

        private void btnXoayTrai_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);
                picHinhAnh.Refresh();
            }
        }

        private void btnXoayPhai_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                picHinhAnh.Refresh();
            }
        }
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
        }
    }
}
