using Lab03_03;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bai3
{
    public partial class Form1 : Form
    {
        private List<SinhVien> dsSinhVien = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Dữ liệu mẫu ban đầu
            dsSinhVien.AddRange(new List<SinhVien>
            {
                new SinhVien { MaSV = "SV001", TenSV = "Nguyễn Văn A", Khoa = "Công nghệ thông tin", DiemTB = 8.2 },
                new SinhVien { MaSV = "SV002", TenSV = "Lê Thị B", Khoa = "Ngôn ngữ Anh", DiemTB = 7.5 },
                new SinhVien { MaSV = "SV003", TenSV = "Trần Văn C", Khoa = "Quản trị kinh doanh", DiemTB = 9.0 }
            });

            HienThiDanhSach(dsSinhVien);

            // Gán sự kiện cho menu và nút
            mnuThemMoi.Click += mnuThemMoi_Click;
            mnuThoat.Click += mnuThoat_Click;
            btnThemMoi.Click += btnThemMoi_Click;
            txtTimTen.TextChanged += txtTimTen_TextChanged;
        }

        private void HienThiDanhSach(List<SinhVien> danhSach)
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = danhSach.Select(sv => new
            {
                sv.MaSV,
                sv.TenSV,
                sv.Khoa,
                DiemTB = sv.DiemTB.ToString("0.0")
            }).ToList();
        }

        private void mnuThemMoi_Click(object sender, EventArgs e)
        {
            ThemMoiSinhVien();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            ThemMoiSinhVien();
        }

        private void ThemMoiSinhVien()
        {
            Form2 frm = new Form2(dsSinhVien);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                dsSinhVien.Add(frm.svMoi);
                HienThiDanhSach(dsSinhVien);
            }
        }

        private void txtTimTen_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimTen.Text.Trim().ToLower();
            var kq = dsSinhVien.Where(sv => sv.TenSV.ToLower().Contains(keyword)).ToList();
            HienThiDanhSach(kq);
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Không cần xử lý gì ở đây, để trống
        }

        private void xoáToolStripMenuItem_Click(object sender, EventArgs e)
        {
                if (dgvSinhVien.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy mã sinh viên của dòng được chọn
                string maSV = dgvSinhVien.SelectedRows[0].Cells["MaSV"].Value.ToString();

                // Xác nhận trước khi xóa
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc muốn xóa sinh viên có mã: {maSV}?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    // Xóa trong danh sách
                    var sv = dsSinhVien.FirstOrDefault(s => s.MaSV == maSV);
                    if (sv != null)
                    {
                        dsSinhVien.Remove(sv);
                        HienThiDanhSach(dsSinhVien);
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

        }
    }
