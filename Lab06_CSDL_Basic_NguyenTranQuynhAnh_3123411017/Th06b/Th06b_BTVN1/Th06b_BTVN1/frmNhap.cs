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

namespace Th06b_BTVN1
{
    public partial class frmNhap : Form
    {
        string connStr = @"Data Source=ANH;Initial Catalog=QLCuaHang;Integrated Security=True;TrustServerCertificate=True";

        public frmNhap()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnThoat.Click += btnThoat_Click;
        }

        private void frmNhap_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenSP = textBox1.Text.Trim();

            if (tenSP == "")
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                textBox1.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // Tạo mã sản phẩm mới
                    string sqlMa = @"
                        SELECT ISNULL(MAX(TRY_CONVERT(INT,
                            SUBSTRING(MaSP, 3, 8))), 0) + 1
                        FROM SANPHAM
                        WHERE MaSP LIKE 'SP%'";

                    SqlCommand cmdMa = new SqlCommand(sqlMa, conn, tran);
                    int soMa = Convert.ToInt32(cmdMa.ExecuteScalar());
                    string maSP = "SP" + soMa.ToString("D3");

                    // Thêm sản phẩm
                    string sqlSP = @"
                        INSERT INTO SANPHAM (MaSP, TenSP)
                        VALUES (@MaSP, @TenSP)";

                    SqlCommand cmdSP = new SqlCommand(sqlSP, conn, tran);
                    cmdSP.Parameters.Add("@MaSP", SqlDbType.VarChar, 10).Value = maSP;
                    cmdSP.Parameters.Add("@TenSP", SqlDbType.NVarChar, 100).Value = tenSP;
                    cmdSP.ExecuteNonQuery();

                    // Tạo tồn kho cho ngày hiện tại
                    string sqlTK = @"
                        INSERT INTO TONKHO (MaSP, NgayTon, SLDau, SLNhap, SLBAN)
                        VALUES (@MaSP, @NgayTon, 0, 0, 0)";

                    SqlCommand cmdTK = new SqlCommand(sqlTK, conn, tran);
                    cmdTK.Parameters.Add("@MaSP", SqlDbType.VarChar, 10).Value = maSP;
                    cmdTK.Parameters.Add("@NgayTon", SqlDbType.Date).Value = DateTime.Today;
                    cmdTK.ExecuteNonQuery();

                    tran.Commit();

                    MessageBox.Show("Thêm sản phẩm thành công!\nMã sản phẩm: " + maSP);

                    textBox1.Clear();
                    textBox1.Focus();
                }
                catch (Exception ex)
                {
                    try
                    {
                        tran.Rollback();
                    }
                    catch { }

                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}