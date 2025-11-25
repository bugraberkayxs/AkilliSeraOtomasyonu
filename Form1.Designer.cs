namespace AkilliSeraOtomasyonu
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
			this.components = new System.ComponentModel.Container();
			this.lblSıcaklık = new System.Windows.Forms.Label();
			this.lblNem = new System.Windows.Forms.Label();
			this.progressSicaklık = new System.Windows.Forms.ProgressBar();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.progressNem = new System.Windows.Forms.ProgressBar();
			this.lblUyari = new System.Windows.Forms.Label();
			this.txtSicaklik = new System.Windows.Forms.TextBox();
			this.txtNem = new System.Windows.Forms.TextBox();
			this.btnGonder = new System.Windows.Forms.Button();
			this.checkBoxOtomatikMod = new System.Windows.Forms.CheckBox();
			this.btnSulamaYap = new System.Windows.Forms.Button();
			this.btnGubreleYap = new System.Windows.Forms.Button();
			this.lstIslemGecmisi = new System.Windows.Forms.ListBox();
			this.btnUrunYonetim = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblSıcaklık
			// 
			this.lblSıcaklık.AutoSize = true;
			this.lblSıcaklık.Location = new System.Drawing.Point(351, 9);
			this.lblSıcaklık.Name = "lblSıcaklık";
			this.lblSıcaklık.Size = new System.Drawing.Size(47, 13);
			this.lblSıcaklık.TabIndex = 0;
			this.lblSıcaklık.Text = "Sıcaklık:";
			// 
			// lblNem
			// 
			this.lblNem.AutoSize = true;
			this.lblNem.Location = new System.Drawing.Point(351, 34);
			this.lblNem.Name = "lblNem";
			this.lblNem.Size = new System.Drawing.Size(32, 13);
			this.lblNem.TabIndex = 1;
			this.lblNem.Text = "Nem:";
			// 
			// progressSicaklık
			// 
			this.progressSicaklık.Location = new System.Drawing.Point(417, 102);
			this.progressSicaklık.Name = "progressSicaklık";
			this.progressSicaklık.Size = new System.Drawing.Size(100, 23);
			this.progressSicaklık.TabIndex = 2;
			// 
			// timer1
			// 
			this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
			// 
			// progressNem
			// 
			this.progressNem.Location = new System.Drawing.Point(417, 148);
			this.progressNem.Name = "progressNem";
			this.progressNem.Size = new System.Drawing.Size(100, 23);
			this.progressNem.TabIndex = 3;
			// 
			// lblUyari
			// 
			this.lblUyari.AutoSize = true;
			this.lblUyari.Location = new System.Drawing.Point(430, 199);
			this.lblUyari.Name = "lblUyari";
			this.lblUyari.Size = new System.Drawing.Size(35, 13);
			this.lblUyari.TabIndex = 4;
			this.lblUyari.Text = "label1";
			// 
			// txtSicaklik
			// 
			this.txtSicaklik.Location = new System.Drawing.Point(417, 8);
			this.txtSicaklik.Name = "txtSicaklik";
			this.txtSicaklik.Size = new System.Drawing.Size(100, 20);
			this.txtSicaklik.TabIndex = 5;
			// 
			// txtNem
			// 
			this.txtNem.Location = new System.Drawing.Point(417, 34);
			this.txtNem.Name = "txtNem";
			this.txtNem.Size = new System.Drawing.Size(100, 20);
			this.txtNem.TabIndex = 6;
			// 
			// btnGonder
			// 
			this.btnGonder.Location = new System.Drawing.Point(433, 60);
			this.btnGonder.Name = "btnGonder";
			this.btnGonder.Size = new System.Drawing.Size(75, 23);
			this.btnGonder.TabIndex = 7;
			this.btnGonder.Text = "Gönder";
			this.btnGonder.UseVisualStyleBackColor = true;
			this.btnGonder.Click += new System.EventHandler(this.button1_Click);
			// 
			// checkBoxOtomatikMod
			// 
			this.checkBoxOtomatikMod.AutoSize = true;
			this.checkBoxOtomatikMod.Location = new System.Drawing.Point(117, 109);
			this.checkBoxOtomatikMod.Name = "checkBoxOtomatikMod";
			this.checkBoxOtomatikMod.Size = new System.Drawing.Size(80, 17);
			this.checkBoxOtomatikMod.TabIndex = 8;
			this.checkBoxOtomatikMod.Text = "checkBox1";
			this.checkBoxOtomatikMod.UseVisualStyleBackColor = true;
			this.checkBoxOtomatikMod.CheckedChanged += new System.EventHandler(this.checkBoxOtomatikMod_CheckedChanged);
			// 
			// btnSulamaYap
			// 
			this.btnSulamaYap.Location = new System.Drawing.Point(4, 8);
			this.btnSulamaYap.Name = "btnSulamaYap";
			this.btnSulamaYap.Size = new System.Drawing.Size(107, 23);
			this.btnSulamaYap.TabIndex = 9;
			this.btnSulamaYap.Text = "Sulama Başlat";
			this.btnSulamaYap.UseVisualStyleBackColor = true;
			this.btnSulamaYap.Click += new System.EventHandler(this.btnSulamaYap_Click);
			// 
			// btnGubreleYap
			// 
			this.btnGubreleYap.Location = new System.Drawing.Point(4, 37);
			this.btnGubreleYap.Name = "btnGubreleYap";
			this.btnGubreleYap.Size = new System.Drawing.Size(107, 23);
			this.btnGubreleYap.TabIndex = 10;
			this.btnGubreleYap.Text = "Gübreleme Başlat";
			this.btnGubreleYap.UseVisualStyleBackColor = true;
			this.btnGubreleYap.Click += new System.EventHandler(this.btnGubreleYap_Click);
			// 
			// lstIslemGecmisi
			// 
			this.lstIslemGecmisi.FormattingEnabled = true;
			this.lstIslemGecmisi.Location = new System.Drawing.Point(117, 8);
			this.lstIslemGecmisi.Name = "lstIslemGecmisi";
			this.lstIslemGecmisi.Size = new System.Drawing.Size(228, 95);
			this.lstIslemGecmisi.TabIndex = 11;
			// 
			// btnUrunYonetim
			// 
			this.btnUrunYonetim.Location = new System.Drawing.Point(13, 217);
			this.btnUrunYonetim.Name = "btnUrunYonetim";
			this.btnUrunYonetim.Size = new System.Drawing.Size(98, 23);
			this.btnUrunYonetim.TabIndex = 12;
			this.btnUrunYonetim.Text = "Ürün Yönetimi";
			this.btnUrunYonetim.UseVisualStyleBackColor = true;
			this.btnUrunYonetim.Click += new System.EventHandler(this.btnUrunYonetim_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(538, 252);
			this.Controls.Add(this.btnUrunYonetim);
			this.Controls.Add(this.lstIslemGecmisi);
			this.Controls.Add(this.btnGubreleYap);
			this.Controls.Add(this.btnSulamaYap);
			this.Controls.Add(this.checkBoxOtomatikMod);
			this.Controls.Add(this.btnGonder);
			this.Controls.Add(this.txtNem);
			this.Controls.Add(this.txtSicaklik);
			this.Controls.Add(this.lblUyari);
			this.Controls.Add(this.progressNem);
			this.Controls.Add(this.progressSicaklık);
			this.Controls.Add(this.lblNem);
			this.Controls.Add(this.lblSıcaklık);
			this.Name = "Form1";
			this.Text = "Form1";
			this.Load += new System.EventHandler(this.Form1_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblSıcaklık;
		private System.Windows.Forms.Label lblNem;
		private System.Windows.Forms.ProgressBar progressSicaklık;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.ProgressBar progressNem;
		private System.Windows.Forms.Label lblUyari;
		private System.Windows.Forms.TextBox txtSicaklik;
		private System.Windows.Forms.TextBox txtNem;
		private System.Windows.Forms.Button btnGonder;
		private System.Windows.Forms.CheckBox checkBoxOtomatikMod;
		private System.Windows.Forms.Button btnSulamaYap;
		private System.Windows.Forms.Button btnGubreleYap;
		private System.Windows.Forms.ListBox lstIslemGecmisi;
		private System.Windows.Forms.Button btnUrunYonetim;
	}
}

