using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VoBaHoai_2122110571_Bai61.DAO;

namespace VoBaHoai_2122110571_Bai61.frm
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Lấy thông tin người dùng nhập
            string username = txtTenDN.Text.Trim();
            string password = txtMK.Text.Trim(); // Mật khẩu người dùng nhập

            // Lấy thông tin thành viên từ database
            ThanhVienDAO thanhVienDAO = new ThanhVienDAO();
            ThanhVien tv = thanhVienDAO.getRow(username);
            

            if (tv == null) // Kiểm tra tài khoản có tồn tại không
            {
                lblThongBao.Text = "Tài khoản không tồn tại";
                return;
            }

            // Băm mật khẩu nhập vào
            string hashedPassword = MaHoa.ToMD5(password);

            // So sánh mật khẩu băm với mật khẩu trong database
            if (MaHoa.ToMD5(tv.MatKhau) == hashedPassword)
            {
                // Nếu đúng, lưu thông tin thành viên và đóng form đăng nhập
                lblThongBao.Text = "Đăng nhập thành công";
                frmMain.thanhvien = tv;
                this.Close();
            }
            else
            {
                lblThongBao.Text = "Mật khẩu không chính xác";
            }
        }

    }
    public static class MaHoa
    {
        public static string ToMD5(string str)
        {
            using (MD5 mh = MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(str); // Dùng UTF8 thay cho ASCII
                byte[] hash = mh.ComputeHash(inputBytes);
                StringBuilder chuoiMaHoa = new StringBuilder();

                for (int i = 0; i < hash.Length; i++)
                {
                    chuoiMaHoa.Append(hash[i].ToString("x2")); // Trả về chữ thường để đảm bảo đồng nhất
                }

                return chuoiMaHoa.ToString();
            }
        }
    }
}
