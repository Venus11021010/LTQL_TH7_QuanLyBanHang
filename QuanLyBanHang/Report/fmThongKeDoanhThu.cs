using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace QuanLyBanHang.Report
{
    public partial class fmThongKeDoanhThu : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DanhSachThongKeDataTable danhSachDoanhThuDataTable =
            new QLBHDataSet.DanhSachThongKeDataTable();

        string reportsFolder = Application.StartupPath
            .Replace("bin\\Debug\\net5.0-windows", "Reports");
        public fmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void fmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            var danhSachThongKe = context.HoaDon_ChiTiets.Select(r => new DanhSachThongKe
            {
                ID = r.ID,
                TenSanPham = r.SanPhams.TenSanPham,
                DonGia = r.DonGiaBan,
                SoLuong = r.SoLuongBan,
                ThanhTien = r.DonGiaBan * r.SoLuongBan,
                NgayLap = r.HoaDons.NgayLap
            }).ToList();

            danhSachDoanhThuDataTable.Clear();

            foreach (var row in danhSachThongKe)
            {
                danhSachDoanhThuDataTable.AddDanhSachThongKeRow(
                    row.ID,
                    row.TenSanPham,
                    row.DonGia,
                    row.SoLuong,
                    row.ThanhTien,
                    row.NgayLap
                );
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachDoanhThu";
            reportDataSource.Value = danhSachDoanhThuDataTable;

            reportViewer2.LocalReport.DataSources.Clear();
            reportViewer2.LocalReport.DataSources.Add(reportDataSource);

            reportViewer2.LocalReport.ReportPath =
                Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            reportViewer2.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer2.ZoomMode = ZoomMode.Percent;
            reportViewer2.ZoomPercent = 100;

            reportViewer2.RefreshReport();
        }

    }
    
}
