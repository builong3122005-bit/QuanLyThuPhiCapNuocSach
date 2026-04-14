namespace Report
{
    partial class HoaDonReport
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
            this.crystalReportViewer_Hoadon = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crystalReportViewer_Hoadon
            // 
            this.crystalReportViewer_Hoadon.ActiveViewIndex = -1;
            this.crystalReportViewer_Hoadon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer_Hoadon.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer_Hoadon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer_Hoadon.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer_Hoadon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.crystalReportViewer_Hoadon.Name = "crystalReportViewer_Hoadon";
            this.crystalReportViewer_Hoadon.Size = new System.Drawing.Size(1109, 851);
            this.crystalReportViewer_Hoadon.TabIndex = 0;
            this.crystalReportViewer_Hoadon.ToolPanelWidth = 225;
            this.crystalReportViewer_Hoadon.Load += new System.EventHandler(this.crystalReportViewer_Hoadon_Load);
            // 
            // HoaDonReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1109, 851);
            this.Controls.Add(this.crystalReportViewer_Hoadon);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "HoaDonReport";
            this.Text = "HoaDonReport";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.HoaDonReport_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer_Hoadon;
    }
}