using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace AkilliSeraOtomasyonu
{
	public partial class Form1 : Form
	{
		string connectionString = "Server=DESKTOP-JPTISJ0\\SQLEXPRESS;Database=AkilliSeraDB;Trusted_Connection=True;";

		public Form1()
		{
			InitializeComponent();
			

			progressSicaklık.Maximum = 100;
			progressNem.Maximum = 100;
			lblUyari.ForeColor = System.Drawing.Color.Red;
			timer1.Interval = 5000;
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			GecmisVerileriYukle();
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			if (float.TryParse(txtSicaklik.Text, out float sicaklik) &&
				float.TryParse(txtNem.Text, out float nem))
			{
				bool otomatikIslemYapildi = false;

				if (sicaklik > 28)
				{
					KayitEkle("Sulama", "Otomatik");
					otomatikIslemYapildi = true;
				}

				if (nem < 35)
				{
					KayitEkle("Gübreleme", "Otomatik");
					otomatikIslemYapildi = true;
				}

				if (otomatikIslemYapildi)
					GecmisVerileriYukle();
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (float.TryParse(txtSicaklik.Text, out float sicaklik) &&
			  float.TryParse(txtNem.Text, out float nem))
			{
				

				progressSicaklık.Value = Math.Min((int)sicaklik, progressSicaklık.Maximum);
				progressNem.Value = Math.Min((int)nem, progressNem.Maximum);

				// Uyarı
				lblUyari.Text = "";
				if (sicaklik > 28)
					lblUyari.Text += "⚠️ Sıcaklık çok yüksek!\n";
				if (nem < 35)
					lblUyari.Text += "⚠️ Nem çok düşük!";
			}
			else
			{
				MessageBox.Show("Geçerli sıcaklık ve nem değerleri giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnSulamaYap_Click(object sender, EventArgs e)
		{
			KayitEkle("Sulama", "Manuel");
			GecmisVerileriYukle();
		}

		private void btnGubreleYap_Click(object sender, EventArgs e)
		{
			KayitEkle("Gübreleme", "Manuel");
			GecmisVerileriYukle();
		}

		private void checkBoxOtomatikMod_CheckedChanged(object sender, EventArgs e)
		{
			timer1.Enabled = checkBoxOtomatikMod.Checked;
			lstIslemGecmisi.Items.Add($"{DateTime.Now}: Otomatik mod {(checkBoxOtomatikMod.Checked ? "aktif" : "pasif")} edildi.");
		}
		private void KayitEkle(string islemTipi, string mod)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "INSERT INTO IslemGecmisi (IslemTipi, Mod, TarihZaman) VALUES (@tip, @mod, @zaman)";
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@tip", islemTipi);
				cmd.Parameters.AddWithValue("@mod", mod);
				cmd.Parameters.AddWithValue("@zaman", DateTime.Now);

				conn.Open();
				cmd.ExecuteNonQuery();
				conn.Close();
			}
		}
		private void GecmisVerileriYukle()
		{
			lstIslemGecmisi.Items.Clear();

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT * FROM IslemGecmisi ORDER BY TarihZaman DESC";
				SqlCommand cmd = new SqlCommand(query, conn);

				conn.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				while (reader.Read())
				{
					string satir = $"{reader["TarihZaman"]}: {reader["IslemTipi"]} - {reader["Mod"]}";
					lstIslemGecmisi.Items.Add(satir);
				}
				conn.Close();
			}
		}

		private void btnUrunYonetim_Click(object sender, EventArgs e)
		{
			FormUrunYonetimi urunForm = new FormUrunYonetimi();
			urunForm.Show();
		}
	}
}
