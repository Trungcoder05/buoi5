using Lab03_03;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bai3
{
    public partial class Form2 : Form
    {
        private List<SinhVien> dsHienCo;
        public SinhVien svMoi;

        public Form2(List<SinhVien> ds)
        {
            InitializeComponent();
            dsHienCo = ds;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbKhoa.Items.AddRange(new string[]
            {
                "Công nghệ thông tin",
                "Ngôn ngữ Anh",
                "Quản trị kinh doanh"
            });
            cmbKhoa.SelectedIndex = 0;

            btnThemMoi.Click += btnThemMoi_Click;
            btnThoat.Click += btnThoat_Click;
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            string ma = txtMaSV.Text.Trim();
            string ten = txtTenSV.Text.Trim();
            string diemStr = txtDiem.Text.Trim();
            string khoa = cmbKhoa.SelectedItem?.ToString();

            // 🔹 Kiểm tra từng phần cụ thể
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            if (dsHienCo.Any(sv => sv.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaSV.Focus();
                return;
            }

            if (string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập tên sinh viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSV.Focus();
                return;
            }

            if (string.IsNullOrEmpty(khoa))
            {
                MessageBox.Show("Vui lòng chọn khoa!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbKhoa.Focus();
                return;
            }

            if (string.IsNullOrEmpty(diemStr))
            {
                MessageBox.Show("Vui lòng nhập điểm trung bình!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiem.Focus();
                return;
            }

            if (!double.TryParse(diemStr, out double diem))
            {
                MessageBox.Show("Điểm trung bình phải là số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDiem.Focus();
                return;
            }

            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm trung bình phải nằm trong khoảng 0 - 10!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDiem.Focus();
                return;
            }

            // 🔹 Nếu hợp lệ, tạo sinh viên mới
            svMoi = new SinhVien
            {
                MaSV = ma,
                TenSV = ten,
                Khoa = khoa,
                DiemTB = diem
            };

            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Không cần xử lý thêm
        }
    }
}
