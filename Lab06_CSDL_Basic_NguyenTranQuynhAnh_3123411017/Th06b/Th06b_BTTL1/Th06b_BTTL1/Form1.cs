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

namespace Th06b_BTTL1
{
    public partial class Form1 : Form
    {
        string connStr = @"Data Source=ANH;Initial Catalog=QLSV2;Integrated Security=True;TrustServerCertificate=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void frmSinhvien_Combo_Load(object sender, EventArgs e)
        {
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            LoadLop();
        }

        void LoadLop()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "SELECT MaLop FROM Lop";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboLop.DataSource = dt;
                cboLop.DisplayMember = "MaLop";
                cboLop.ValueMember = "MaLop";
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập đầy đủ thông tin
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // Kiểm tra tuổi
            int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;

            if (tuoi < 17)
            {
                MessageBox.Show("Sinh viên phải từ 17 tuổi trở lên!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // Kiểm tra mã sinh viên trùng
                string sqlCheck =
                    "SELECT COUNT(*) FROM SinhVien WHERE MaSV = @MaSV";

                using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, con))
                {
                    cmdCheck.Parameters.AddWithValue(
                        "@MaSV", txtMaSV.Text.Trim());

                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Mã sinh viên đã tồn tại!");
                        return;
                    }
                }

                // Thêm sinh viên
                string sqlInsert = @"INSERT INTO SinhVien(MaSV, HoTen, NgaySinh, MaLop)
                                    VALUES(@MaSV, @HoTen, @NgaySinh, @MaLop)";

                using (SqlCommand cmd = new SqlCommand(sqlInsert, con))
                {
                    cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text.Trim());
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value.Date);
                    cmd.Parameters.AddWithValue("@MaLop", cboLop.SelectedValue);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm sinh viên thành công!");
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên cần xóa!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    string sql =
                        "DELETE FROM SinhVien WHERE MaSV = @MaSV";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaSV", txtMaSV.Text.Trim());

                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                            MessageBox.Show("Xóa thành công!");
                        else
                            MessageBox.Show("Không tìm thấy sinh viên!");
                    }
                }
                catch (SqlException)
                {
                    MessageBox.Show(
                        "Không thể xóa do vi phạm ràng buộc khóa ngoại!");
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;

            if (tuoi < 17)
            {
                MessageBox.Show("Sinh viên phải từ 17 tuổi trở lên!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    string sql = @"
                UPDATE SinhVien
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    MaLop = @MaLop
                WHERE MaSV = @MaSV";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text.Trim());
                        cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                        cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value.Date);
                        cmd.Parameters.AddWithValue("@MaLop", cboLop.SelectedValue);

                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                            MessageBox.Show("Sửa thành công!");
                        else
                            MessageBox.Show("Không tìm thấy sinh viên!");
                    }
                }
                catch (SqlException)
                {
                    MessageBox.Show("Lỗi ràng buộc dữ liệu!");
                }
            }
        }
    }
}