using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VoBaHoai_2122110571_Bai61.DAO;

namespace VoBaHoai_2122110571_Bai61.frm
{
    public partial class frmDoiMatKhau : Form
    {
        private frmMain mainForm;
        public frmDoiMatKhau(frmMain mainForm)
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Thành viên đang đăng nhập
                // Thay đổi frmMain thanhvien từ:
                ThanhVien thanhvien = frmMain.thanhvien;

                string matkhaucu = MaHoa.ToMD5(txtMatKhauCu.Text.Trim());

                if (!thanhvien.MatKhau.Equals(matkhaucu))
                {
                    throw new Exception("Mật khẩu cũ không chính xác");
                }

                if (!txtMatKhau.Text.Trim().Equals(txtXacNhanMatKhau.Text.Trim()))
                {
                    throw new Exception("Mật khẩu mới không khớp");
                }

                string matkhau = MaHoa.ToMD5(txtMatKhau.Text.Trim());
                thanhvien.MatKhau = matkhau; // Cập nhật mật khẩu

                ThanhVienDAO tvDAO = new ThanhVienDAO();
                tvDAO.Update(thanhvien);

                MessageBox.Show("Cập nhật thành công");
                mainForm.tabControlMain.TabPages.Remove(mainForm.tabControlMain.TabPages["tbDoiMatKhau"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            mainForm.tabControlMain.TabPages.Remove(mainForm.tabControlMain.TabPages["tbDoiMatKhau"]);
        }
    }
}
