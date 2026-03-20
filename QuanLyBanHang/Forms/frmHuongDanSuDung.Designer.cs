namespace QuanLyBanHang.Forms
{
    partial class frmHuongDanSuDung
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
            helpProvider1 = new HelpProvider();
            SuspendLayout();
            // 
            // helpProvider1
            // 
            helpProvider1.HelpNamespace = "D:\\ChieuAnh\\UNI PACKAGE\\2025-2026\\LTQL\\QuanLyBanHang-TH08-10-LTQL-DTH235603-BuiNguyenChieuAnh\\QuanLyBanHang\\nhanvien.html";
            // 
            // frmHuongDanSuDung
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(871, 531);
            Name = "frmHuongDanSuDung";
            Text = "Hướng dẫn sử dụng";
            Load += frmHuongDanSuDung_Load;
            ResumeLayout(false);
        }

        #endregion

        private HelpProvider helpProvider1;
    }
}