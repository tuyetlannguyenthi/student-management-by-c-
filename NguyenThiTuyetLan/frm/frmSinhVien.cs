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
using static SinhVienDAO;

namespace VoBaHoai_2122110571_Bai61.frm
{
    public partial class frmSinhVien : Form
    {
        private int rowindex = -1;
        private SinhVienDAO svDao = new SinhVienDAO();
        private KhoaDAO KhDAO = new KhoaDAO();
        private string insertupdate = "";
        public frmSinhVien()
        {
            InitializeComponent();
        }
        private void EnableControls(bool enable)
        {
            mtxtMaSV.Enabled = enable;
            txtHoTen.Enabled = enable;
            txtDiemTB.Enabled = enable;
            cbKhoa.Enabled = enable;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            insertupdate = "insert";
            EnableControls(true);
            mtxtMaSV.Enabled = true;
            btnLuu.Enabled = true;
        }

        private void frmSinhVien_Load(object sender, EventArgs e)
        {
            mtxtMaSV.Select();
            btnLuu.Enabled = false;
            btnXoa.Enabled = false;
            EnableControls(false);
            LoadDSSinhVien();
            LoadDSKhoa();
            TongSinhVien();
        }
        private void LoadDSSinhVien()
        {
            var sinhVienList = svDao.getList().Select(sv => new SinhVienViewModel
            {
                MaSV = sv.MaSV,
                HoTen = sv.HoTen,
                DiemTB = sv.DiemTB,
                MaKhoa = sv.MaKhoa,
                TenKhoa = sv.Khoa.TenKhoa // Hiển thị tên khoa
            }).ToList();

            dgvDanhSach.DataSource = sinhVienList;
            txtTongSV.Text = sinhVienList.Count.ToString();
        }
        private void LoadDSKhoa()
        {
            cbKhoa.DataSource = KhDAO.getList();
            cbKhoa.DisplayMember = "TenKhoa";
            cbKhoa.ValueMember = "MaKhoa";
        }

        private void TongSinhVien()
        {
            txtTongSV.Text = dgvDanhSach.Rows.Count.ToString();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            insertupdate = "update";
            EnableControls(true);
            mtxtMaSV.Enabled = false;
            btnLuu.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                double diemtb = 0;

                if (mtxtMaSV.Text.Length != 10)
                {
                    throw new Exception("Mã sinh viên phải là 10 ký tự số");
                }

                if (!double.TryParse(txtDiemTB.Text, out diemtb))
                {
                    throw new Exception("Điểm sinh viên phải là số");
                }

                string masv = mtxtMaSV.Text;
                string hoten = txtHoTen.Text;
                int makhoa = int.Parse(cbKhoa.SelectedValue.ToString());
                SinhVien sv = new SinhVien
                {
                    MaSV = masv,
                    HoTen = hoten,
                    DiemTB = diemtb,
                    MaKhoa = makhoa
                };

                switch (insertupdate)
                {
                    case "insert":
                        svDao.Insert(sv);
                        MessageBox.Show("Thêm sinh viên thành công", "Thông báo");
                        break;
                    case "update":
                        svDao.Update(sv);
                        MessageBox.Show("Cập nhật thông tin sinh viên thành công", "Thông báo");
                        break;
                }

                LoadDSSinhVien();
                TongSinhVien();
                EnableControls(false);
                btnLuu.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (mtxtMaSV.Text.Length != 10)
                {
                    throw new Exception("Mã sinh viên không đúng");
                }

                string masv = mtxtMaSV.Text;

                svDao.Delete(masv);
                MessageBox.Show("Xóa thành công", "Thông báo");

                LoadDSSinhVien();
                TongSinhVien();

                EnableControls(false);
                btnXoa.Enabled = false;
                btnSua.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn muốn thoát không?", "Thông báo",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int rowIndex = e.RowIndex;
                if (rowIndex >= 0 && rowIndex < dgvDanhSach.Rows.Count)
                {
                    DataGridViewRow row = dgvDanhSach.Rows[rowIndex];

                    mtxtMaSV.Text = row.Cells["MaSV"].Value.ToString();
                    txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                    txtDiemTB.Text = row.Cells["DiemTB"].Value.ToString();
                    cbKhoa.Text = row.Cells["TenKhoa"].Value.ToString();

                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int rowIndex = e.RowIndex;
                if (rowIndex >= 0 && rowIndex < dgvDanhSach.Rows.Count)
                {
                    DataGridViewRow row = dgvDanhSach.Rows[rowIndex];

                    mtxtMaSV.Text = row.Cells["MaSV"].Value.ToString();
                    txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                    txtDiemTB.Text = row.Cells["DiemTB"].Value.ToString();
                    cbKhoa.Text = row.Cells["TenKhoa"].Value.ToString();

                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {

        }
    }
}
