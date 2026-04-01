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
    public partial class frmThanhVien : Form
    {
        private ThanhVienDAO thanhvienDAO;
        private string AddOrEdit; // Xác định hành động thêm mới hay cập nhật
        private int selectedMaTV; // Biến để lưu mã thành viên được chọn khi chỉnh sửa
        private List<ThanhVien> tempThanhVienList; // Danh sách tạm để lưu thành viên mới
        private BindingSource bindingSource;
        public frmThanhVien()
        {
            InitializeComponent();
            thanhvienDAO = new ThanhVienDAO(); // Khởi tạo đối tượng thanhvienDAO
            tempThanhVienList = new List<ThanhVien>(); // Khởi tạo danh sách tạm
            bindingSource = new BindingSource();
        }
        private void LoadDataGrid()
        {
            bindingSource.DataSource = thanhvienDAO.getList(); // Lấy danh sách từ database
            dgvDanhSach.DataSource = null;
            dgvDanhSach.DataSource = thanhvienDAO.getList().Concat(tempThanhVienList).ToList();
            txtTongTV.Text = thanhvienDAO.getCount().ToString();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kích hoạt các ô nhập liệu cho phép nhập
            EnableControls(true);

            // Cho phép nhấn nút Lưu
            btnLuu.Enabled = true;

            // Đặt trạng thái để thêm mới
            AddOrEdit = "Add";
        }

        private void frmThanhVien_Load(object sender, EventArgs e)
        {
            // Thiết lập các quyền cho ComboBox
            cbQuyen.Items.Clear();
            cbQuyen.Items.Add("Admin");
            cbQuyen.Items.Add("User");
            cbQuyen.SelectedIndex = 0; // Mặc định chọn "Admin" hoặc có thể đặt là -1 để không chọn

            dgvDanhSach.DataSource = thanhvienDAO.getList();
            txtTongTV.Text = thanhvienDAO.getCount().ToString();
            EnableControls(false);
            btnLuu.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra trạng thái để thực hiện thêm mới hoặc cập nhật
                if (AddOrEdit == "Add")
                {
                    // Chuyển mật khẩu về chữ thường trước khi mã hóa
                    string plainTextPassword = txtMatKhau.Text.Trim().ToLower();
                    string hashedPassword = MaHoa.ToMD5(plainTextPassword); // Mã hóa mật khẩu bằng hàm ToMD5 của bạn

                    // Tạo một thành viên mới từ dữ liệu người dùng nhập
                    ThanhVien tv = new ThanhVien
                    {
                        TenDangNhap = txtTenDangNhap.Text.Trim(),
                        MatKhau = hashedPassword, // Gán mật khẩu đã mã hóa
                        HoTen = txtHoTen.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        DienThoai = txtDienThoai.Text.Trim(),
                        Quyen = cbQuyen.Text
                    };
                    thanhvienDAO.Insert(tv); // Thêm thành viên mới vào cơ sở dữ liệu
                }
                else if (AddOrEdit == "Edit")
                {
                    // Chuyển mật khẩu về chữ thường trước khi mã hóa
                    string plainTextPassword = txtMatKhau.Text.Trim().ToLower();
                    string hashedPassword = MaHoa.ToMD5(plainTextPassword); // Mã hóa mật khẩu bằng hàm ToMD5 của bạn

                    // Lấy thành viên đã chọn và cập nhật thông tin
                    ThanhVien tv = thanhvienDAO.getRow(selectedMaTV);
                    if (tv != null)
                    {
                        tv.TenDangNhap = txtTenDangNhap.Text.Trim();
                        tv.MatKhau = hashedPassword; // Gán mật khẩu đã mã hóa
                        tv.HoTen = txtHoTen.Text.Trim();
                        tv.Email = txtEmail.Text.Trim();
                        tv.DienThoai = txtDienThoai.Text.Trim();
                        tv.Quyen = cbQuyen.Text;

                        thanhvienDAO.Update(tv); // Cập nhật thành viên trong cơ sở dữ liệu
                    }
                }

                // Cập nhật lại DataGridView và đặt về chế độ mặc định
                LoadDataGrid();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy mã thành viên được chọn
                ThanhVien tv = thanhvienDAO.getRow(selectedMaTV);
                if (tv != null)
                {
                    thanhvienDAO.Delete(selectedMaTV);
                    txtTongTV.Text = thanhvienDAO.getCount().ToString();
                    dgvDanhSach.DataSource = thanhvienDAO.getList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem dòng có hợp lệ không
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];

                // Lấy thông tin thành viên từ hàng được chọn
                selectedMaTV = Convert.ToInt32(row.Cells["MaTV"].Value); // Giả sử cột chứa mã thành viên là "MaTV"
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
                cbQuyen.Text = row.Cells["Quyen"].Value.ToString();

                // Chuyển sang chế độ chỉnh sửa
                AddOrEdit = "Edit";
            }
        }
        private void EnableControls(bool enable)
        {
            txtTenDangNhap.Enabled = enable;
            txtMatKhau.Enabled = enable;
            txtHoTen.Enabled = enable;
            txtEmail.Enabled = enable;
            txtDienThoai.Enabled = enable;
            cbQuyen.Enabled = enable;
        }

        private void ClearInputFields()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtHoTen.Clear();
            txtEmail.Clear();
            txtDienThoai.Clear();
            cbQuyen.SelectedIndex = -1; // Bỏ chọn ComboBox khi thêm mới
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaTV > 0)
            {
                // Chuyển sang chế độ "Edit" để cập nhật
                SetInputFieldsEnabled(true);
                AddOrEdit = "Edit";
                MessageBox.Show("Đang ở chế độ chỉnh sửa. Hãy thay đổi thông tin và nhấn Lưu để cập nhật.", "Thông báo");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn thành viên cần sửa", "Thông báo");
            }
        }
        private void SetInputFieldsEnabled(bool isEnabled)
        {
            txtTenDangNhap.Enabled = isEnabled;
            txtMatKhau.Enabled = isEnabled;
            txtHoTen.Enabled = isEnabled;
            txtEmail.Enabled = isEnabled;
            txtDienThoai.Enabled = isEnabled;
            cbQuyen.Enabled = isEnabled;
        }

        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem dòng có hợp lệ không
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];

                // Lấy thông tin thành viên từ hàng được chọn
                selectedMaTV = Convert.ToInt32(row.Cells["MaTV"].Value); // Giả sử cột chứa mã thành viên là "MaTV"
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
                cbQuyen.Text = row.Cells["Quyen"].Value.ToString();
                SetInputFieldsEnabled(false);
                // Chuyển sang chế độ chỉnh sửa
                AddOrEdit = "Edit";
            }
        }
    }
}
