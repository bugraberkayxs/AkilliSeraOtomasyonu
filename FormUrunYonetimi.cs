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

namespace AkilliSeraOtomasyonu
{
	public partial class FormUrunYonetimi : Form
	{
		string connectionString = "Server=DESKTOP-JPTISJ0\\SQLEXPRESS;Database=AkilliSeraDB;Trusted_Connection=True;";
		int seciliUrunId = -1;

		public FormUrunYonetimi()
		{
			//dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			//dgvUrunler.MultiSelect = false;
			InitializeComponent();
			UrunleriYukle();
			dgvUrunler.ClearSelection();
			dgvUrunler.SelectionChanged += dgvUrunler_SelectionChanged;


		}
		private void UrunleriYukle()
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT * FROM Urunler";
				SqlDataAdapter da = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				dgvUrunler.DataSource = dt;
			}

			seciliUrunId = -1;

			// Hata almamak için pencere hazır mı kontrolü yapılır
			if (dgvUrunler.IsHandleCreated)
			{
				this.BeginInvoke((MethodInvoker)delegate
				{
					dgvUrunler.ClearSelection();
				});
			}
		}
		private void dtpHasatTarihi_ValueChanged(object sender, EventArgs e)
		{

		}

		private void FormUrunYonetimi_Load(object sender, EventArgs e)
		{

		}

		private void btnUrunEkle_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtUrunAdi.Text) || string.IsNullOrWhiteSpace(txtKategori.Text))
			{
				MessageBox.Show("Ürün adı ve kategori boş olamaz.");
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "INSERT INTO Urunler (UrunAdi, Kategori, EkimTarihi, HasatTarihi) VALUES (@adi, @kat, @ekim, @hasat)";
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@adi", txtUrunAdi.Text);
				cmd.Parameters.AddWithValue("@kat", txtKategori.Text);
				cmd.Parameters.AddWithValue("@ekim", dtpEkimTarihi.Value);
				cmd.Parameters.AddWithValue("@hasat", dtpHasatTarihi.Value);

				conn.Open();
				cmd.ExecuteNonQuery();
			}

			UrunleriYukle();
			Temizle();
		}

		private void btnUrunSil_Click(object sender, EventArgs e)
		{
			if (seciliUrunId == -1)
			{
				MessageBox.Show("Silmek için bir ürün seçin.");
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "DELETE FROM Urunler WHERE Id = @id";
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@id", seciliUrunId);
				conn.Open();
				cmd.ExecuteNonQuery();
			}

			MessageBox.Show("Ürün silindi.");
			UrunleriYukle();
			Temizle();
		}

		private void btnUrunGuncelle_Click(object sender, EventArgs e)
		{
			if (seciliUrunId == -1)
			{
				MessageBox.Show("Güncellemek için bir ürün seçiniz.");
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "UPDATE Urunler SET UrunAdi=@urunadi,Kategori=@kategori, EkimTarihi = @ekim, HasatTarihi = @hasat WHERE Id = @id";
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@urunadi", txtUrunAdi.Text);
				cmd.Parameters.AddWithValue("@kategori", txtKategori.Text);
				cmd.Parameters.AddWithValue("@ekim", dtpEkimTarihi.Value);
				cmd.Parameters.AddWithValue("@hasat", dtpHasatTarihi.Value);
				cmd.Parameters.AddWithValue("@id", seciliUrunId);

				conn.Open();
				cmd.ExecuteNonQuery();
			}

			UrunleriYukle();
			Temizle();
		}

		private void dgvUrunler_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void dgvUrunler_SelectionChanged(object sender, EventArgs e)
		{
			if (dgvUrunler.SelectedRows.Count > 0)
			{
				var row = dgvUrunler.SelectedRows[0];

				if (row.Cells["Id"].Value != null)
				{
					seciliUrunId = Convert.ToInt32(row.Cells["Id"].Value);
					txtUrunAdi.Text = row.Cells["UrunAdi"].Value.ToString();
					txtKategori.Text = row.Cells["Kategori"].Value.ToString();
					dtpEkimTarihi.Value = Convert.ToDateTime(row.Cells["EkimTarihi"].Value);
					dtpHasatTarihi.Value = Convert.ToDateTime(row.Cells["HasatTarihi"].Value);
				}
			}
			else
			{
				seciliUrunId = -1;
			}
		}

		private void Temizle()
		{
			seciliUrunId = -1;
			dtpEkimTarihi.Value = DateTime.Now;
			dtpHasatTarihi.Value = DateTime.Now;

			dgvUrunler.ClearSelection();
			dgvUrunler.CurrentCell = null;
		}
	}
}
