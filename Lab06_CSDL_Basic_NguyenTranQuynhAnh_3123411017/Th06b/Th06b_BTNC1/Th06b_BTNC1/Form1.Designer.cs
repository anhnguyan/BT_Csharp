namespace Th06b_BTNC1
{
    partial class frmDSLop
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.lvDSLop = new System.Windows.Forms.ListView();
            this.btnThoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(72, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Hiển thị dữ liệu";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // lvDSLop
            // 
            this.lvDSLop.FullRowSelect = true;
            this.lvDSLop.GridLines = true;
            this.lvDSLop.HideSelection = false;
            this.lvDSLop.Location = new System.Drawing.Point(72, 57);
            this.lvDSLop.MultiSelect = false;
            this.lvDSLop.Name = "lvDSLop";
            this.lvDSLop.Size = new System.Drawing.Size(587, 297);
            this.lvDSLop.TabIndex = 1;
            this.lvDSLop.UseCompatibleStateImageBehavior = false;
            this.lvDSLop.View = System.Windows.Forms.View.Details;
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(584, 370);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 23);
            this.btnThoat.TabIndex = 2;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            // 
            // frmDSLop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.lvDSLop);
            this.Controls.Add(this.button1);
            this.Name = "frmDSLop";
            this.Text = "Danh sách Lớp";
            this.Load += new System.EventHandler(this.frmDSLop_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListView lvDSLop;
        private System.Windows.Forms.Button btnThoat;
    }
}

