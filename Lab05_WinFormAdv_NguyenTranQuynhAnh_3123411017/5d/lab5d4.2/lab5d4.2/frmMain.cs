
using System;
using System.Windows.Forms;

namespace lab5d4._2
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

            // Gắn sự kiện cho các mục menu
            bài11ToolStripMenuItem.Click += bai11_Click;
            thoátChươngTrìnhToolStripMenuItem.Click += thoat_Click;
        }

        // Mở Form Bài 1.1
        private void bai11_Click(object sender, EventArgs e)
        {
            lab5.frmBai1 f = new lab5.frmBai1();
            f.ShowDialog();
        }

        // Thoát chương trình
        private void thoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                "Bạn có muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
    }
}
