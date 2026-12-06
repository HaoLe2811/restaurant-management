using System.Collections.Generic;
using System.Windows.Forms;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class BanAnControl : UserControl
    {
        public BanAnControl()
        {
            InitializeComponent();
        }

        public BanAnControl(List<BanAnDTO> danhSachBan) : this()
        {
            gridBanAn.AutoGenerateColumns = false;
            gridBanAn.DataSource = danhSachBan;
        }
    }
}
