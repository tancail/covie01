using System.Drawing;
using System.Windows.Forms;

namespace Covid19.GUI
{
    partial class FrmThongKe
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
            grpThongKe = new GroupBox();
            lblTinhTrang = new Label();
            cboTinhTrang = new ComboBox();
            btnTimKiem = new Button();
            pnlBaoCao = new Panel();
            grpThongKe.SuspendLayout();
            SuspendLayout();
            // 
            // grpThongKe
            // 
            grpThongKe.Controls.Add(lblTinhTrang);
            grpThongKe.Controls.Add(cboTinhTrang);
            grpThongKe.Controls.Add(btnTimKiem);
            grpThongKe.Location = new Point(220, 12);
            grpThongKe.Name = "grpThongKe";
            grpThongKe.Size = new Size(430, 120);
            grpThongKe.TabIndex = 0;
            grpThongKe.TabStop = false;
            grpThongKe.Text = "Thống kê theo tình trạng";
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(45, 37);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(78, 20);
            lblTinhTrang.TabIndex = 0;
            lblTinhTrang.Text = "Tình Trạng";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(155, 32);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(260, 28);
            cboTinhTrang.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(155, 75);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(110, 32);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // pnlBaoCao
            // 
            pnlBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBaoCao.BackColor = Color.White;
            pnlBaoCao.BorderStyle = BorderStyle.FixedSingle;
            pnlBaoCao.Location = new Point(70, 145);
            pnlBaoCao.Name = "pnlBaoCao";
            pnlBaoCao.Size = new Size(750, 387);
            pnlBaoCao.TabIndex = 1;
            // 
            // FrmThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 566);
            Controls.Add(grpThongKe);
            Controls.Add(pnlBaoCao);
            Name = "FrmThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê";
            grpThongKe.ResumeLayout(false);
            grpThongKe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongKe;
        private Label lblTinhTrang;
        private ComboBox cboTinhTrang;
        private Button btnTimKiem;
        private Panel pnlBaoCao;
    }
}