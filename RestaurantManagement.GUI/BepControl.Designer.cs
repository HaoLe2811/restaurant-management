namespace RestaurantManagement.GUI
{
    partial class BepControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelTieuDe = new System.Windows.Forms.Label();
            this.flowDon = new System.Windows.Forms.FlowLayoutPanel();
            this.timerCapNhat = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // labelTieuDe
            //
            this.labelTieuDe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.labelTieuDe.Location = new System.Drawing.Point(18, 16);
            this.labelTieuDe.Name = "labelTieuDe";
            this.labelTieuDe.Size = new System.Drawing.Size(684, 38);
            this.labelTieuDe.Text = "Đơn cần chế biến";
            //
            // flowDon
            //
            this.flowDon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.flowDon.AutoScroll = true;
            this.flowDon.Location = new System.Drawing.Point(18, 60);
            this.flowDon.Name = "flowDon";
            this.flowDon.Size = new System.Drawing.Size(684, 506);
            //
            // timerCapNhat
            //
            this.timerCapNhat.Interval = 3000;
            this.timerCapNhat.Tick += new System.EventHandler(this.timerCapNhat_Tick);
            //
            // BepControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.labelTieuDe);
            this.Controls.Add(this.flowDon);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Name = "BepControl";
            this.Size = new System.Drawing.Size(720, 584);
            this.Load += new System.EventHandler(this.BepControl_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label labelTieuDe;
        private System.Windows.Forms.FlowLayoutPanel flowDon;
        private System.Windows.Forms.Timer timerCapNhat;
    }
}
