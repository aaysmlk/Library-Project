namespace KutuphaneWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			tabControl1 = new TabControl();
			kitaplarPage = new TabPage();
			btnSil = new Button();
			btnGuncelle = new Button();
			btnEkle = new Button();
			label5 = new Label();
			numYil = new NumericUpDown();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			txtISBN = new TextBox();
			txtYayinEvi = new TextBox();
			txtYazar = new TextBox();
			tctKitapAd = new TextBox();
			dgvKitaplar = new DataGridView();
			uyelerePage = new TabPage();
			label10 = new Label();
			label9 = new Label();
			txtSifre = new TextBox();
			txtTcNo = new TextBox();
			label8 = new Label();
			label7 = new Label();
			label6 = new Label();
			btnUyeSil = new Button();
			btnUyeGuncelle = new Button();
			btnUyeEkle = new Button();
			txtEmail = new TextBox();
			txtTelefon = new TextBox();
			txtAdSoyad = new TextBox();
			dgvUyeler = new DataGridView();
			oduncPage = new TabPage();
			dgvOdunc = new DataGridView();
			btnTeslimAl = new Button();
			btnOduncVer = new Button();
			label13 = new Label();
			dtpPlanTeslim = new DateTimePicker();
			label12 = new Label();
			label11 = new Label();
			cmbKitaplar = new ComboBox();
			cmbUyeler = new ComboBox();
			panel1 = new Panel();
			txtAra = new TextBox();
			btnAra = new Button();
			tabControl1.SuspendLayout();
			kitaplarPage.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)numYil).BeginInit();
			((System.ComponentModel.ISupportInitialize)dgvKitaplar).BeginInit();
			uyelerePage.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvUyeler).BeginInit();
			oduncPage.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvOdunc).BeginInit();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// tabControl1
			// 
			tabControl1.Controls.Add(kitaplarPage);
			tabControl1.Controls.Add(uyelerePage);
			tabControl1.Controls.Add(oduncPage);
			tabControl1.Dock = DockStyle.Fill;
			tabControl1.Location = new Point(0, 29);
			tabControl1.Name = "tabControl1";
			tabControl1.SelectedIndex = 0;
			tabControl1.Size = new Size(1331, 571);
			tabControl1.TabIndex = 0;
			// 
			// kitaplarPage
			// 
			kitaplarPage.BackColor = Color.RosyBrown;
			kitaplarPage.Controls.Add(btnSil);
			kitaplarPage.Controls.Add(btnGuncelle);
			kitaplarPage.Controls.Add(btnEkle);
			kitaplarPage.Controls.Add(label5);
			kitaplarPage.Controls.Add(numYil);
			kitaplarPage.Controls.Add(label4);
			kitaplarPage.Controls.Add(label3);
			kitaplarPage.Controls.Add(label2);
			kitaplarPage.Controls.Add(label1);
			kitaplarPage.Controls.Add(txtISBN);
			kitaplarPage.Controls.Add(txtYayinEvi);
			kitaplarPage.Controls.Add(txtYazar);
			kitaplarPage.Controls.Add(tctKitapAd);
			kitaplarPage.Controls.Add(dgvKitaplar);
			kitaplarPage.Location = new Point(4, 29);
			kitaplarPage.Name = "kitaplarPage";
			kitaplarPage.Padding = new Padding(3);
			kitaplarPage.Size = new Size(1323, 538);
			kitaplarPage.TabIndex = 0;
			kitaplarPage.Text = "Kitaplar";
			// 
			// btnSil
			// 
			btnSil.Location = new Point(331, 390);
			btnSil.Name = "btnSil";
			btnSil.Size = new Size(94, 29);
			btnSil.TabIndex = 13;
			btnSil.Text = "Sil";
			btnSil.UseVisualStyleBackColor = true;
			btnSil.Click += btnSil_Click;
			// 
			// btnGuncelle
			// 
			btnGuncelle.Location = new Point(331, 317);
			btnGuncelle.Name = "btnGuncelle";
			btnGuncelle.Size = new Size(94, 29);
			btnGuncelle.TabIndex = 12;
			btnGuncelle.Text = "Güncelle";
			btnGuncelle.UseVisualStyleBackColor = true;
			btnGuncelle.Click += btnGuncelle_Click;
			// 
			// btnEkle
			// 
			btnEkle.Location = new Point(331, 226);
			btnEkle.Name = "btnEkle";
			btnEkle.Size = new Size(94, 29);
			btnEkle.TabIndex = 11;
			btnEkle.Text = "Ekle";
			btnEkle.UseVisualStyleBackColor = true;
			btnEkle.Click += btnEkle_Click;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(22, 437);
			label5.Name = "label5";
			label5.Size = new Size(67, 20);
			label5.TabIndex = 10;
			label5.Text = "Yayın Yılı";
			// 
			// numYil
			// 
			numYil.Location = new Point(22, 460);
			numYil.Name = "numYil";
			numYil.Size = new Size(150, 27);
			numYil.TabIndex = 9;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(25, 369);
			label4.Name = "label4";
			label4.Size = new Size(41, 20);
			label4.TabIndex = 8;
			label4.Text = "ISBN";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(22, 296);
			label3.Name = "label3";
			label3.Size = new Size(66, 20);
			label3.TabIndex = 7;
			label3.Text = "Yayın Evi";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(22, 230);
			label2.Name = "label2";
			label2.Size = new Size(44, 20);
			label2.TabIndex = 6;
			label2.Text = "Yazar";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(22, 151);
			label1.Name = "label1";
			label1.Size = new Size(71, 20);
			label1.TabIndex = 5;
			label1.Text = "Kitap Adı";
			// 
			// txtISBN
			// 
			txtISBN.Location = new Point(22, 392);
			txtISBN.Name = "txtISBN";
			txtISBN.Size = new Size(125, 27);
			txtISBN.TabIndex = 4;
			// 
			// txtYayinEvi
			// 
			txtYayinEvi.Location = new Point(22, 319);
			txtYayinEvi.Name = "txtYayinEvi";
			txtYayinEvi.Size = new Size(125, 27);
			txtYayinEvi.TabIndex = 3;
			// 
			// txtYazar
			// 
			txtYazar.Location = new Point(22, 253);
			txtYazar.Name = "txtYazar";
			txtYazar.Size = new Size(125, 27);
			txtYazar.TabIndex = 2;
			// 
			// tctKitapAd
			// 
			tctKitapAd.Location = new Point(22, 176);
			tctKitapAd.Name = "tctKitapAd";
			tctKitapAd.Size = new Size(125, 27);
			tctKitapAd.TabIndex = 1;
			// 
			// dgvKitaplar
			// 
			dgvKitaplar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvKitaplar.Dock = DockStyle.Top;
			dgvKitaplar.Location = new Point(3, 3);
			dgvKitaplar.Name = "dgvKitaplar";
			dgvKitaplar.RowHeadersWidth = 51;
			dgvKitaplar.Size = new Size(1317, 142);
			dgvKitaplar.TabIndex = 0;
			dgvKitaplar.CellContentClick += dgvKitaplar_CellContentClick;
			// 
			// uyelerePage
			// 
			uyelerePage.BackColor = Color.RosyBrown;
			uyelerePage.Controls.Add(label10);
			uyelerePage.Controls.Add(label9);
			uyelerePage.Controls.Add(txtSifre);
			uyelerePage.Controls.Add(txtTcNo);
			uyelerePage.Controls.Add(label8);
			uyelerePage.Controls.Add(label7);
			uyelerePage.Controls.Add(label6);
			uyelerePage.Controls.Add(btnUyeSil);
			uyelerePage.Controls.Add(btnUyeGuncelle);
			uyelerePage.Controls.Add(btnUyeEkle);
			uyelerePage.Controls.Add(txtEmail);
			uyelerePage.Controls.Add(txtTelefon);
			uyelerePage.Controls.Add(txtAdSoyad);
			uyelerePage.Controls.Add(dgvUyeler);
			uyelerePage.Location = new Point(4, 29);
			uyelerePage.Name = "uyelerePage";
			uyelerePage.Padding = new Padding(3);
			uyelerePage.Size = new Size(1323, 538);
			uyelerePage.TabIndex = 1;
			uyelerePage.Text = "Üyeler";
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Location = new Point(8, 443);
			label10.Name = "label10";
			label10.Size = new Size(39, 20);
			label10.TabIndex = 13;
			label10.Text = "Şifre";
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Location = new Point(11, 379);
			label9.Name = "label9";
			label9.Size = new Size(47, 20);
			label9.TabIndex = 12;
			label9.Text = "Tc No";
			// 
			// txtSifre
			// 
			txtSifre.Location = new Point(11, 482);
			txtSifre.Name = "txtSifre";
			txtSifre.Size = new Size(125, 27);
			txtSifre.TabIndex = 11;
			// 
			// txtTcNo
			// 
			txtTcNo.Location = new Point(11, 402);
			txtTcNo.Name = "txtTcNo";
			txtTcNo.Size = new Size(125, 27);
			txtTcNo.TabIndex = 10;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(6, 317);
			label8.Name = "label8";
			label8.Size = new Size(52, 20);
			label8.TabIndex = 9;
			label8.Text = "E-mail";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(8, 251);
			label7.Name = "label7";
			label7.Size = new Size(58, 20);
			label7.TabIndex = 8;
			label7.Text = "Telefon";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(8, 183);
			label6.Name = "label6";
			label6.Size = new Size(73, 20);
			label6.TabIndex = 7;
			label6.Text = "Ad Soyad";
			// 
			// btnUyeSil
			// 
			btnUyeSil.Location = new Point(339, 361);
			btnUyeSil.Name = "btnUyeSil";
			btnUyeSil.Size = new Size(94, 29);
			btnUyeSil.TabIndex = 6;
			btnUyeSil.Text = "Üye Sil";
			btnUyeSil.UseVisualStyleBackColor = true;
			btnUyeSil.Click += btnUyeSil_Click;
			// 
			// btnUyeGuncelle
			// 
			btnUyeGuncelle.Location = new Point(339, 308);
			btnUyeGuncelle.Name = "btnUyeGuncelle";
			btnUyeGuncelle.Size = new Size(106, 29);
			btnUyeGuncelle.TabIndex = 5;
			btnUyeGuncelle.Text = "Üye Güncelle";
			btnUyeGuncelle.UseVisualStyleBackColor = true;
			btnUyeGuncelle.Click += btnUyeGuncelle_Click;
			// 
			// btnUyeEkle
			// 
			btnUyeEkle.Location = new Point(339, 242);
			btnUyeEkle.Name = "btnUyeEkle";
			btnUyeEkle.Size = new Size(94, 29);
			btnUyeEkle.TabIndex = 4;
			btnUyeEkle.Text = "Üye Ekle";
			btnUyeEkle.UseVisualStyleBackColor = true;
			btnUyeEkle.Click += btnUyeEkle_Click;
			// 
			// txtEmail
			// 
			txtEmail.Location = new Point(8, 340);
			txtEmail.Name = "txtEmail";
			txtEmail.Size = new Size(125, 27);
			txtEmail.TabIndex = 3;
			// 
			// txtTelefon
			// 
			txtTelefon.Location = new Point(8, 274);
			txtTelefon.Name = "txtTelefon";
			txtTelefon.Size = new Size(125, 27);
			txtTelefon.TabIndex = 2;
			// 
			// txtAdSoyad
			// 
			txtAdSoyad.Location = new Point(8, 206);
			txtAdSoyad.Name = "txtAdSoyad";
			txtAdSoyad.Size = new Size(125, 27);
			txtAdSoyad.TabIndex = 1;
			// 
			// dgvUyeler
			// 
			dgvUyeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvUyeler.Dock = DockStyle.Top;
			dgvUyeler.Location = new Point(3, 3);
			dgvUyeler.Name = "dgvUyeler";
			dgvUyeler.RowHeadersWidth = 51;
			dgvUyeler.Size = new Size(1317, 164);
			dgvUyeler.TabIndex = 0;
			dgvUyeler.CellClick += dgvUyeler_CellClick;
			dgvUyeler.CellContentClick += dgvUyeler_CellContentClick;
			// 
			// oduncPage
			// 
			oduncPage.BackColor = Color.RosyBrown;
			oduncPage.Controls.Add(dgvOdunc);
			oduncPage.Controls.Add(btnTeslimAl);
			oduncPage.Controls.Add(btnOduncVer);
			oduncPage.Controls.Add(label13);
			oduncPage.Controls.Add(dtpPlanTeslim);
			oduncPage.Controls.Add(label12);
			oduncPage.Controls.Add(label11);
			oduncPage.Controls.Add(cmbKitaplar);
			oduncPage.Controls.Add(cmbUyeler);
			oduncPage.Location = new Point(4, 29);
			oduncPage.Name = "oduncPage";
			oduncPage.Padding = new Padding(3);
			oduncPage.Size = new Size(1323, 538);
			oduncPage.TabIndex = 2;
			oduncPage.Text = "Ödünç";
			// 
			// dgvOdunc
			// 
			dgvOdunc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvOdunc.Dock = DockStyle.Top;
			dgvOdunc.Location = new Point(3, 3);
			dgvOdunc.Name = "dgvOdunc";
			dgvOdunc.RowHeadersWidth = 51;
			dgvOdunc.Size = new Size(1317, 181);
			dgvOdunc.TabIndex = 8;
			// 
			// btnTeslimAl
			// 
			btnTeslimAl.Location = new Point(34, 508);
			btnTeslimAl.Name = "btnTeslimAl";
			btnTeslimAl.Size = new Size(94, 29);
			btnTeslimAl.TabIndex = 7;
			btnTeslimAl.Text = "Teslim Al";
			btnTeslimAl.UseVisualStyleBackColor = true;
			btnTeslimAl.Click += btnTeslimAl_Click;
			// 
			// btnOduncVer
			// 
			btnOduncVer.Location = new Point(34, 448);
			btnOduncVer.Name = "btnOduncVer";
			btnOduncVer.Size = new Size(94, 29);
			btnOduncVer.TabIndex = 6;
			btnOduncVer.Text = "Ödünç Ver";
			btnOduncVer.UseVisualStyleBackColor = true;
			btnOduncVer.Click += btnOduncVer_Click;
			// 
			// label13
			// 
			label13.AutoSize = true;
			label13.Location = new Point(34, 359);
			label13.Name = "label13";
			label13.Size = new Size(158, 20);
			label13.TabIndex = 5;
			label13.Text = "Planlanan Teslim Tarihi";
			// 
			// dtpPlanTeslim
			// 
			dtpPlanTeslim.Location = new Point(32, 382);
			dtpPlanTeslim.Name = "dtpPlanTeslim";
			dtpPlanTeslim.Size = new Size(250, 27);
			dtpPlanTeslim.TabIndex = 4;
			// 
			// label12
			// 
			label12.AutoSize = true;
			label12.Location = new Point(34, 288);
			label12.Name = "label12";
			label12.Size = new Size(92, 20);
			label12.TabIndex = 3;
			label12.Text = "Kitap Seçimi";
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Location = new Point(34, 213);
			label11.Name = "label11";
			label11.Size = new Size(82, 20);
			label11.TabIndex = 2;
			label11.Text = "Üye Seçimi";
			label11.Click += label11_Click;
			// 
			// cmbKitaplar
			// 
			cmbKitaplar.FormattingEnabled = true;
			cmbKitaplar.Location = new Point(34, 311);
			cmbKitaplar.Name = "cmbKitaplar";
			cmbKitaplar.Size = new Size(151, 28);
			cmbKitaplar.TabIndex = 1;
			cmbKitaplar.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
			// 
			// cmbUyeler
			// 
			cmbUyeler.FormattingEnabled = true;
			cmbUyeler.Location = new Point(34, 236);
			cmbUyeler.Name = "cmbUyeler";
			cmbUyeler.Size = new Size(151, 28);
			cmbUyeler.TabIndex = 0;
			// 
			// panel1
			// 
			panel1.Controls.Add(txtAra);
			panel1.Controls.Add(btnAra);
			panel1.Dock = DockStyle.Top;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(1331, 29);
			panel1.TabIndex = 1;
			// 
			// txtAra
			// 
			txtAra.Dock = DockStyle.Fill;
			txtAra.Location = new Point(72, 0);
			txtAra.Name = "txtAra";
			txtAra.Size = new Size(1259, 27);
			txtAra.TabIndex = 1;
			txtAra.TextChanged += txtAra_TextChanged;
			// 
			// btnAra
			// 
			btnAra.Dock = DockStyle.Left;
			btnAra.Location = new Point(0, 0);
			btnAra.Name = "btnAra";
			btnAra.Size = new Size(72, 29);
			btnAra.TabIndex = 0;
			btnAra.Text = "Ara";
			btnAra.UseVisualStyleBackColor = true;
			btnAra.Click += btnAra_Click;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1331, 600);
			Controls.Add(tabControl1);
			Controls.Add(panel1);
			Name = "Form1";
			Text = "Ana Sayfa";
			Load += Form1_Load;
			tabControl1.ResumeLayout(false);
			kitaplarPage.ResumeLayout(false);
			kitaplarPage.PerformLayout();
			((System.ComponentModel.ISupportInitialize)numYil).EndInit();
			((System.ComponentModel.ISupportInitialize)dgvKitaplar).EndInit();
			uyelerePage.ResumeLayout(false);
			uyelerePage.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvUyeler).EndInit();
			oduncPage.ResumeLayout(false);
			oduncPage.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvOdunc).EndInit();
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			ResumeLayout(false);

		}

		#endregion

		private TabControl tabControl1;
		private TabPage kitaplarPage;
		private TabPage uyelerePage;
		private TabPage oduncPage;
		private DataGridView dgvKitaplar;
		private Button btnSil;
		private Button btnGuncelle;
		private Button btnEkle;
		private Label label5;
		private NumericUpDown numYil;
		private Label label4;
		private Label label3;
		private Label label2;
		private Label label1;
		private TextBox txtISBN;
		private TextBox txtYayinEvi;
		private TextBox txtYazar;
		private TextBox tctKitapAd;
		private DataGridView dgvUyeler;
		private Label label8;
		private Label label7;
		private Label label6;
		private Button btnUyeSil;
		private Button btnUyeGuncelle;
		private Button btnUyeEkle;
		private TextBox txtEmail;
		private TextBox txtTelefon;
		private TextBox txtAdSoyad;
		private Label label10;
		private Label label9;
		private TextBox txtSifre;
		private TextBox txtTcNo;
		private Label label13;
		private DateTimePicker dtpPlanTeslim;
		private Label label12;
		private Label label11;
		private ComboBox cmbKitaplar;
		private ComboBox cmbUyeler;
		private DataGridView dgvOdunc;
		private Button btnTeslimAl;
		private Button btnOduncVer;
		private Panel panel1;
		private TextBox txtAra;
		private Button btnAra;
	}
}
