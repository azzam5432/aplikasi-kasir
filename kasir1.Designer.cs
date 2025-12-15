namespace tugas_kp_1
{
    partial class kasir1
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnlogout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtquantitas = new System.Windows.Forms.TextBox();
            this.txths = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnmasukkan = new System.Windows.Forms.Button();
            this.btnreset = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblth = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtub = new System.Windows.Forms.TextBox();
            this.btnbayar = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.lblkembalian = new System.Windows.Forms.Label();
            this.btnsimpan = new System.Windows.Forms.Button();
            this.txtnp = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cbnb = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbnp = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnlogout);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(-1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(233, 630);
            this.panel1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(60, 221);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 38);
            this.label1.TabIndex = 5;
            this.label1.Text = "Kasir";
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.LightCoral;
            this.btnlogout.FlatAppearance.BorderSize = 0;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Location = new System.Drawing.Point(47, 369);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(132, 37);
            this.btnlogout.TabIndex = 4;
            this.btnlogout.Text = "Logout";
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::tugas_kp_1.Properties.Resources.keran_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(47, 64);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(132, 125);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(243, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(225, 32);
            this.label2.TabIndex = 6;
            this.label2.Text = "Kelola Transaksi";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(249, 243);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(719, 200);
            this.dataGridView1.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(457, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Harga Satuan";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(259, 159);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Quantitas";
            // 
            // txtquantitas
            // 
            this.txtquantitas.Location = new System.Drawing.Point(262, 178);
            this.txtquantitas.Name = "txtquantitas";
            this.txtquantitas.Size = new System.Drawing.Size(109, 22);
            this.txtquantitas.TabIndex = 11;
            // 
            // txths
            // 
            this.txths.Location = new System.Drawing.Point(460, 176);
            this.txths.Name = "txths";
            this.txths.Size = new System.Drawing.Size(160, 22);
            this.txths.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(248, 220);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 20);
            this.label7.TabIndex = 14;
            this.label7.Text = "Keranjang";
            // 
            // btnmasukkan
            // 
            this.btnmasukkan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmasukkan.Location = new System.Drawing.Point(831, 100);
            this.btnmasukkan.Name = "btnmasukkan";
            this.btnmasukkan.Size = new System.Drawing.Size(137, 45);
            this.btnmasukkan.TabIndex = 15;
            this.btnmasukkan.Text = "Masukkan";
            this.btnmasukkan.UseVisualStyleBackColor = true;
            this.btnmasukkan.Click += new System.EventHandler(this.btnmasukkan_Click);
            // 
            // btnreset
            // 
            this.btnreset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreset.Location = new System.Drawing.Point(831, 153);
            this.btnreset.Name = "btnreset";
            this.btnreset.Size = new System.Drawing.Size(137, 45);
            this.btnreset.TabIndex = 16;
            this.btnreset.Text = "Reset";
            this.btnreset.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(781, 29);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "label8";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(595, 464);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(125, 25);
            this.label9.TabIndex = 18;
            this.label9.Text = "Total Harga :";
            // 
            // lblth
            // 
            this.lblth.AutoSize = true;
            this.lblth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblth.Location = new System.Drawing.Point(742, 464);
            this.lblth.Name = "lblth";
            this.lblth.Size = new System.Drawing.Size(19, 25);
            this.lblth.TabIndex = 19;
            this.lblth.Text = "-";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(247, 501);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(126, 25);
            this.label10.TabIndex = 20;
            this.label10.Text = "Uang Bayar :";
            // 
            // txtub
            // 
            this.txtub.Location = new System.Drawing.Point(393, 504);
            this.txtub.Name = "txtub";
            this.txtub.Size = new System.Drawing.Size(186, 22);
            this.txtub.TabIndex = 21;
            // 
            // btnbayar
            // 
            this.btnbayar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbayar.Location = new System.Drawing.Point(251, 568);
            this.btnbayar.Name = "btnbayar";
            this.btnbayar.Size = new System.Drawing.Size(122, 48);
            this.btnbayar.TabIndex = 22;
            this.btnbayar.Text = "Bayar";
            this.btnbayar.UseVisualStyleBackColor = true;
            this.btnbayar.Click += new System.EventHandler(this.btnbayar_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(595, 501);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(116, 25);
            this.label11.TabIndex = 23;
            this.label11.Text = "Kembalian :";
            // 
            // lblkembalian
            // 
            this.lblkembalian.AutoSize = true;
            this.lblkembalian.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblkembalian.Location = new System.Drawing.Point(742, 501);
            this.lblkembalian.Name = "lblkembalian";
            this.lblkembalian.Size = new System.Drawing.Size(19, 25);
            this.lblkembalian.TabIndex = 24;
            this.lblkembalian.Text = "-";
            // 
            // btnsimpan
            // 
            this.btnsimpan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsimpan.Location = new System.Drawing.Point(831, 568);
            this.btnsimpan.Name = "btnsimpan";
            this.btnsimpan.Size = new System.Drawing.Size(122, 48);
            this.btnsimpan.TabIndex = 25;
            this.btnsimpan.Text = "Simpan";
            this.btnsimpan.UseVisualStyleBackColor = true;
            // 
            // txtnp
            // 
            this.txtnp.Location = new System.Drawing.Point(262, 123);
            this.txtnp.Name = "txtnp";
            this.txtnp.Size = new System.Drawing.Size(160, 22);
            this.txtnp.TabIndex = 27;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(259, 102);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(97, 16);
            this.label12.TabIndex = 26;
            this.label12.Text = "Nama Pembeli";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(457, 102);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(90, 16);
            this.label13.TabIndex = 28;
            this.label13.Text = "Nama barang";
            // 
            // cbnb
            // 
            this.cbnb.Location = new System.Drawing.Point(460, 123);
            this.cbnb.Name = "cbnb";
            this.cbnb.Size = new System.Drawing.Size(121, 24);
            this.cbnb.TabIndex = 32;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(247, 459);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 25);
            this.label6.TabIndex = 30;
            this.label6.Text = "Nama  :";
            // 
            // cbnp
            // 
            this.cbnp.FormattingEnabled = true;
            this.cbnp.Location = new System.Drawing.Point(333, 464);
            this.cbnp.Name = "cbnp";
            this.cbnp.Size = new System.Drawing.Size(246, 24);
            this.cbnp.TabIndex = 31;
            this.cbnp.SelectedIndexChanged += new System.EventHandler(this.cbnp_SelectedIndexChanged);
            // 
            // kasir1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 628);
            this.Controls.Add(this.cbnp);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbnb);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtnp);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.btnsimpan);
            this.Controls.Add(this.lblkembalian);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnbayar);
            this.Controls.Add(this.txtub);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblth);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnreset);
            this.Controls.Add(this.btnmasukkan);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txths);
            this.Controls.Add(this.txtquantitas);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Name = "kasir1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "kasir1";
            this.Load += new System.EventHandler(this.kasir1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtquantitas;
        private System.Windows.Forms.TextBox txths;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnmasukkan;
        private System.Windows.Forms.Button btnreset;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblth;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtub;
        private System.Windows.Forms.Button btnbayar;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblkembalian;
        private System.Windows.Forms.Button btnsimpan;
        private System.Windows.Forms.TextBox txtnp;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbnb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbnp;
    }
}