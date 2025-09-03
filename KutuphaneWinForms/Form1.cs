using Microsoft.Data.SqlClient;
using System.Linq.Expressions;
using System.Windows.Markup;

namespace KutuphaneWinForms
{
	public partial class Form1 : Form
	{
		private int _uyeId;
		private string _adSoyad;

		public Form1(int uyeId, string adSoyad)

		{
			InitializeComponent();
			_uyeId = uyeId;
			_adSoyad = adSoyad;
		}
		private void KitaplariListele()
		{
			dgvKitaplar.DataSource = Db.TabloGetir("SELECT KitapId,Ad,Yazar,YayinEvi,YayinYili,ISBN FROM Kitaplar ORDER BY KitapID ASC");
			dgvKitaplar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}
		private void UyeleriListele()
		{
			dgvUyeler.DataSource = Db.TabloGetir("SELECT UyeID, AdSoyad, Telefon, Email, UyeTcNo, Kayit, UyeSifre FROM Uyeler ORDER BY UyeID ASC");
			dgvUyeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}

		private void OdunclariListele()
		{
			dgvOdunc.DataSource = Db.TabloGetir(@"
        SELECT o.OduncID, 
               u.AdSoyad AS Uye, 
               k.Ad AS Kitap, 
               o.AlisTarih, 
               o.PlanlananTeslim, 
               o.TeslimTarih
        FROM Odunc o
        JOIN Uyeler u ON o.UyeID = u.UyeID
        JOIN Kitaplar k ON o.KitapID = k.KitapID
        WHERE o.TeslimTarih IS NULL
        ORDER BY o.AlisTarih ASC
    ");
			dgvOdunc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}

		private void Form1_Load(object sender, EventArgs e)
		{


			numYil.Minimum = 1400;
			numYil.Maximum = DateTime.Now.Year + 1;
			numYil.Value = DateTime.Now.Year;

			KitaplariListele();
			UyeleriListele();
			OdunclariListele();

			cmbUyeler.DataSource = Db.TabloGetir("SELECT UyeID, AdSoyad FROM Uyeler");
			cmbUyeler.DisplayMember = "AdSoyad";
			cmbUyeler.ValueMember = "UyeID";

			cmbKitaplar.DataSource = Db.TabloGetir("SELECT KitapID, Ad FROM Kitaplar");
			cmbKitaplar.DisplayMember = "Ad";
			cmbKitaplar.ValueMember = "KitapID";

		}

		private void dgvUyeler_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void dgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvUyeler.Rows[e.RowIndex];
				txtAdSoyad.Text = row.Cells["AdSoyad"].Value.ToString();
				txtTelefon.Text = row.Cells["Telefon"].Value.ToString();
				txtEmail.Text = row.Cells["Email"].Value.ToString();
				txtTcNo.Text = row.Cells["UyeTcNo"].Value.ToString();
				txtSifre.Text = row.Cells["UyeSifre"].Value.ToString();
			}
		}

		private void btnEkle_Click(object sender, EventArgs e)
		{
			int etki = Db.KomutCalistir(
				"INSERT INTO Kitaplar (Ad, Yazar,YayinEvi,YayinYili,ISBN)" + "VALUES(@Ad,@Yazar,@YayinEvi,@YayinYili,@ISBN)",
			new SqlParameter("@Ad", tctKitapAd.Text),
			new SqlParameter("@Yazar", txtYazar.Text),
			new SqlParameter("@YayinEvi", txtYayinEvi.Text),
			new SqlParameter("@YayinYili", (int)numYil.Value),
			new SqlParameter("@ISBN", txtISBN.Text)
			);
			if (etki > 0)
			{
				MessageBox.Show("Kitap Baþarýyla Eklendi.");
				KitaplariListele();
			}
		}

		private void btnGuncelle_Click(object sender, EventArgs e)
		{
			if (dgvKitaplar.CurrentRow == null) return;

			int kitapId = (int)dgvKitaplar.CurrentRow.Cells["KitapID"].Value;

			int etki = Db.KomutCalistir(
				"UPDATE Kitaplar SET Ad=@Ad, Yazar=@Yazar, YayinEvi=@YayinEvi, YayinYili=@YayinYili, ISBN=@ISBN " +
				"WHERE KitapID=@KitapID",
				new SqlParameter("@Ad", tctKitapAd.Text),
				new SqlParameter("@Yazar", txtYazar.Text),
				new SqlParameter("@YayinEvi", txtYayinEvi.Text),
				new SqlParameter("@YayinYili", (int)numYil.Value),
				new SqlParameter("@ISBN", txtISBN.Text),
				new SqlParameter("@KitapID", kitapId)
			);

			if (etki > 0)
			{
				MessageBox.Show("Kitap bilgileri güncellendi.");
				KitaplariListele();
			}
		}

		private void btnSil_Click(object sender, EventArgs e)
		{
			if (dgvKitaplar.CurrentRow == null) return;

			int kitapId = (int)dgvKitaplar.CurrentRow.Cells["KitapID"].Value;

			DialogResult sonuc = MessageBox.Show("Seçili kitabý silmek istediðinize emin misiniz?",
												 "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

			if (sonuc == DialogResult.Yes)
			{
				int etki = Db.KomutCalistir(
					"DELETE FROM Kitaplar WHERE KitapID=@KitapID",
					new SqlParameter("@KitapID", kitapId)
				);

				if (etki > 0)
				{
					MessageBox.Show("Kitap silindi.");
					KitaplariListele();
				}
			}
		}

		private void btnUyeEkle_Click(object sender, EventArgs e)
		{
			try
			{
				int etki = Db.KomutCalistir(
			"INSERT INTO Uyeler (AdSoyad, Telefon, Email, UyeTcNo, UyeSifre, Kayit) " +
			"VALUES (@AdSoyad, @Telefon, @Email, @UyeTcNo, @UyeSifre, GETDATE())",
			new SqlParameter("@AdSoyad", txtAdSoyad.Text),
			new SqlParameter("@Telefon", txtTelefon.Text),
			new SqlParameter("@Email", txtEmail.Text),
			new SqlParameter("@UyeTcNo", txtTcNo.Text),
			new SqlParameter("@UyeSifre", txtSifre.Text)
			);

				if (etki > 0)
				{
					MessageBox.Show("Üye baþarýyla eklendi.");
					UyeleriListele();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("hata " + ex.Message);
			}
		}



		private void btnUyeGuncelle_Click(object sender, EventArgs e)
		{
			if (dgvUyeler.CurrentRow == null) return;

			int uyeId = (int)dgvUyeler.CurrentRow.Cells["UyeID"].Value;

			int etki = Db.KomutCalistir(
				"UPDATE Uyeler SET AdSoyad=@AdSoyad, Telefon=@Telefon, Email=@Email, UyeTcNo=@UyeTcNo, UyeSifre=@UyeSifre " +
				"WHERE UyeID=@UyeID",
				new SqlParameter("@AdSoyad", txtAdSoyad.Text),
				new SqlParameter("@Telefon", txtTelefon.Text),
				new SqlParameter("@Email", txtEmail.Text),
				new SqlParameter("@UyeTcNo", txtTcNo.Text),
				new SqlParameter("@UyeSifre", txtSifre.Text),
				new SqlParameter("@UyeID", uyeId)
			);

			if (etki > 0)
			{
				MessageBox.Show("Üye bilgileri güncellendi.");
				UyeleriListele();
			}
		}

		private void btnUyeSil_Click(object sender, EventArgs e)
		{
			if (dgvUyeler.CurrentRow == null) return;

			int uyeId = (int)dgvUyeler.CurrentRow.Cells["UyeID"].Value;

			DialogResult sonuc = MessageBox.Show("Seçili üyeyi silmek istediðinize emin misiniz?",
												 "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

			if (sonuc == DialogResult.Yes)
			{
				int etki = Db.KomutCalistir(
					"DELETE FROM Uyeler WHERE UyeID=@UyeID",
					new SqlParameter("@UyeID", uyeId)
				);

				if (etki > 0)
				{
					MessageBox.Show("Üye silindi.");
					UyeleriListele();
				}
			}
		}

		private void dgvKitaplar_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvKitaplar.Rows[e.RowIndex];
				tctKitapAd.Text = row.Cells["Ad"].Value.ToString();
				txtYazar.Text = row.Cells["Yazar"].Value.ToString();
				txtYayinEvi.Text = row.Cells["YayinEvi"].Value.ToString();
				numYil.Value = Convert.ToDecimal(row.Cells["YayinYili"].Value);
				txtISBN.Text = row.Cells["ISBN"].Value.ToString();
			}
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void label11_Click(object sender, EventArgs e)
		{

		}

		private void btnOduncVer_Click(object sender, EventArgs e)
		{
			int uyeId = (int)cmbUyeler.SelectedValue;
			int kitapId = (int)cmbKitaplar.SelectedValue;
			DateTime planTeslim = dtpPlanTeslim.Value;

			var aktifAdetObj = Db.DegerGetir(
		"SELECT COUNT(1) FROM Odunc WHERE KitapID=@KitapID AND TeslimTarih IS NULL",
		new SqlParameter("@KitapID", kitapId)
	);
			int aktifAdet = Convert.ToInt32(aktifAdetObj ?? 0);

			if (aktifAdet > 0)
			{
				MessageBox.Show("Bu kitap þu anda baþka bir üyede. Teslim alýnmadan tekrar verilemez.");
				return;
			}
			try
			{
				int etki = Db.KomutCalistir(
					"INSERT INTO Odunc (UyeID, KitapID, PlanlananTeslim) VALUES (@UyeID, @KitapID, @PlanlananTeslim)",
					new SqlParameter("@UyeID", uyeId),
					new SqlParameter("@KitapID", kitapId),
					new SqlParameter("@PlanlananTeslim", planTeslim)
				);

				if (etki > 0)
				{
					MessageBox.Show("Ödünç verildi.");
					OdunclariListele();
				}
			}
			catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
			{
				MessageBox.Show("Bu kitap zaten aktif ödünçte görünüyor.");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hata: " + ex.Message);
			}
		}

		private void btnTeslimAl_Click(object sender, EventArgs e)
		{
			if (dgvOdunc.CurrentRow == null) return;

			int oduncId = (int)dgvOdunc.CurrentRow.Cells["OduncID"].Value;

			int etki = Db.KomutCalistir(
				"UPDATE Odunc SET TeslimTarih = GETDATE() WHERE OduncID=@OduncID",
				new SqlParameter("@OduncID", oduncId)
			);

			if (etki > 0)
			{
				MessageBox.Show("Kitap teslim alýndý.");
				OdunclariListele();
			}
		}

		private void txtAra_TextChanged(object sender, EventArgs e)
		{
			string arama = "%" + txtAra.Text + "%";

			if (string.IsNullOrWhiteSpace(txtAra.Text))
			{
				// Kutucuk boþaldýysa tüm kayýtlarý geri yükle
				KitaplariListele();
				UyeleriListele();
				OdunclariListele();
			}
			else
			{
				// Kitaplarda ara
				dgvKitaplar.DataSource = Db.TabloGetir(
					"SELECT * FROM Kitaplar WHERE Ad LIKE @p OR Yazar LIKE @p OR ISBN LIKE @p",
					new SqlParameter("@p", arama)
				);

				// Üyelerde ara
				dgvUyeler.DataSource = Db.TabloGetir(
					"SELECT * FROM Uyeler WHERE AdSoyad LIKE @p OR Email LIKE @p OR UyeTcNo LIKE @p",
					new SqlParameter("@p", arama)
				);

				// Ödünçlerde ara
				dgvOdunc.DataSource = Db.TabloGetir(@"
					SELECT o.OduncID, u.AdSoyad AS Uye, k.Ad AS Kitap, o.AlisTarih, o.PlanlananTeslim, o.TeslimTarih
					FROM Odunc o
					JOIN Uyeler u ON o.UyeID = u.UyeID
					JOIN Kitaplar k ON o.KitapID = k.KitapID
					WHERE u.AdSoyad LIKE @p OR k.Ad LIKE @p",
					new SqlParameter("@p", arama)
				);
			}
		}

		private void btnAra_Click(object sender, EventArgs e)
		{
			string arama = "%" + txtAra.Text + "%";

			// Kitaplarda arama
			dgvKitaplar.DataSource = Db.TabloGetir(
				"SELECT * FROM Kitaplar WHERE Ad LIKE @p OR Yazar LIKE @p OR ISBN LIKE @p",
				new SqlParameter("@p", arama)
			);

			// Üyelerde arama
			dgvUyeler.DataSource = Db.TabloGetir(
				"SELECT * FROM Uyeler WHERE AdSoyad LIKE @p OR Email LIKE @p OR UyeTcNo LIKE @p",
				new SqlParameter("@p", arama)
			);

			// Ödünçlerde arama
			dgvOdunc.DataSource = Db.TabloGetir(@"
				SELECT o.OduncID, u.AdSoyad AS Uye, k.Ad AS Kitap, o.AlisTarih, o.PlanlananTeslim, o.TeslimTarih
				FROM Odunc o
				JOIN Uyeler u ON o.UyeID = u.UyeID
				JOIN Kitaplar k ON o.KitapID = k.KitapID
				WHERE u.AdSoyad LIKE @p OR k.Ad LIKE @p",
				new SqlParameter("@p", arama)
			);
		}
	}
}
