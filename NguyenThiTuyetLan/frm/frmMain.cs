using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VoBaHoai_2122110571_Bai61.frm
{
    public partial class frmMain : Form
    {
        public static ThanhVien thanhvien = null;
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            {
                if (thanhvien == null)
                {
                    // Mở form Đăng nhập Lên
                    Form frm = new frmDangNhap();
                    frm.ShowDialog();
                }
                tabControlMain.ImageList = LoadImageList();
            }
        }
        private ImageList LoadImageList()
        {
            ImageList iconsList = new ImageList();
            iconsList.TransparentColor = Color.Blue;
            iconsList.ColorDepth = ColorDepth.Depth32Bit;
            iconsList.ImageSize = new Size(25, 25);
            //iconsList.Images.Add(Image.FromFile(Directory.GetCurrentDirectory() + "\\Resources\\hethong.png")); //0
            //iconsList.Images.Add(Image.FromFile(Directory.GetCurrentDirectory() + "\\Resources\\sinhvien.png")); //1
            //iconsList.Images.Add(Image.FromFile(Directory.GetCurrentDirectory() + "\\Resources\\khoa.png")); //2
            //iconsList.Images.Add(Image.FromFile(Directory.GetCurrentDirectory() + "\\Resources\\thanhvien.png")); //3

            return iconsList;
        }

        private void SinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabPage tab = new TabPage();
            tab.Text = "Sinh Viên";
            tab.Name = "tbSinhVien";
            tab.ImageIndex = 1;

            // Tạo form và add vào tabpage tên tab
            Form frm = new frmSinhVien();
            frm.TopLevel = false;
            frm.Parent = tab;
            frm.Dock = DockStyle.Fill;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Show();
            tab.Controls.Add(frm);

            // Kiểm tra tab đã tồn tại hay chưa, nếu chưa add tab và TabControl
            if (!ExistTabPage(tabControlMain, "tbSinhVien"))
            {
                tabControlMain.TabPages.Add(tab);
            }

            tabControlMain.SelectedTab = tabControlMain.TabPages["tbSinhVien"];
        }
        private bool ExistTabPage(TabControl control, string tabPageName)
        {
            bool check = false;
            for (int i = 0; i < control.TabPages.Count; i++)
            {
                if (control.TabPages[i].Name == tabPageName)
                {
                    check = true;
                    break;
                }
            }
            return check;
        }

        private void khoaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabPage tab = new TabPage();
            tab.Text = "Khoa";
            tab.Name = "tbKhoa";
            tab.ImageIndex = 2;

            // Tạo form và add vào tabpage tên tab
            Form frm = new frmKhoa();
            frm.TopLevel = false;
            frm.Parent = tab;
            frm.Dock = DockStyle.Fill;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Show();
            tab.Controls.Add(frm);

            // Kiểm tra tab đã tồn tại hay chưa, nếu chưa add tab và TabControl
            if (!ExistTabPage(tabControlMain, "tbKhoa"))
            {
                tabControlMain.TabPages.Add(tab);
            }

            tabControlMain.SelectedTab = tabControlMain.TabPages["tbKhoa"];
        }

        private void ThànhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabPage tab = new TabPage();
            tab.Text = "Thành Viên";
            tab.Name = "tbThanhVien";
            tab.ImageIndex = 3;

            // Tạo form và add vào tabpage tên tab
            Form frm = new frmThanhVien();
            frm.TopLevel = false;
            frm.Parent = tab;
            frm.Dock = DockStyle.Fill;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Show();
            tab.Controls.Add(frm);

            // Kiểm tra tab đã tồn tại hay chưa, nếu chưa add tab và TabControl
            if (!ExistTabPage(tabControlMain, "tbThanhVien"))
            {
                tabControlMain.TabPages.Add(tab);
            }

            tabControlMain.SelectedTab = tabControlMain.TabPages["tbThanhVien"];
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabPage tab = new TabPage();
            tab.Text = "Đổi Mật Khẩu";
            tab.Name = "tbDoiMatKhau";
            tab.ImageIndex = 4;

            // Tạo form và thêm vào tabpage
            frmDoiMatKhau doiMatKhauForm = new frmDoiMatKhau(this);
            doiMatKhauForm.TopLevel = false;
            doiMatKhauForm.Parent = tab;
            doiMatKhauForm.Dock = DockStyle.Fill;
            doiMatKhauForm.FormBorderStyle = FormBorderStyle.None;
            doiMatKhauForm.Show();

            if (!ExistTabPage(tabControlMain, "tbDoiMatKhau"))
            {
                tabControlMain.TabPages.Add(tab);
            }

            tabControlMain.SelectedTab = tabControlMain.TabPages["tbDoiMatKhau"];
        }

        private void thôngTinThànhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabPage tab = new TabPage
            {
                Text = "Thông tin thành viên",
                Name = "tbThongTinTV",
                ImageIndex = 0 // Đảm bảo có một icon tại index 0 cho "Thông tin thành viên" trong ImageList
            };

            // Tạo form Thông tin thành viên và truyền tham chiếu frmMain vào constructor
            frmThongTinTV frm = new frmThongTinTV(this);
            frm.TopLevel = false;
            frm.Parent = tab;
            frm.Dock = DockStyle.Fill;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Show();
            tab.Controls.Add(frm);

            // Kiểm tra tab đã tồn tại hay chưa, nếu chưa add tab và TabControl
            if (!ExistTabPage(tabControlMain, "tbThongTinTV"))
            {
                tabControlMain.TabPages.Add(tab);
            }

            tabControlMain.SelectedTab = tabControlMain.TabPages["tbThongTinTV"];
        }

        private void đToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmMain(); // Tạo đối tượng frmMain
            frmMain.thanhvien = null;
            frmMain.ActiveForm.Hide();
            frm.ShowDialog();
        }
    }
}
