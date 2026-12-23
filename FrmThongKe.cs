using System;
using System.IO;
using System.Windows.Forms;
using Covid19.BLL;
using Microsoft.Reporting.WinForms;

namespace Covid19.GUI
{
    public partial class FrmThongKe : Form
    {
        private readonly TinhTrangBLL tinhTrangBLL =
            new TinhTrangBLL();

        private readonly BenhNhanBLL benhNhanBLL =
            new BenhNhanBLL();

        private readonly ReportViewer reportViewer =
            new ReportViewer();

        public FrmThongKe()
        {
            InitializeComponent();

            reportViewer.Dock = DockStyle.Fill;
            reportViewer.ProcessingMode = ProcessingMode.Local;

            pnlBaoCao.Controls.Add(reportViewer);

            Load += FrmThongKe_Load;
            btnTimKiem.Click += btnTimKiem_Click;
        }

        private void FrmThongKe_Load(
            object? sender, EventArgs e)
        {
            LoadTinhTrang();
        }

        private void LoadTinhTrang()
        {
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";

            cboTinhTrang.DataSource =
                tinhTrangBLL.GetAll();

            if (cboTinhTrang.Items.Count > 0)
            {
                cboTinhTrang.SelectedIndex = 0;
            }
        }

        private void btnTimKiem_Click(
            object? sender, EventArgs e)
        {
            try
            {
                if (cboTinhTrang.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn tình trạng!");

                    return;
                }

                int maTT = Convert.ToInt32(
                    cboTinhTrang.SelectedValue);

                var danhSach =
                    benhNhanBLL.ThongKeTheoTinhTrang(maTT);

                string duongDan = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Reports",
                    "ThongKeBenhNhan.rdlc");

                reportViewer.Reset();

                reportViewer.ProcessingMode =
                    ProcessingMode.Local;

                reportViewer.LocalReport.ReportPath =
                    duongDan;

                reportViewer.LocalReport.DataSources.Clear();

                ReportDataSource dataSource =
                    new ReportDataSource(
                        "DataSetBenhNhan",
                        danhSach);

                reportViewer.LocalReport.DataSources.Add(
                    dataSource);

                ReportParameter parameter =
                    new ReportParameter(
                        "TinhTrang",
                        cboTinhTrang.Text);

                reportViewer.LocalReport.SetParameters(
                    parameter);

                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Lỗi báo cáo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}