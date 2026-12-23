using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Covid19.BLL;

namespace Covid19.GUI
{
    public partial class Form1 : Form
    {
        private readonly TinhTrangBLL tinhTrangBLL =
            new TinhTrangBLL();

        private readonly BenhNhanBLL benhNhanBLL =
            new BenhNhanBLL();

        public Form1()
        {
            InitializeComponent();

            // Gắn sự kiện
            Load += Form1_Load;
            btnThoat.Click += btnThoat_Click;
            mnuThoat.Click += mnuThoat_Click;

            // Câu 4
            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;

            // Câu 5
            btnCapNhat.Click += btnCapNhat_Click;

            // Câu 6 - Menu Thống kê
            mnuThongKe.ShortcutKeys = Keys.Control | Keys.R;
            mnuThongKe.Click += mnuThongKe_Click;
        }

        // ================= CÂU 3 =================

        private void Form1_Load(
            object? sender, EventArgs e)
        {
            LoadTinhTrang();
            LoadLayNhiemTu();
            LoadBenhNhan();
            ResetForm();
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

        private void LoadLayNhiemTu()
        {
            var danhSach = benhNhanBLL.GetAll();

            List<string> maBenhNhan = new();

            maBenhNhan.Add("");

            foreach (var bn in danhSach)
            {
                maBenhNhan.Add(bn.MaBN);
            }

            cboLayNhiemTu.DataSource = maBenhNhan;
            cboLayNhiemTu.SelectedIndex = 0;
        }

        private void LoadBenhNhan()
        {
            dgvBenhNhan.DataSource = null;
            dgvBenhNhan.Columns.Clear();

            dgvBenhNhan.AutoGenerateColumns = false;
            dgvBenhNhan.ColumnHeadersVisible = true;
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.AllowUserToDeleteRows = false;
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.MultiSelect = false;

            dgvBenhNhan.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBenhNhan.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Cột mã bệnh nhân
            dgvBenhNhan.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colMaBN",
                    HeaderText = "Mã BN",
                    DataPropertyName = "MaBN",
                    FillWeight = 25
                });

            // Cột tên bệnh nhân
            dgvBenhNhan.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colTenBN",
                    HeaderText = "Tên BN",
                    DataPropertyName = "TenBN",
                    FillWeight = 40
                });

            // Cột tình trạng
            dgvBenhNhan.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colTinhTrang",
                    HeaderText = "Tình Trạng",
                    DataPropertyName = "TenTT",
                    FillWeight = 30
                });

            // Cột F
            dgvBenhNhan.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colF",
                    HeaderText = "F",
                    DataPropertyName = "F",
                    FillWeight = 15
                });

            dgvBenhNhan.DataSource =
                benhNhanBLL.GetDanhSachHienThi();

            dgvBenhNhan.ClearSelection();
        }

        // ================= CÂU 4 =================

        private void dgvBenhNhan_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            string? maBN = dgvBenhNhan
                .Rows[e.RowIndex]
                .Cells["colMaBN"]
                .Value?.ToString();

            if (string.IsNullOrEmpty(maBN))
            {
                return;
            }

            var bn = benhNhanBLL.GetAll()
                .FirstOrDefault(x => x.MaBN == maBN);

            if (bn == null)
            {
                return;
            }

            txtMaBN.Text = bn.MaBN;
            txtTenBN.Text = bn.TenBN;
            cboTinhTrang.SelectedValue = bn.MaTT;
            txtGhiChu.Text = bn.GhiChu ?? "";

            cboLayNhiemTu.SelectedItem =
                bn.BNTXG ?? "";

            if (cboLayNhiemTu.SelectedIndex == -1)
            {
                cboLayNhiemTu.SelectedIndex = 0;
            }
        }

        // ================= CÂU 5 =================

        private void btnCapNhat_Click(
            object? sender, EventArgs e)
        {
            try
            {
                string maBN = txtMaBN.Text.Trim();
                string tenBN = txtTenBN.Text.Trim();

                if (cboTinhTrang.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn tình trạng!");

                    return;
                }

                int maTT = Convert.ToInt32(
                    cboTinhTrang.SelectedValue);

                string ghiChu = txtGhiChu.Text.Trim();

                string bntxg =
                    cboLayNhiemTu.SelectedItem?
                    .ToString() ?? "";

                // Gọi BLL xử lý nghiệp vụ
                string ketQua = benhNhanBLL.CapNhat(
                    maBN,
                    tenBN,
                    maTT,
                    ghiChu,
                    bntxg);

                if (ketQua == "Cập nhật dữ liệu thành công!")
                {
                    MessageBox.Show(
                        ketQua,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Tải lại dữ liệu
                    LoadLayNhiemTu();
                    LoadBenhNhan();

                    // Đưa Form về mặc định
                    ResetForm();
                }
                else
                {
                    MessageBox.Show(
                        ketQua,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ================= CÂU 6 =================

        private void mnuThongKe_Click(
            object? sender, EventArgs e)
        {
            // Mở Form Thống kê
            using FrmThongKe frm = new FrmThongKe();

            frm.ShowDialog(this);
        }

        // ================= RESET FORM =================

        private void ResetForm()
        {
            txtMaBN.Clear();
            txtTenBN.Clear();
            txtGhiChu.Clear();

            if (cboTinhTrang.Items.Count > 0)
            {
                cboTinhTrang.SelectedIndex = 0;
            }

            if (cboLayNhiemTu.Items.Count > 0)
            {
                cboLayNhiemTu.SelectedIndex = 0;
            }

            dgvBenhNhan.ClearSelection();

            txtMaBN.Focus();
        }

        // ================= THOÁT =================

        private void btnThoat_Click(
            object? sender, EventArgs e)
        {
            Thoat();
        }

        private void mnuThoat_Click(
            object? sender, EventArgs e)
        {
            Thoat();
        }

        private void Thoat()
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn thoát chương trình không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}