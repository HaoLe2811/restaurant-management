using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class BanAnControl
    {
        private DataGridView gridBanAn;
        private DataGridViewTextBoxColumn cotTenBan;
        private DataGridViewTextBoxColumn cotSucChua;
        private DataGridViewTextBoxColumn cotTrangThai;

        private void InitializeComponent()
        {
            this.gridBanAn = new DataGridView();
            this.cotTenBan = new DataGridViewTextBoxColumn();
            this.cotSucChua = new DataGridViewTextBoxColumn();
            this.cotTrangThai = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)this.gridBanAn).BeginInit();
            this.SuspendLayout();

            this.cotTenBan.Name = "cotTenBan";
            this.cotTenBan.HeaderText = "Tên bàn";
            this.cotTenBan.DataPropertyName = "TenBan";
            this.cotSucChua.Name = "cotSucChua";
            this.cotSucChua.HeaderText = "Sức chứa";
            this.cotSucChua.DataPropertyName = "SucChua";
            this.cotTrangThai.Name = "cotTrangThai";
            this.cotTrangThai.HeaderText = "Trạng thái";
            this.cotTrangThai.DataPropertyName = "TrangThai";

            this.gridBanAn.Name = "gridBanAn";
            this.gridBanAn.Dock = DockStyle.Fill;
            this.gridBanAn.ReadOnly = true;
            this.gridBanAn.AllowUserToAddRows = false;
            this.gridBanAn.BackgroundColor = Color.White;
            this.gridBanAn.BorderStyle = BorderStyle.None;
            this.gridBanAn.RowHeadersVisible = false;
            this.gridBanAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridBanAn.MultiSelect = false;
            this.gridBanAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBanAn.Columns.AddRange(new DataGridViewColumn[] {
                this.cotTenBan, this.cotSucChua, this.cotTrangThai
            });

            this.AutoScaleMode = AutoScaleMode.Font;
            this.Name = "BanAnControl";
            this.Size = new Size(680, 460);
            this.Controls.Add(this.gridBanAn);
            ((System.ComponentModel.ISupportInitialize)this.gridBanAn).EndInit();
            this.ResumeLayout(false);
        }
    }
}
