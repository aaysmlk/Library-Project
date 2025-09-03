using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneWinForms
{
	public partial class FormLogin : Form
	{
		public FormLogin()
		{
			InitializeComponent();
		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			var dt = Db.TabloGetir(
			"SELECT * FROM Uyeler WHERE Email=@Email AND UyeSifre=@Sifre",
			new SqlParameter("@Email", txtEmailLogin.Text),
			new SqlParameter("@Sifre", txtSifreLogin.Text)
		);

			if (dt.Rows.Count == 0)
			{
				MessageBox.Show("E-mail veya şifre hatalı!");
				return;
			}

			// Kullanıcı bulundu
			var uye = dt.Rows[0];
			int uyeId = (int)uye["UyeID"];
			string adSoyad = uye["AdSoyad"].ToString();

			// Kitap sayfasını aç
			Form1 frm = new Form1(uyeId, adSoyad);
			frm.Show();

			// Login formunu gizle
			this.Hide();
		}

		private void btnKayit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtEmailLogin.Text) || string.IsNullOrWhiteSpace(txtSifreLogin.Text))
			{
				MessageBox.Show("E-mail ve şifre boş bırakılamaz.");
				return;
			}

			int etki = Db.KomutCalistir(
				"INSERT INTO Uyeler (AdSoyad, Email, UyeSifre) VALUES (@AdSoyad, @Email, @Sifre)",
				new SqlParameter("@AdSoyad", "Yeni Kullanıcı"),  // şimdilik sabit, istersen ayrı textbox koyabilirsin
				new SqlParameter("@Email", txtEmailLogin.Text),
				new SqlParameter("@Sifre", txtSifreLogin.Text)
			);

			if (etki > 0)
				MessageBox.Show("Kayıt başarılı! Artık giriş yapabilirsiniz.");
		}
	}
}
