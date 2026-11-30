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
    public partial class frmBanHang : Form
    {
        string connStr = @"Data Source=ANH;Initial Catalog=QLCuaHang;Integrated Security=True;TrustServerCertificate=True";

        public frmBanHang()
        {
            InitializeComponent();

            btnTao.Click += btnTao_Click;
            btnThem.Click += btnThem_Click;
            btnHuy.Click += btnHuy_Click;
            btnThanhToan.Click += btnThanhToan_Click;

            txtMaHD.Enabled = false;
            cboMaSP.Enabled = false;
            txtSoLuong.Enabled = false;

            btnThem.Enabled = false;
            btnHuy.Enabled = false;
            btnThanhToan.Enabled = false;
        }

        // TẠO HÓA ĐƠN MỚI
        private void btnTao_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                try
                {
                    // Tạo mã hóa đơn mới dạng HD001, HD002...
                    string sqlMa = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT,
                    SUBSTRING(MaHD, 3, 8))), 0) + 1
                FROM HOADON
                WHERE MaHD LIKE 'HD%'";

                    SqlCommand cmdMa = new SqlCommand(sqlMa, conn);
                    int soMa = Convert.ToInt32(cmdMa.ExecuteScalar());
                    string maHD = "HD" + soMa.ToString("D3");

                    // Thêm hóa đơn
                    string sql = @"
                INSERT INTO HOADON (MaHD)
                VALUES (@MaHD)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                    cmd.ExecuteNonQuery();

                    txtMaHD.Text = maHD;

                    // Cho phép nhập chi tiết hóa đơn
                    cboMaSP.Enabled = true;
                    txtSoLuong.Enabled = true;
                    btnThem.Enabled = true;
                    btnHuy.Enabled = true;
                    btnThanhToan.Enabled = true;

                    LoadSanPham();

                    MessageBox.Show("Tạo hóa đơn thành công! Mã hóa đơn: " + maHD);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tạo hóa đơn: " + ex.Message);
                }
            }
        }

        // HIỂN THỊ MÃ SẢN PHẨM

        private void LoadSanPham()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT MaSP, TenSP FROM SANPHAM";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboMaSP.DataSource = dt;
                cboMaSP.DisplayMember = "MaSP"; // Hiển thị mã sản phẩm
                cboMaSP.ValueMember = "MaSP";   // Giá trị được chọn là mã sản phẩm
                cboMaSP.SelectedIndex = -1;
            }
        }


        // THÊM SẢN PHẨM VÀO HÓA ĐƠN
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text)
                || cboMaSP.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng tạo hóa đơn và chọn sản phẩm!");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong)
                || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!");
                return;
            }

            string maHD = txtMaHD.Text.Trim();
            string maSP = cboMaSP.SelectedValue.ToString();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Kiểm tra hóa đơn chưa thanh toán
                        string sqlHD = @"
                    SELECT COUNT(*)
                    FROM HOADON
                    WHERE MaHD = @MaHD
                      AND TinhTrangThanhToan = N'Chưa thanh toán'";

                        using (SqlCommand cmd = new SqlCommand(sqlHD, conn, tran))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;

                            if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                                throw new Exception("Hóa đơn không hợp lệ hoặc đã thanh toán.");
                        }

                        // Kiểm tra tồn kho hôm nay
                        string sqlTon = @"
                    SELECT SLDau + SLNhap - SLBAN
                    FROM TONKHO WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaSP = @MaSP AND NgayTon = @NgayTon";

                        object ton;

                        using (SqlCommand cmd = new SqlCommand(sqlTon, conn, tran))
                        {
                            cmd.Parameters.Add("@MaSP", SqlDbType.VarChar, 10).Value = maSP;
                            cmd.Parameters.Add("@NgayTon", SqlDbType.Date).Value = DateTime.Today;

                            ton = cmd.ExecuteScalar();
                        }

                        if (ton == null || ton == DBNull.Value)
                            throw new Exception("Sản phẩm chưa có tồn kho hôm nay.");

                        if (soLuong > Convert.ToInt32(ton))
                            throw new Exception("Số lượng bán vượt quá tồn kho.");

                        // Thêm chi tiết hóa đơn
                        string sqlCT = @"
                    INSERT INTO CHITIET_HOADON (MaHD, MaSP, SoLuong)
                    VALUES (@MaHD, @MaSP, @SoLuong)";

                        using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                            cmd.Parameters.Add("@MaSP", SqlDbType.VarChar, 10).Value = maSP;
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                            cmd.ExecuteNonQuery();
                        }

                        // Cập nhật số lượng bán
                        string sqlUpdate = @"
                    UPDATE TONKHO
                    SET SLBAN = SLBAN + @SoLuong
                    WHERE MaSP = @MaSP AND NgayTon = @NgayTon";

                        using (SqlCommand cmd = new SqlCommand(sqlUpdate, conn, tran))
                        {
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                            cmd.Parameters.Add("@MaSP", SqlDbType.VarChar, 10).Value = maSP;
                            cmd.Parameters.Add("@NgayTon", SqlDbType.Date).Value = DateTime.Today;
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        MessageBox.Show("Thêm sản phẩm vào hóa đơn thành công!");
                        txtSoLuong.Clear();
                    }
                    catch (Exception ex)
                    {
                        try { tran.Rollback(); } catch { }
                        MessageBox.Show("Lỗi thêm sản phẩm: " + ex.Message);
                    }
                }
            }
        }

        // HỦY HÓA ĐƠN

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
                return;

            string maHD = txtMaHD.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlCheck = @"
                    SELECT COUNT(*)
                    FROM HOADON
                    WHERE MaHD = @MaHD
                      AND TinhTrangThanhToan = N'Chưa thanh toán'";

                        using (SqlCommand cmd = new SqlCommand(sqlCheck, conn, tran))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;

                            if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                                throw new Exception("Hóa đơn không ở trạng thái chờ thanh toán.");
                        }

                        // Hoàn lại số lượng bán, cộng gộp nếu có nhiều chi tiết
                        string sqlHoan = @"
                    UPDATE tk
                    SET tk.SLBAN = tk.SLBAN - ct.TongSoLuong
                    FROM TONKHO tk
                    INNER JOIN
                    (
                        SELECT MaSP, SUM(SoLuong) AS TongSoLuong
                        FROM CHITIET_HOADON
                        WHERE MaHD = @MaHD
                        GROUP BY MaSP
                    ) ct ON ct.MaSP = tk.MaSP
                    WHERE tk.NgayTon = @NgayTon";

                        using (SqlCommand cmd = new SqlCommand(sqlHoan, conn, tran))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                            cmd.Parameters.Add("@NgayTon", SqlDbType.Date).Value = DateTime.Today;
                            cmd.ExecuteNonQuery();
                        }

                        string sqlCT = "DELETE FROM CHITIET_HOADON WHERE MaHD = @MaHD";

                        using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                            cmd.ExecuteNonQuery();
                        }

                        string sqlHD = @"
                    DELETE FROM HOADON
                    WHERE MaHD = @MaHD
                      AND TinhTrangThanhToan = N'Chưa thanh toán'";

                        using (SqlCommand cmd = new SqlCommand(sqlHD, conn, tran))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        txtMaHD.Clear();
                        txtSoLuong.Clear();
                        cboMaSP.SelectedIndex = -1;

                        cboMaSP.Enabled = false;
                        txtSoLuong.Enabled = false;
                        btnThem.Enabled = false;
                        btnHuy.Enabled = false;
                        btnThanhToan.Enabled = false;

                        MessageBox.Show("Đã hủy hóa đơn!");
                    }
                    catch (Exception ex)
                    {
                        try { tran.Rollback(); } catch { }
                        MessageBox.Show("Lỗi hủy hóa đơn: " + ex.Message);
                    }
                }
            }
        }


        // THANH TOÁN

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng tạo hóa đơn trước!");
                return;
            }

            string maHD = txtMaHD.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
            UPDATE HOADON
            SET TinhTrangThanhToan = N'Đã thanh toán'
            WHERE MaHD = @MaHD
              AND TinhTrangThanhToan = N'Chưa thanh toán'
              AND EXISTS
              (
                  SELECT 1
                  FROM CHITIET_HOADON
                  WHERE CHITIET_HOADON.MaHD = HOADON.MaHD
              )";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Thanh toán thành công!");

                        txtMaHD.Clear();
                        txtSoLuong.Clear();
                        cboMaSP.SelectedIndex = -1;

                        cboMaSP.Enabled = false;
                        txtSoLuong.Enabled = false;
                        btnThem.Enabled = false;
                        btnHuy.Enabled = false;
                        btnThanhToan.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Hóa đơn chưa có sản phẩm hoặc đã thanh toán.");
                    }
                }
            }
        }

    }
}
