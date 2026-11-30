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

namespace Th06b_BTNC2
{
    public partial class frmDSSV : Form
    {
        string connStr = @"Data Source=ANH;Initial Catalog=QLSV2;Integrated Security=True;TrustServerCertificate=True";

        public frmDSSV()
        {
            InitializeComponent();
            btnLocDuLieu.Click += btnLocDuLieu_Click;
        }

        // Sự kiện Load Form
        private void frmDSSV_Load(object sender, EventArgs e)
        {
            // Tạo các cột ListView
            listView1.Columns.Clear();
            listView1.Columns.Add("Số thứ tự", 80);
            listView1.Columns.Add("Tên sinh viên", 170);
            listView1.Columns.Add("Ngày sinh", 110);
            listView1.Columns.Add("Tên môn học", 180);
            listView1.Columns.Add("Điểm", 80);

            // Nạp mã môn học vào ComboBox
            LoadMonHoc();

            // Hiển thị tất cả điểm khi mở Form
            HienThiDiem("");
        }

        // Nạp mã môn học
        private void LoadMonHoc()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT MAMH FROM MONHOC ORDER BY MAMH";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataRow row = dt.NewRow();
                    row["MAMH"] = "";
                    dt.Rows.InsertAt(row, 0);

                    cboMonHoc.DataSource = dt;
                    cboMonHoc.DisplayMember = "MAMH";
                    cboMonHoc.ValueMember = "MAMH";
                    cboMonHoc.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải môn học: " + ex.Message);
            }
        }

        // Hiển thị điểm lên ListView

        private void HienThiDiem(string maMH)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"
                SELECT
                    ROW_NUMBER() OVER (
                        ORDER BY sv.MASV, mh.MAMH
                    ) AS STT,
                    sv.HOTEN,
                    sv.NGAYSINH,
                    mh.TENMH,
                    k.DIEM
                FROM KETQUA k
                INNER JOIN SINHVIEN sv
                    ON k.MASV = sv.MASV
                INNER JOIN MONHOC mh
                    ON k.MAMH = mh.MAMH
                WHERE (@MaMH = '' OR k.MAMH = @MaMH)
                ORDER BY sv.MASV, mh.MAMH";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaMH", SqlDbType.VarChar).Value = maMH;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        listView1.Items.Clear();

                        decimal tongDiem = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            ListViewItem item = new ListViewItem(
                                row["STT"].ToString());

                            item.SubItems.Add(row["HOTEN"].ToString());

                            string ngaySinh = "";

                            if (row["NGAYSINH"] != DBNull.Value)
                            {
                                ngaySinh = Convert.ToDateTime(row["NGAYSINH"])
                                    .ToString("dd/MM/yyyy");
                            }

                            item.SubItems.Add(ngaySinh);
                            item.SubItems.Add(row["TENMH"].ToString());

                            string diem = "";

                            if (row["DIEM"] != DBNull.Value)
                            {
                                decimal d = Convert.ToDecimal(row["DIEM"]);
                                diem = d.ToString("0.##");
                                tongDiem += d;
                            }

                            item.SubItems.Add(diem);

                            listView1.Items.Add(item);
                        }

                        txtTongDiem.Text = tongDiem.ToString("0.##");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi hiển thị điểm: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // Nút Lọc dữ liệu
        private void btnLocDuLieu_Click(object sender, EventArgs e)
        {
            string maMH = "";

            if (cboMonHoc.SelectedValue != null)
            {
                maMH = cboMonHoc.SelectedValue.ToString();
            }

            HienThiDiem(maMH);
        }
    }
}
