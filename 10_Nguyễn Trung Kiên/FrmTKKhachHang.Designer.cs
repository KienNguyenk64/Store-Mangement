namespace _10_Nguyễn_Trung_Kiên
{
    partial class FrmTKKhachHang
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dattk = new System.Windows.Forms.DataGridView();
            this.txttenKH = new System.Windows.Forms.TextBox();
            this.btnTK = new System.Windows.Forms.Button();
            this.btnTHoat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dattk)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(252, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(304, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "TÌM KIẾM THÔNG TIN KHÁCH HÀNG THEO TÊN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(105, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên Khách Hàng";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // dattk
            // 
            this.dattk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dattk.Location = new System.Drawing.Point(69, 148);
            this.dattk.Name = "dattk";
            this.dattk.RowHeadersWidth = 51;
            this.dattk.RowTemplate.Height = 24;
            this.dattk.Size = new System.Drawing.Size(690, 279);
            this.dattk.TabIndex = 2;
            // 
            // txttenKH
            // 
            this.txttenKH.Location = new System.Drawing.Point(236, 100);
            this.txttenKH.Name = "txttenKH";
            this.txttenKH.Size = new System.Drawing.Size(359, 22);
            this.txttenKH.TabIndex = 3;
            // 
            // btnTK
            // 
            this.btnTK.Location = new System.Drawing.Point(638, 72);
            this.btnTK.Name = "btnTK";
            this.btnTK.Size = new System.Drawing.Size(120, 23);
            this.btnTK.TabIndex = 4;
            this.btnTK.Text = "Tìm Kiếm";
            this.btnTK.UseVisualStyleBackColor = true;
            this.btnTK.Click += new System.EventHandler(this.btnTK_Click);
            // 
            // btnTHoat
            // 
            this.btnTHoat.Location = new System.Drawing.Point(638, 119);
            this.btnTHoat.Name = "btnTHoat";
            this.btnTHoat.Size = new System.Drawing.Size(120, 23);
            this.btnTHoat.TabIndex = 5;
            this.btnTHoat.Text = "Thoat";
            this.btnTHoat.UseVisualStyleBackColor = true;
            this.btnTHoat.Click += new System.EventHandler(this.btnTHoat_Click);
            // 
            // FrmTKKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTHoat);
            this.Controls.Add(this.btnTK);
            this.Controls.Add(this.txttenKH);
            this.Controls.Add(this.dattk);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmTKKhachHang";
            this.Text = "FrmTKKhachHang";
            this.Load += new System.EventHandler(this.FrmTKKhachHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dattk)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dattk;
        private System.Windows.Forms.TextBox txttenKH;
        private System.Windows.Forms.Button btnTK;
        private System.Windows.Forms.Button btnTHoat;
    }
}