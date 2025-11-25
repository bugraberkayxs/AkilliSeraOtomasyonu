namespace AkilliSeraOtomasyonu
{
	partial class FormUrunYonetimi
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
			this.txtUrunAdi = new System.Windows.Forms.TextBox();
			this.txtKategori = new System.Windows.Forms.TextBox();
			this.dtpEkimTarihi = new System.Windows.Forms.DateTimePicker();
			this.dtpHasatTarihi = new System.Windows.Forms.DateTimePicker();
			this.btnUrunEkle = new System.Windows.Forms.Button();
			this.btnUrunSil = new System.Windows.Forms.Button();
			this.btnUrunGuncelle = new System.Windows.Forms.Button();
			this.dgvUrunler = new System.Windows.Forms.DataGridView();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
			this.SuspendLayout();
			// 
			// txtUrunAdi
			// 
			this.txtUrunAdi.Location = new System.Drawing.Point(72, 24);
			this.txtUrunAdi.Name = "txtUrunAdi";
			this.txtUrunAdi.Size = new System.Drawing.Size(100, 20);
			this.txtUrunAdi.TabIndex = 0;
			// 
			// txtKategori
			// 
			this.txtKategori.Location = new System.Drawing.Point(72, 50);
			this.txtKategori.Name = "txtKategori";
			this.txtKategori.Size = new System.Drawing.Size(100, 20);
			this.txtKategori.TabIndex = 1;
			// 
			// dtpEkimTarihi
			// 
			this.dtpEkimTarihi.Location = new System.Drawing.Point(251, 24);
			this.dtpEkimTarihi.Name = "dtpEkimTarihi";
			this.dtpEkimTarihi.Size = new System.Drawing.Size(200, 20);
			this.dtpEkimTarihi.TabIndex = 2;
			// 
			// dtpHasatTarihi
			// 
			this.dtpHasatTarihi.Location = new System.Drawing.Point(251, 52);
			this.dtpHasatTarihi.Name = "dtpHasatTarihi";
			this.dtpHasatTarihi.Size = new System.Drawing.Size(200, 20);
			this.dtpHasatTarihi.TabIndex = 3;
			this.dtpHasatTarihi.ValueChanged += new System.EventHandler(this.dtpHasatTarihi_ValueChanged);
			// 
			// btnUrunEkle
			// 
			this.btnUrunEkle.Location = new System.Drawing.Point(49, 91);
			this.btnUrunEkle.Name = "btnUrunEkle";
			this.btnUrunEkle.Size = new System.Drawing.Size(75, 23);
			this.btnUrunEkle.TabIndex = 4;
			this.btnUrunEkle.Text = "Ekle";
			this.btnUrunEkle.UseVisualStyleBackColor = true;
			this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
			// 
			// btnUrunSil
			// 
			this.btnUrunSil.Location = new System.Drawing.Point(144, 91);
			this.btnUrunSil.Name = "btnUrunSil";
			this.btnUrunSil.Size = new System.Drawing.Size(75, 23);
			this.btnUrunSil.TabIndex = 5;
			this.btnUrunSil.Text = "Sil";
			this.btnUrunSil.UseVisualStyleBackColor = true;
			this.btnUrunSil.Click += new System.EventHandler(this.btnUrunSil_Click);
			// 
			// btnUrunGuncelle
			// 
			this.btnUrunGuncelle.Location = new System.Drawing.Point(243, 91);
			this.btnUrunGuncelle.Name = "btnUrunGuncelle";
			this.btnUrunGuncelle.Size = new System.Drawing.Size(75, 23);
			this.btnUrunGuncelle.TabIndex = 6;
			this.btnUrunGuncelle.Text = "Güncelle";
			this.btnUrunGuncelle.UseVisualStyleBackColor = true;
			this.btnUrunGuncelle.Click += new System.EventHandler(this.btnUrunGuncelle_Click);
			// 
			// dgvUrunler
			// 
			this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvUrunler.Location = new System.Drawing.Point(5, 162);
			this.dgvUrunler.MultiSelect = false;
			this.dgvUrunler.Name = "dgvUrunler";
			this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvUrunler.Size = new System.Drawing.Size(532, 150);
			this.dgvUrunler.TabIndex = 7;
			this.dgvUrunler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellContentClick);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(12, 31);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(33, 13);
			this.label1.TabIndex = 8;
			this.label1.Text = "Ürün:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(12, 57);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(49, 13);
			this.label2.TabIndex = 9;
			this.label2.Text = "Kategori:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(178, 31);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(62, 13);
			this.label3.TabIndex = 10;
			this.label3.Text = "Ekim Tarihi:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(178, 58);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(67, 13);
			this.label4.TabIndex = 11;
			this.label4.Text = "Hasat Tarihi:";
			// 
			// FormUrunYonetimi
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(549, 323);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.dgvUrunler);
			this.Controls.Add(this.btnUrunGuncelle);
			this.Controls.Add(this.btnUrunSil);
			this.Controls.Add(this.btnUrunEkle);
			this.Controls.Add(this.dtpHasatTarihi);
			this.Controls.Add(this.dtpEkimTarihi);
			this.Controls.Add(this.txtKategori);
			this.Controls.Add(this.txtUrunAdi);
			this.Name = "FormUrunYonetimi";
			this.Text = "FormUrunYonetimi";
			this.Load += new System.EventHandler(this.FormUrunYonetimi_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtUrunAdi;
		private System.Windows.Forms.TextBox txtKategori;
		private System.Windows.Forms.DateTimePicker dtpEkimTarihi;
		private System.Windows.Forms.DateTimePicker dtpHasatTarihi;
		private System.Windows.Forms.Button btnUrunEkle;
		private System.Windows.Forms.Button btnUrunSil;
		private System.Windows.Forms.Button btnUrunGuncelle;
		private System.Windows.Forms.DataGridView dgvUrunler;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
	}
}