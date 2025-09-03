namespace KutuphaneWinForms
{
	partial class FormLogin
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
			txtEmailLogin = new TextBox();
			txtSifreLogin = new TextBox();
			label1 = new Label();
			label2 = new Label();
			btnGiris = new Button();
			btnKayit = new Button();
			SuspendLayout();
			// 
			// txtEmailLogin
			// 
			txtEmailLogin.Location = new Point(226, 132);
			txtEmailLogin.Name = "txtEmailLogin";
			txtEmailLogin.Size = new Size(336, 27);
			txtEmailLogin.TabIndex = 1;
			// 
			// txtSifreLogin
			// 
			txtSifreLogin.Location = new Point(226, 231);
			txtSifreLogin.Name = "txtSifreLogin";
			txtSifreLogin.Size = new Size(329, 27);
			txtSifreLogin.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(226, 98);
			label1.Name = "label1";
			label1.Size = new Size(52, 20);
			label1.TabIndex = 2;
			label1.Text = "E-mail";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(226, 196);
			label2.Name = "label2";
			label2.Size = new Size(39, 20);
			label2.TabIndex = 3;
			label2.Text = "Şifre";
			label2.Click += label2_Click;
			// 
			// btnGiris
			// 
			btnGiris.Location = new Point(152, 292);
			btnGiris.Name = "btnGiris";
			btnGiris.Size = new Size(169, 29);
			btnGiris.TabIndex = 4;
			btnGiris.Text = "Giriş yap";
			btnGiris.UseVisualStyleBackColor = true;
			btnGiris.Click += button1_Click;
			// 
			// btnKayit
			// 
			btnKayit.Location = new Point(448, 292);
			btnKayit.Name = "btnKayit";
			btnKayit.Size = new Size(169, 29);
			btnKayit.TabIndex = 5;
			btnKayit.Text = "Kayıt Ol";
			btnKayit.UseVisualStyleBackColor = true;
			btnKayit.Click += btnKayit_Click;
			// 
			// FormLogin
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.InactiveCaption;
			ClientSize = new Size(800, 450);
			Controls.Add(btnKayit);
			Controls.Add(btnGiris);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(txtSifreLogin);
			Controls.Add(txtEmailLogin);
			Name = "FormLogin";
			Text = "Giriş Yap";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtEmailLogin;
		private TextBox txtSifreLogin;
		private Label label1;
		private Label label2;
		private Button btnGiris;
		private Button btnKayit;
	}
}