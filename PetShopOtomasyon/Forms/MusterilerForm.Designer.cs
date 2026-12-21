namespace PetShopOtomasyon.Forms
{
    partial class MusterilerForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.lblId = new System.Windows.Forms.Label(); this.txtId = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label(); this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label(); this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label(); this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label(); this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label(); this.txtAdres = new System.Windows.Forms.TextBox();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.btnEkle = new System.Windows.Forms.Button(); this.btnGuncelle = new System.Windows.Forms.Button(); this.btnSil = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button(); this.btnGetir = new System.Windows.Forms.Button(); this.btnTemizle = new System.Windows.Forms.Button();
            this.grpEkstra = new System.Windows.Forms.GroupBox();
            this.lblAra = new System.Windows.Forms.Label(); this.txtAra = new System.Windows.Forms.TextBox(); this.btnAra = new System.Windows.Forms.Button();
            this.btnSadeceAktif = new System.Windows.Forms.Button(); this.btnPasifler = new System.Windows.Forms.Button(); this.btnMusteriLoglari = new System.Windows.Forms.Button();
            this.lblNot = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView(); this.lblDurum = new System.Windows.Forms.Label();
            this.grpForm.SuspendLayout(); this.grpEkstra.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit(); this.SuspendLayout();
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(255,138,101); this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top; this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White; this.lblBaslik.Location = new System.Drawing.Point(0,0); this.lblBaslik.Padding = new System.Windows.Forms.Padding(10,0,0,0);
            this.lblBaslik.Size = new System.Drawing.Size(1120,50); this.lblBaslik.Text = "👤  Müşteriler Yönetimi (Trigger: INSERT/UPDATE + INSTEAD OF DELETE Soft Delete)"; this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.grpForm.Dock = System.Windows.Forms.DockStyle.Top; this.grpForm.Location = new System.Drawing.Point(0,50); this.grpForm.Size = new System.Drawing.Size(1120,170); this.grpForm.Text = "Müşteri Bilgileri (CRUD - Stored Procedure)";
            this.lblId.AutoSize=true; this.lblId.Location=new System.Drawing.Point(20,30); this.lblId.Text="Müşteri ID:";
            this.txtId.Location=new System.Drawing.Point(100,27); this.txtId.Size=new System.Drawing.Size(90,23);
            this.lblAd.AutoSize=true; this.lblAd.Location=new System.Drawing.Point(210,30); this.lblAd.Text="Ad:";
            this.txtAd.Location=new System.Drawing.Point(250,27); this.txtAd.Size=new System.Drawing.Size(150,23);
            this.lblSoyad.AutoSize=true; this.lblSoyad.Location=new System.Drawing.Point(420,30); this.lblSoyad.Text="Soyad:";
            this.txtSoyad.Location=new System.Drawing.Point(470,27); this.txtSoyad.Size=new System.Drawing.Size(150,23);
            this.lblTelefon.AutoSize=true; this.lblTelefon.Location=new System.Drawing.Point(640,30); this.lblTelefon.Text="Telefon:";
            this.txtTelefon.Location=new System.Drawing.Point(700,27); this.txtTelefon.Size=new System.Drawing.Size(150,23);
            this.chkAktif.AutoSize=true; this.chkAktif.Location=new System.Drawing.Point(880,29); this.chkAktif.Text="✅ Aktif"; this.chkAktif.Checked=true; this.chkAktif.CheckState=System.Windows.Forms.CheckState.Checked;
            this.lblEmail.AutoSize=true; this.lblEmail.Location=new System.Drawing.Point(20,65); this.lblEmail.Text="Email:";
            this.txtEmail.Location=new System.Drawing.Point(100,62); this.txtEmail.Size=new System.Drawing.Size(240,23);
            this.lblAdres.AutoSize=true; this.lblAdres.Location=new System.Drawing.Point(360,65); this.lblAdres.Text="Adres:";
            this.txtAdres.Location=new System.Drawing.Point(410,62); this.txtAdres.Size=new System.Drawing.Size(440,23);
            this.btnEkle.BackColor=System.Drawing.Color.FromArgb(76,175,80); this.btnEkle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnEkle.ForeColor=System.Drawing.Color.White; this.btnEkle.Location=new System.Drawing.Point(20,110); this.btnEkle.Size=new System.Drawing.Size(110,35); this.btnEkle.Text="➕ Ekle"; this.btnEkle.Click+=new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.BackColor=System.Drawing.Color.FromArgb(33,150,243); this.btnGuncelle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnGuncelle.ForeColor=System.Drawing.Color.White; this.btnGuncelle.Location=new System.Drawing.Point(140,110); this.btnGuncelle.Size=new System.Drawing.Size(110,35); this.btnGuncelle.Text="✏️ Güncelle"; this.btnGuncelle.Click+=new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.BackColor=System.Drawing.Color.FromArgb(229,57,53); this.btnSil.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSil.ForeColor=System.Drawing.Color.White; this.btnSil.Location=new System.Drawing.Point(260,110); this.btnSil.Size=new System.Drawing.Size(150,35); this.btnSil.Text="🗑️ Sil (Soft Delete)"; this.btnSil.Click+=new System.EventHandler(this.btnSil_Click);
            this.btnListele.BackColor=System.Drawing.Color.FromArgb(96,125,139); this.btnListele.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnListele.ForeColor=System.Drawing.Color.White; this.btnListele.Location=new System.Drawing.Point(420,110); this.btnListele.Size=new System.Drawing.Size(110,35); this.btnListele.Text="📋 Listele"; this.btnListele.Click+=new System.EventHandler(this.btnListele_Click);
            this.btnGetir.BackColor=System.Drawing.Color.FromArgb(255,152,0); this.btnGetir.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnGetir.ForeColor=System.Drawing.Color.White; this.btnGetir.Location=new System.Drawing.Point(540,110); this.btnGetir.Size=new System.Drawing.Size(110,35); this.btnGetir.Text="🔎 Getir (ID)"; this.btnGetir.Click+=new System.EventHandler(this.btnGetir_Click);
            this.btnTemizle.BackColor=System.Drawing.Color.FromArgb(158,158,158); this.btnTemizle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnTemizle.ForeColor=System.Drawing.Color.White; this.btnTemizle.Location=new System.Drawing.Point(660,110); this.btnTemizle.Size=new System.Drawing.Size(110,35); this.btnTemizle.Text="🧹 Temizle"; this.btnTemizle.Click+=new System.EventHandler(this.btnTemizle_Click);
            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnTemizle,this.btnGetir,this.btnListele,this.btnSil,this.btnGuncelle,this.btnEkle,this.txtAdres,this.lblAdres,this.txtEmail,this.lblEmail,this.chkAktif,this.txtTelefon,this.lblTelefon,this.txtSoyad,this.lblSoyad,this.txtAd,this.lblAd,this.txtId,this.lblId });
            // ekstra
            this.grpEkstra.Dock=System.Windows.Forms.DockStyle.Top; this.grpEkstra.Location=new System.Drawing.Point(0,220); this.grpEkstra.Size=new System.Drawing.Size(1120,90); this.grpEkstra.Text="Ekstra İşlemler (Trigger'lı Tablo: Musteriler) - Arama / Filtre / Log";
            this.lblAra.AutoSize=true; this.lblAra.Location=new System.Drawing.Point(20,30); this.lblAra.Text="Ad/Telefon ara:";
            this.txtAra.Location=new System.Drawing.Point(110,27); this.txtAra.Size=new System.Drawing.Size(200,23);
            this.btnAra.BackColor=System.Drawing.Color.FromArgb(0,121,107); this.btnAra.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnAra.ForeColor=System.Drawing.Color.White; this.btnAra.Location=new System.Drawing.Point(320,24); this.btnAra.Size=new System.Drawing.Size(90,30); this.btnAra.Text="🔍 Ara"; this.btnAra.Click+=new System.EventHandler(this.btnAra_Click);
            this.btnSadeceAktif.BackColor=System.Drawing.Color.FromArgb(56,142,60); this.btnSadeceAktif.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSadeceAktif.ForeColor=System.Drawing.Color.White; this.btnSadeceAktif.Location=new System.Drawing.Point(420,24); this.btnSadeceAktif.Size=new System.Drawing.Size(120,30); this.btnSadeceAktif.Text="✅ Sadece Aktif"; this.btnSadeceAktif.Click+=new System.EventHandler(this.btnSadeceAktif_Click);
            this.btnPasifler.BackColor=System.Drawing.Color.FromArgb(117,117,117); this.btnPasifler.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnPasifler.ForeColor=System.Drawing.Color.White; this.btnPasifler.Location=new System.Drawing.Point(550,24); this.btnPasifler.Size=new System.Drawing.Size(150,30); this.btnPasifler.Text="📦 Pasif/Arşiv"; this.btnPasifler.Click+=new System.EventHandler(this.btnPasifler_Click);
            this.btnMusteriLoglari.BackColor=System.Drawing.Color.FromArgb(69,90,100); this.btnMusteriLoglari.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnMusteriLoglari.ForeColor=System.Drawing.Color.White; this.btnMusteriLoglari.Location=new System.Drawing.Point(710,24); this.btnMusteriLoglari.Size=new System.Drawing.Size(170,30); this.btnMusteriLoglari.Text="📜 Müşteri Logları"; this.btnMusteriLoglari.Click+=new System.EventHandler(this.btnMusteriLoglari_Click);
            this.lblNot.AutoSize=true; this.lblNot.ForeColor=System.Drawing.Color.FromArgb(120,60,0); this.lblNot.Location=new System.Drawing.Point(20,62); this.lblNot.Text="ℹ️ Sil butonu INSTEAD OF DELETE trigger'ını tetikler: kayıt silinmez, AktifMi=0 yapılır ve loglanır.";
            this.grpEkstra.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblNot,this.btnMusteriLoglari,this.btnPasifler,this.btnSadeceAktif,this.btnAra,this.txtAra,this.lblAra });
            // dgv
            this.dgv.AllowUserToAddRows=false; this.dgv.AllowUserToDeleteRows=false; this.dgv.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor=System.Drawing.Color.White; this.dgv.Dock=System.Windows.Forms.DockStyle.Fill; this.dgv.Location=new System.Drawing.Point(0,310); this.dgv.MultiSelect=false; this.dgv.ReadOnly=true; this.dgv.RowHeadersVisible=false; this.dgv.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgv.Size=new System.Drawing.Size(1120,310); this.dgv.CellClick+=new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            this.lblDurum.BackColor=System.Drawing.Color.FromArgb(245,245,245); this.lblDurum.Dock=System.Windows.Forms.DockStyle.Bottom; this.lblDurum.Location=new System.Drawing.Point(0,620); this.lblDurum.Padding=new System.Windows.Forms.Padding(10,0,0,0); this.lblDurum.Size=new System.Drawing.Size(1120,30); this.lblDurum.Text="Hazır."; this.lblDurum.TextAlign=System.Drawing.ContentAlignment.MiddleLeft;
            this.AutoScaleDimensions=new System.Drawing.SizeF(7F,15F); this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Font; this.BackColor=System.Drawing.Color.White; this.ClientSize=new System.Drawing.Size(1120,650);
            this.Controls.Add(this.dgv); this.Controls.Add(this.lblDurum); this.Controls.Add(this.grpEkstra); this.Controls.Add(this.grpForm); this.Controls.Add(this.lblBaslik);
            this.Font=new System.Drawing.Font("Segoe UI",9F); this.Name="MusterilerForm"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent; this.Text="Müşteriler (Trigger + INSTEAD OF DELETE)"; this.Load+=new System.EventHandler(this.MusterilerForm_Load);
            this.grpForm.ResumeLayout(false); this.grpForm.PerformLayout(); this.grpEkstra.ResumeLayout(false); this.grpEkstra.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit(); this.ResumeLayout(false);
        }
        private System.Windows.Forms.Label lblBaslik; private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Label lblId; private System.Windows.Forms.TextBox txtId; private System.Windows.Forms.Label lblAd; private System.Windows.Forms.TextBox txtAd; private System.Windows.Forms.Label lblSoyad; private System.Windows.Forms.TextBox txtSoyad; private System.Windows.Forms.Label lblTelefon; private System.Windows.Forms.TextBox txtTelefon; private System.Windows.Forms.Label lblEmail; private System.Windows.Forms.TextBox txtEmail; private System.Windows.Forms.Label lblAdres; private System.Windows.Forms.TextBox txtAdres; private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Button btnEkle; private System.Windows.Forms.Button btnGuncelle; private System.Windows.Forms.Button btnSil; private System.Windows.Forms.Button btnListele; private System.Windows.Forms.Button btnGetir; private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.GroupBox grpEkstra; private System.Windows.Forms.Label lblAra; private System.Windows.Forms.TextBox txtAra; private System.Windows.Forms.Button btnAra; private System.Windows.Forms.Button btnSadeceAktif; private System.Windows.Forms.Button btnPasifler; private System.Windows.Forms.Button btnMusteriLoglari; private System.Windows.Forms.Label lblNot;
        private System.Windows.Forms.DataGridView dgv; private System.Windows.Forms.Label lblDurum;
    }
}
