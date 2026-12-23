using System.Drawing;
using System.Windows.Forms;

namespace Covid19.GUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            lblTieuDe = new Label();
            grpBenhNhan = new GroupBox();
            lblMaBN = new Label();
            txtMaBN = new TextBox();
            lblTenBN = new Label();
            txtTenBN = new TextBox();
            lblTinhTrang = new Label();
            cboTinhTrang = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            lblLayNhiemTu = new Label();
            cboLayNhiemTu = new ComboBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            dgvBenhNhan = new DataGridView();
            menuStrip1.SuspendLayout();
            grpBenhNhan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1000, 28);
            menuStrip1.TabIndex = 0;
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuThoat });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(93, 24);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.ShortcutKeys = Keys.Control | Keys.R;
            mnuThongKe.Size = new Size(206, 26);
            mnuThongKe.Text = "Thống Kê";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(206, 26);
            mnuThoat.Text = "Thoát";
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Arial", 20F);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(80, 38);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(835, 45);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpBenhNhan
            // 
            grpBenhNhan.Controls.Add(lblMaBN);
            grpBenhNhan.Controls.Add(txtMaBN);
            grpBenhNhan.Controls.Add(lblTenBN);
            grpBenhNhan.Controls.Add(txtTenBN);
            grpBenhNhan.Controls.Add(lblTinhTrang);
            grpBenhNhan.Controls.Add(cboTinhTrang);
            grpBenhNhan.Controls.Add(lblGhiChu);
            grpBenhNhan.Controls.Add(txtGhiChu);
            grpBenhNhan.Controls.Add(lblLayNhiemTu);
            grpBenhNhan.Controls.Add(cboLayNhiemTu);
            grpBenhNhan.Location = new Point(12, 111);
            grpBenhNhan.Name = "grpBenhNhan";
            grpBenhNhan.Size = new Size(343, 399);
            grpBenhNhan.TabIndex = 2;
            grpBenhNhan.TabStop = false;
            grpBenhNhan.Text = "Thông tin bệnh nhân";
            // 
            // lblMaBN
            // 
            lblMaBN.AutoSize = true;
            lblMaBN.Location = new Point(15, 40);
            lblMaBN.Name = "lblMaBN";
            lblMaBN.Size = new Size(54, 20);
            lblMaBN.TabIndex = 0;
            lblMaBN.Text = "Mã BN";
            // 
            // txtMaBN
            // 
            txtMaBN.Location = new Point(104, 33);
            txtMaBN.Name = "txtMaBN";
            txtMaBN.Size = new Size(210, 27);
            txtMaBN.TabIndex = 1;
            // 
            // lblTenBN
            // 
            lblTenBN.AutoSize = true;
            lblTenBN.Location = new Point(15, 85);
            lblTenBN.Name = "lblTenBN";
            lblTenBN.Size = new Size(56, 20);
            lblTenBN.TabIndex = 2;
            lblTenBN.Text = "Tên BN";
            // 
            // txtTenBN
            // 
            txtTenBN.Location = new Point(104, 85);
            txtTenBN.Name = "txtTenBN";
            txtTenBN.Size = new Size(210, 27);
            txtTenBN.TabIndex = 3;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(15, 130);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(78, 20);
            lblTinhTrang.TabIndex = 4;
            lblTinhTrang.Text = "Tình Trạng";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(104, 127);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(210, 28);
            cboTinhTrang.TabIndex = 5;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(15, 175);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(60, 20);
            lblGhiChu.TabIndex = 6;
            lblGhiChu.Text = "Ghi Chú";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(104, 172);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(210, 170);
            txtGhiChu.TabIndex = 7;
            // 
            // lblLayNhiemTu
            // 
            lblLayNhiemTu.AutoSize = true;
            lblLayNhiemTu.Location = new Point(15, 365);
            lblLayNhiemTu.Name = "lblLayNhiemTu";
            lblLayNhiemTu.Size = new Size(100, 20);
            lblLayNhiemTu.TabIndex = 8;
            lblLayNhiemTu.Text = "Lây Nhiễm Từ";
            // 
            // cboLayNhiemTu
            // 
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLayNhiemTu.FormattingEnabled = true;
            cboLayNhiemTu.Location = new Point(120, 361);
            cboLayNhiemTu.Name = "cboLayNhiemTu";
            cboLayNhiemTu.Size = new Size(210, 28);
            cboLayNhiemTu.TabIndex = 9;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(132, 525);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(100, 35);
            btnCapNhat.TabIndex = 3;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(242, 525);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 35);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // dgvBenhNhan
            // 
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.AllowUserToDeleteRows = false;
            dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenhNhan.ColumnHeadersHeight = 29;
            dgvBenhNhan.Location = new Point(368, 111);
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.RowHeadersWidth = 30;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.Size = new Size(585, 399);
            dgvBenhNhan.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 580);
            Controls.Add(menuStrip1);
            Controls.Add(lblTieuDe);
            Controls.Add(grpBenhNhan);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThoat);
            Controls.Add(dgvBenhNhan);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thông tin bệnh nhân";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpBenhNhan.ResumeLayout(false);
            grpBenhNhan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuThoat;

        private Label lblTieuDe;
        private GroupBox grpBenhNhan;

        private Label lblMaBN;
        private Label lblTenBN;
        private Label lblTinhTrang;
        private Label lblGhiChu;
        private Label lblLayNhiemTu;

        private TextBox txtMaBN;
        private TextBox txtTenBN;
        private TextBox txtGhiChu;

        private ComboBox cboTinhTrang;
        private ComboBox cboLayNhiemTu;

        private Button btnCapNhat;
        private Button btnThoat;

        private DataGridView dgvBenhNhan;

        private DataGridViewTextBoxColumn colMaBN;
        private DataGridViewTextBoxColumn colTenBN;
        private DataGridViewTextBoxColumn colTinhTrang;
        private DataGridViewTextBoxColumn colF;
    }
}