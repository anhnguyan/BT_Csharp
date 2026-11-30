using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Th06b_BTTL2
{
    public partial class frmDiem : Form
    {
        string connStr = @"Data Source=ANH;Initial Catalog=QLSV2;Integrated Security=True;TrustServerCertificate=True";

        public frmDiem()
        {
            InitializeComponent();
        }

        private void frmDiem_Load(object sender, EventArgs e)
        {
            LoadSinhVien();
            LoadMonHoc();
        }

        // Hiển thị mã sinh viên
        void LoadSinhVien()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "SELECT MASV FROM SINHVIEN";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboSinhVien.DataSource = dt;
                cboSinhVien.DisplayMember = "MASV";
                cboSinhVien.ValueMember = "MASV";
                cboSinhVien.SelectedIndex = -1;
            }
        }

        // Hiển thị mã môn học
        void LoadMonHoc()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "SELECT MAMH FROM MONHOC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboMonHoc.DataSource = dt;
                cboMonHoc.DisplayMember = "MAMH";
                cboMonHoc.ValueMember = "MAMH";
                cboMonHoc.SelectedIndex = -1;
            }
        }

        // Kiểm tra dữ liệu
        bool KiemTra(out decimal diem)
        {
            diem = 0;

            if (cboSinhVien.SelectedIndex == -1 ||
                cboMonHoc.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtDiem.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }

            if (!decimal.TryParse(txtDiem.Text.Trim(), out diem))
            {
                MessageBox.Show("Điểm phải là số!");
                return false;
            }

            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                return false;
            }

            return true;
        }

        // Thêm điểm
        private void btnThem_Click(object sender, EventArgs e)
        {
            decimal diem;

            if (!KiemTra(out diem))
                return;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    string sqlCheck = @"
                        SELECT COUNT(*)
                        FROM KETQUA
                        WHERE MASV = @MASV AND MAMH = @MAMH";

                    using (SqlCommand cmdCheck =
                           new SqlCommand(sqlCheck, con))
                    {
                        cmdCheck.Parameters.AddWithValue(
                            "@MASV", cboSinhVien.SelectedValue);
                        cmdCheck.Parameters.AddWithValue(
                            "@MAMH", cboMonHoc.SelectedValue);

                        if ((int)cmdCheck.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Điểm của sinh viên môn này đã tồn tại!");
                            return;
                        }
                    }

                    string sql = @"
                        INSERT INTO KETQUA (MASV, MAMH, DIEM)
                        VALUES (@MASV, @MAMH, @DIEM)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MASV", cboSinhVien.SelectedValue);
                        cmd.Parameters.AddWithValue(
                            "@MAMH", cboMonHoc.SelectedValue);
                        cmd.Parameters.AddWithValue("@DIEM", diem);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Thêm điểm thành công!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
                }
            }
        }

        // Xóa điểm
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cboSinhVien.SelectedIndex == -1 ||
                cboMonHoc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn sinh viên và môn học!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    string sql = @"
                        DELETE FROM KETQUA
                        WHERE MASV = @MASV AND MAMH = @MAMH";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MASV", cboSinhVien.SelectedValue);
                        cmd.Parameters.AddWithValue(
                            "@MAMH", cboMonHoc.SelectedValue);

                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                            MessageBox.Show("Xóa điểm thành công!");
                        else
                            MessageBox.Show("Không tìm thấy điểm cần xóa!");
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Không thể xóa: " + ex.Message);
                }
            }
        }

        // Sửa điểm
        private void btnSua_Click(object sender, EventArgs e)
        {
            decimal diem;

            if (!KiemTra(out diem))
                return;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    string sql = @"
                UPDATE dbo.KETQUA
                SET DIEM = @DIEM
                WHERE MASV = @MASV AND MAMH = @MAMH";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MASV", cboSinhVien.SelectedValue);
                        cmd.Parameters.AddWithValue(
                            "@MAMH", cboMonHoc.SelectedValue);
                        cmd.Parameters.AddWithValue("@DIEM", diem);

                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                            MessageBox.Show("Sửa điểm thành công!");
                        else
                            MessageBox.Show(
                                "Không tìm thấy kết quả của sinh viên và môn học này!");
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
                }
            }
        }
    }
}