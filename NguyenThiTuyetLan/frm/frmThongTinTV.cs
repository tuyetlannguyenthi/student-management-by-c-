using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VoBaHoai_2122110571_Bai61.frm
{
    public partial class frmThongTinTV : Form
    {
        private frmMain mainForm;
        public frmThongTinTV(frmMain main)
        {
            InitializeComponent();
            mainForm = main;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Đảm bảo rằng tabControlMain không bị null
            if (mainForm.tabControlMain == null) return;

            // Loại bỏ TabPage "Thông tin thành viên"
            mainForm.tabControlMain.TabPages.RemoveByKey("tbThongTinTV");

            // Tạo TabPage mới "Đổi mật khẩu"
            TabPage tab = new TabPage
            {
                Text = "Đổi mật khẩu",
                Name = "tbDoiMatKhau",
                ImageIndex = 4
            };

            // Tạo form đổi mật khẩu và add vào tabpage
            frmDoiMatKhau frm = new frmDoiMatKhau(mainForm);
            frm.TopLevel = false;
            frm.Parent = tab;
            frm.Dock = DockStyle.Fill;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Show();
            tab.Controls.Add(frm);

            // Kiểm tra xem tab "Đổi mật khẩu" đã tồn tại chưa
            if (!ExistTabPage(mainForm.tabControlMain, "tbDoiMatKhau"))
            {
                mainForm.tabControlMain.TabPages.Add(tab);
            }

            mainForm.tabControlMain.SelectedTab = mainForm.tabControlMain.TabPages["tbDoiMatKhau"];
        }
        private bool ExistTabPage(TabControl tabControl, string tabName)
        {
            foreach (TabPage tab in tabControl.TabPages)
            {
                if (tab.Name == tabName)
                    return true;
            }
            return false;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            // Xóa tab "tbThongTinTV" từ tabControlMain trong frmMain
            if (mainForm.tabControlMain.TabPages.ContainsKey("tbThongTinTV"))
            {
                mainForm.tabControlMain.TabPages.RemoveByKey("tbThongTinTV");
            }
        }

        private void frmThongTinTV_Load(object sender, EventArgs e)
        {
            // Xóa tab "tbThongTinTV" từ tabControlMain trong frmMain
            if (mainForm.tabControlMain.TabPages.ContainsKey("tbThongTinTV"))
            {
                mainForm.tabControlMain.TabPages.RemoveByKey("tbThongTinTV");
            }
        }
    }
}
