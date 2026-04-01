using QuanLySinhVien.DAO;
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
    public partial class frmKhoa : Form
    {
        private KhoaDAO khoaDao = new KhoaDAO();
        private string insertUpdate = ""; // Xác định chế độ thêm hay sửa
        private int selectedMaKhoa; // Mã khoa được chọn trong chế độ sửa

        public frmKhoa()
        {
            InitializeComponent();
            this.Load += new EventHandler(this.frmKhoa_Load);
            this.dgvDanhSach.CellClick += new DataGridViewCellEventHandler(this.dgvDanhSach_CellClick);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            insertUpdate = "insert";
            mtxtMaKhoa.Text = "";
            txtTenKhoa.Text = "";
            txtGhiChu.Text = "";
            mtxtMaKhoa.Enabled = true; // Cho phép nhập mã khoa khi thêm mới
            btnLuu.Enabled = true; // Kích hoạt nút Lưu
        }

        private void frmKhoa_Load(object sender, EventArgs e)
        {
            LoadDSKhoa();
        }
        private void LoadDSKhoa()
        {
            var list = khoaDao.getList();
            if (list == null || list.Count == 0)
            {
                MessageBox.Show("Danh sách khoa rỗng hoặc không tải được dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Gán dữ liệu cho DataGridView
            dgvDanhSach.DataSource = list;

            // Đảm bảo tên cột khớp với thuộc tính của đối tượng
            dgvDanhSach.Columns["MaKhoa"].Width = 150;
            dgvDanhSach.Columns["TenKhoa"].Width = 200;
            dgvDanhSach.Columns["GhiChu"].Width = 300;
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDanhSach.Rows.Count > 0)
            {
                // Lấy hàng đã chọn
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];

                // Kiểm tra và lấy thông tin từ cột
                if (row.Cells["MaKhoa"].Value != null &&
                    row.Cells["TenKhoa"].Value != null &&
                    row.Cells["GhiChu"].Value != null)
                {
                    selectedMaKhoa = Convert.ToInt32(row.Cells["MaKhoa"].Value);
                    mtxtMaKhoa.Text = row.Cells["MaKhoa"].Value.ToString();
                    txtTenKhoa.Text = row.Cells["TenKhoa"].Value.ToString();
                    txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();

                    mtxtMaKhoa.Enabled = false; // Không cho phép thay đổi mã khoa khi chọn
                    btnLuu.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaKhoa > 0)
            {
                insertUpdate = "update";
                EnableControls(true); // Kích hoạt các trường nhập liệu để cho phép chỉnh sửa
                mtxtMaKhoa.Enabled = false; // Không cho phép thay đổi mã khoa khi chỉnh sửa
                btnLuu.Enabled = true; // Kích hoạt nút Lưu
            }
            else
            {
                MessageBox.Show("Vui lòng chọn khoa để sửa.", "Thông báo");
            }
        }
        private void EnableControls(bool enable)
        {
            txtTenKhoa.Enabled = enable;
            txtGhiChu.Enabled = enable;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMaKhoa > 0)
                {
                    khoaDao.Delete(selectedMaKhoa);
                    LoadDSKhoa();
                    MessageBox.Show("Xóa khoa thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn khoa để xóa.", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                int maKhoa = string.IsNullOrEmpty(mtxtMaKhoa.Text) ? 0 : int.Parse(mtxtMaKhoa.Text);
                string tenKhoa = txtTenKhoa.Text;
                string ghiChu = txtGhiChu.Text;

                if (string.IsNullOrEmpty(tenKhoa))
                {
                    throw new Exception("Tên khoa không được để trống.");
                }

                Khoa khoa = new Khoa { MaKhoa = maKhoa, TenKhoa = tenKhoa, GhiChu = ghiChu };

                switch (insertUpdate)
                {
                    case "insert":
                        khoaDao.Insert(khoa);
                        MessageBox.Show("Thêm khoa thành công!", "Thông báo");
                        break;
                    case "update":
                        khoa.MaKhoa = selectedMaKhoa;
                        khoaDao.Update(khoa); // Gọi phương thức Update đã điều chỉnh ở trên
                        MessageBox.Show("Cập nhật thông tin khoa thành công!", "Thông báo");
                        break;
                    default:
                        MessageBox.Show("Chế độ không hợp lệ. Hãy chọn thêm hoặc sửa.", "Thông báo");
                        return;
                }
                LoadDSKhoa();
                btnLuu.Enabled = false; // Tắt nút Lưu sau khi lưu xong
                EnableControls(false); // Tắt các trường nhập liệu sau khi lưu
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDanhSach.Rows.Count > 0)
            {
                // Lấy hàng đã chọn
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];

                // Kiểm tra và lấy thông tin từ cột
                if (row.Cells["MaKhoa"].Value != null &&
                    row.Cells["TenKhoa"].Value != null &&
                    row.Cells["GhiChu"].Value != null)
                {
                    selectedMaKhoa = Convert.ToInt32(row.Cells["MaKhoa"].Value);
                    mtxtMaKhoa.Text = row.Cells["MaKhoa"].Value.ToString();
                    txtTenKhoa.Text = row.Cells["TenKhoa"].Value.ToString();
                    txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();

                    mtxtMaKhoa.Enabled = false; // Không cho phép thay đổi mã khoa khi chọn
                    btnLuu.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
