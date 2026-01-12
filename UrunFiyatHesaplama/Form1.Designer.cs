namespace UrunFiyatHesaplama
{
    partial class Form1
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbOgrenciIndirim = new System.Windows.Forms.CheckBox();
            this.cbOTV = new System.Windows.Forms.CheckBox();
            this.cbKDV = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtUrunFiyat = new System.Windows.Forms.TextBox();
            this.txtSonFiyat = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(165, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ürün Fiyatı:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(211, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(353, 32);
            this.label1.TabIndex = 3;
            this.label1.Text = "ÜRÜN FİYAT HESAPLAMA";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbOgrenciIndirim);
            this.groupBox1.Controls.Add(this.cbOTV);
            this.groupBox1.Controls.Add(this.cbKDV);
            this.groupBox1.Location = new System.Drawing.Point(273, 144);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(142, 140);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ekler";
            // 
            // cbOgrenciIndirim
            // 
            this.cbOgrenciIndirim.AutoSize = true;
            this.cbOgrenciIndirim.Font = new System.Drawing.Font("Modern No. 20", 7F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOgrenciIndirim.Location = new System.Drawing.Point(6, 102);
            this.cbOgrenciIndirim.Name = "cbOgrenciIndirim";
            this.cbOgrenciIndirim.Size = new System.Drawing.Size(136, 17);
            this.cbOgrenciIndirim.TabIndex = 2;
            this.cbOgrenciIndirim.Text = "Öğrenci İndirimi(%20)";
            this.cbOgrenciIndirim.UseVisualStyleBackColor = true;
            this.cbOgrenciIndirim.CheckedChanged += new System.EventHandler(this.chbChecked);
            // 
            // cbOTV
            // 
            this.cbOTV.AutoSize = true;
            this.cbOTV.Font = new System.Drawing.Font("Modern No. 20", 8.249999F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOTV.Location = new System.Drawing.Point(6, 66);
            this.cbOTV.Name = "cbOTV";
            this.cbOTV.Size = new System.Drawing.Size(78, 18);
            this.cbOTV.TabIndex = 1;
            this.cbOTV.Text = "ÖTV(%15)";
            this.cbOTV.UseVisualStyleBackColor = true;
            this.cbOTV.CheckedChanged += new System.EventHandler(this.chbChecked);
            // 
            // cbKDV
            // 
            this.cbKDV.AutoSize = true;
            this.cbKDV.Font = new System.Drawing.Font("Modern No. 20", 8.249999F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbKDV.Location = new System.Drawing.Point(6, 29);
            this.cbKDV.Name = "cbKDV";
            this.cbKDV.Size = new System.Drawing.Size(80, 18);
            this.cbKDV.TabIndex = 0;
            this.cbKDV.Text = "KDV(%18)";
            this.cbKDV.UseVisualStyleBackColor = true;
            this.cbKDV.CheckedChanged += new System.EventHandler(this.chbChecked);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(176, 297);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "Son Fiyatı:";
            // 
            // txtUrunFiyat
            // 
            this.txtUrunFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunFiyat.Location = new System.Drawing.Point(273, 96);
            this.txtUrunFiyat.Name = "txtUrunFiyat";
            this.txtUrunFiyat.Size = new System.Drawing.Size(163, 26);
            this.txtUrunFiyat.TabIndex = 7;
            this.txtUrunFiyat.TextChanged += new System.EventHandler(this.txtUrunFiyat_TextChanged);
            // 
            // txtSonFiyat
            // 
            this.txtSonFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSonFiyat.Location = new System.Drawing.Point(273, 293);
            this.txtSonFiyat.Name = "txtSonFiyat";
            this.txtSonFiyat.Size = new System.Drawing.Size(163, 26);
            this.txtSonFiyat.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtSonFiyat);
            this.Controls.Add(this.txtUrunFiyat);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox cbOgrenciIndirim;
        private System.Windows.Forms.CheckBox cbOTV;
        private System.Windows.Forms.CheckBox cbKDV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtUrunFiyat;
        private System.Windows.Forms.TextBox txtSonFiyat;
    }
}

