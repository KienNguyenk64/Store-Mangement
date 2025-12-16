namespace _10_Nguyễn_Trung_Kiên
{
    partial class FrmTKTTPhieuXuat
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
            this.cbMH = new System.Windows.Forms.ComboBox();
            this.dateNX = new System.Windows.Forms.DateTimePicker();
            this.dattkpx = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTK = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dattkpx)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(222, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(368, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "TÌM KIẾM THÔNG TIN PHIẾU XUẤT";
            // 
            // cbMH
            // 
            this.cbMH.FormattingEnabled = true;
            this.cbMH.Location = new System.Drawing.Point(259, 103);
            this.cbMH.Name = "cbMH";
            this.cbMH.Size = new System.Drawing.Size(285, 24);
            this.cbMH.TabIndex = 1;
            this.cbMH.SelectedIndexChanged += new System.EventHandler(this.cbMH_SelectedIndexChanged);
            // 
            // dateNX
            // 
            this.dateNX.Location = new System.Drawing.Point(259, 149);
            this.dateNX.Name = "dateNX";
            this.dateNX.Size = new System.Drawing.Size(285, 22);
            this.dateNX.TabIndex = 2;
            // 
            // dattkpx
            // 
            this.dattkpx.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dattkpx.Location = new System.Drawing.Point(108, 200);
            this.dattkpx.Name = "dattkpx";
            this.dattkpx.RowHeadersWidth = 51;
            this.dattkpx.RowTemplate.Height = 24;
            this.dattkpx.Size = new System.Drawing.Size(652, 238);
            this.dattkpx.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(103, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mã mặt hàng";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(103, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Ngày xuất";
            // 
            // btnTK
            // 
            this.btnTK.Location = new System.Drawing.Point(602, 104);
            this.btnTK.Name = "btnTK";
            this.btnTK.Size = new System.Drawing.Size(118, 44);
            this.btnTK.TabIndex = 4;
            this.btnTK.Text = "Tìm Kiếm";
            this.btnTK.UseVisualStyleBackColor = true;
            this.btnTK.Click += new System.EventHandler(this.btnTK_Click);
            // 
            // FrmTKTTPhieuXuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTK);
            this.Controls.Add(this.dattkpx);
            this.Controls.Add(this.dateNX);
            this.Controls.Add(this.cbMH);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmTKTTPhieuXuat";
            this.Text = "FrmTKTTPhieuXuat";
            this.Load += new System.EventHandler(this.FrmTKTTPhieuXuat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dattkpx)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbMH;
        private System.Windows.Forms.DateTimePicker dateNX;
        private System.Windows.Forms.DataGridView dattkpx;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTK;
    }
}