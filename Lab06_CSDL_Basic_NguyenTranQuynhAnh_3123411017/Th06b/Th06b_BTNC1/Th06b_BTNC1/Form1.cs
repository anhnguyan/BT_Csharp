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

namespace Th06b_BTNC1
{
    public partial class frmDSLop : Form
    {
        string connStr = @"Data Source=ANH;Initial Catalog=QLSV2;Integrated Security=True;TrustServerCertificate=True";

        public frmDSLop()
        {
            InitializeComponent();

            // Gắn sự kiện cho các nút
            button1.Click += button1_Click;
            btnThoat.Click += btnThoat_Click;
        }

        private void frmDSLop_Load(object sender, EventArgs e)
        {
            // Thiết lập các cột của ListView
            lvDSLop.Columns.Clear();
            lvDSLop.Columns.Add("Mã lớp", 100);
            lvDSLop.Columns.Add("Tên lớp", 200);
            lvDSLop.Columns.Add("Sĩ số", 100);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT * FROM Lop";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        lvDSLop.Items.Clear();

                        // Đưa dữ liệu từng dòng vào ListView
                        foreach (DataRow row in dt.Rows)
                        {
                            ListViewItem item = new ListViewItem(
                                row[0].ToString());

                            for (int i = 1; i < dt.Columns.Count; i++)
                            {
                                item.SubItems.Add(row[i].ToString());
                            }

                            lvDSLop.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải dữ liệu: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
