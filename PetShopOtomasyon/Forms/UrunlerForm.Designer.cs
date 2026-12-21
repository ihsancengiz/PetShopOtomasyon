namespace PetShopOtomasyon.Forms
{
    partial class UrunlerForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.lblId = new System.Windows.Forms.Label(); this.txtId = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label(); this.txtAd = new System.Windows.Forms.TextBox();
            this.lblKategori = new System.Windows.Forms.Label(); this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblTedarikci = new System.Windows.Forms.Label(); this.cmbTedarikci = new System.Windows.Forms.ComboBox();
            this.lblFiyat = new System.Windows.Forms.Label(); this.txtFiyat = new System.Windows.Forms.TextBox();
            this.lblStok = new System.Windows.Forms.Label(); this.txtStok = new System.Windows.Forms.TextBox();
            this.lblKritik = new System.Windows.Forms.Label(); this.txtKritik = new System.Windows.Forms.TextBox();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.btnEkle = new System.Windows.Forms.Button(); this.btnGuncelle = new System.Windows.Forms.Button(); this.btnSil = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button(); this.btnGetir = new System.Windows.Forms.Button(); this.btnTemizle = new System.Windows.Forms.Button();
            this.grpEkstra = new System.Windows.Forms.GroupBox();
            this.lblAra = new System.Windows.Forms.Label(); this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAdaGoreAra = new System.Windows.Forms.Button(); this.btnKritikStok = new System.Windows.Forms.Button(); this.btnUrunLoglari = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView(); this.lblDurum = new System.Windows.Forms.Label();
            this.grpForm.SuspendLayout(); this.grpEkstra.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit(); this.SuspendLayout();
            // baslik
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(79,195,247); this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top; this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(10,40,60); this.lblBaslik.Location = new System.Drawing.Point(0,0); this.lblBaslik.Padding = new System.Windows.Forms.Padding(10,0,0,0);
            this.lblBaslik.Size = new System.Drawing.Size(1100,50); this.lblBaslik.Text = "🦴  Ürünler Yönetimi (Trigger: INSERT/UPDATE/DELETE log)"; this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // grpForm
            this.grpForm.Dock = System.Windows.Forms.DockStyle.Top; this.grpForm.Location = new System.Drawing.Point(0,50); this.grpForm.Size = new System.Drawing.Size(1100,170); this.grpForm.Text = "Ürün Bilgileri (CRUD - Stored Procedure)";
            this.lblId.AutoSize=true; this.lblId.Location=new System.Drawing.Point(20,30); this.lblId.Text="Ürün ID:";
            this.txtId.Location=new System.Drawing.Point(90,27); this.txtId.Size=new System.Drawing.Size(80,23);
            this.lblAd.AutoSize=true; this.lblAd.Location=new System.Drawing.Point(190,30); this.lblAd.Text="Ürün Adı:";
            this.txtAd.Location=new System.Drawing.Point(260,27); this.txtAd.Size=new System.Drawing.Size(220,23);
            this.lblKategori.AutoSize=true; this.lblKategori.Location=new System.Drawing.Point(500,30); this.lblKategori.Text="Kategori:";
            this.cmbKategori.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbKategori.Location=new System.Drawing.Point(570,27); this.cmbKategori.Size=new System.Drawing.Size(180,23);
            this.lblTedarikci.AutoSize=true; this.lblTedarikci.Location=new System.Drawing.Point(770,30); this.lblTedarikci.Text="Tedarikçi:";
            this.cmbTedarikci.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbTedarikci.Location=new System.Drawing.Point(840,27); this.cmbTedarikci.Size=new System.Drawing.Size(220,23);
            this.lblFiyat.AutoSize=true; this.lblFiyat.Location=new System.Drawing.Point(20,65); this.lblFiyat.Text="Birim Fiyat:";
            this.txtFiyat.Location=new System.Drawing.Point(90,62); this.txtFiyat.Size=new System.Drawing.Size(100,23); this.txtFiyat.Text="0";
            this.lblStok.AutoSize=true; this.lblStok.Location=new System.Drawing.Point(210,65); this.lblStok.Text="Stok:";
            this.txtStok.Location=new System.Drawing.Point(250,62); this.txtStok.Size=new System.Drawing.Size(80,23); this.txtStok.Text="0";
            this.lblKritik.AutoSize=true; this.lblKritik.Location=new System.Drawing.Point(350,65); this.lblKritik.Text="Kritik Stok:";
            this.txtKritik.Location=new System.Drawing.Point(420,62); this.txtKritik.Size=new System.Drawing.Size(80,23); this.txtKritik.Text="5";
            this.chkAktif.AutoSize=true; this.chkAktif.Location=new System.Drawing.Point(530,64); this.chkAktif.Text="✅ Aktif"; this.chkAktif.Checked=true; this.chkAktif.CheckState=System.Windows.Forms.CheckState.Checked;
            // CRUD buttons
            this.btnEkle.BackColor=System.Drawing.Color.FromArgb(76,175,80); this.btnEkle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnEkle.ForeColor=System.Drawing.Color.White; this.btnEkle.Location=new System.Drawing.Point(20,110); this.btnEkle.Size=new System.Drawing.Size(110,35); this.btnEkle.Text="➕ Ekle"; this.btnEkle.Click+=new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.BackColor=System.Drawing.Color.FromArgb(33,150,243); this.btnGuncelle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnGuncelle.ForeColor=System.Drawing.Color.White; this.btnGuncelle.Location=new System.Drawing.Point(140,110); this.btnGuncelle.Size=new System.Drawing.Size(110,35); this.btnGuncelle.Text="✏️ Güncelle"; this.btnGuncelle.Click+=new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.BackColor=System.Drawing.Color.FromArgb(229,57,53); this.btnSil.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSil.ForeColor=System.Drawing.Color.White; this.btnSil.Location=new System.Drawing.Point(260,110); this.btnSil.Size=new System.Drawing.Size(110,35); this.btnSil.Text="🗑️ Sil"; this.btnSil.Click+=new System.EventHandler(this.btnSil_Click);
            this.btnListele.BackColor=System.Drawing.Color.FromArgb(96,125,139); this.btnListele.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnListele.ForeColor=System.Drawing.Color.White; this.btnListele.Location=new System.Drawing.Point(380,110); this.btnListele.Size=new System.Drawing.Size(110,35); this.btnListele.Text="📋 Listele"; this.btnListele.Click+=new System.EventHandler(this.btnListele_Click);
            this.btnGetir.BackColor=System.Drawing.Color.FromArgb(255,152,0); this.btnGetir.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnGetir.ForeColor=System.Drawing.Color.White; this.btnGetir.Location=new System.Drawing.Point(500,110); this.btnGetir.Size=new System.Drawing.Size(110,35); this.btnGetir.Text="🔎 Getir (ID)"; this.btnGetir.Click+=new System.EventHandler(this.btnGetir_Click);
            this.btnTemizle.BackColor=System.Drawing.Color.FromArgb(158,158,158); this.btnTemizle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnTemizle.ForeColor=System.Drawing.Color.White; this.btnTemizle.Location=new System.Drawing.Point(620,110); this.btnTemizle.Size=new System.Drawing.Size(110,35); this.btnTemizle.Text="🧹 Temizle"; this.btnTemizle.Click+=new System.EventHandler(this.btnTemizle_Click);
            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnTemizle,this.btnGetir,this.btnListele,this.btnSil,this.btnGuncelle,this.btnEkle,this.chkAktif,this.txtKritik,this.lblKritik,this.txtStok,this.lblStok,this.txtFiyat,this.lblFiyat,this.cmbTedarikci,this.lblTedarikci,this.cmbKategori,this.lblKategori,this.txtAd,this.lblAd,this.txtId,this.lblId });
            // ekstra group (trigger)
            this.grpEkstra.Dock=System.Windows.Forms.DockStyle.Top; this.grpEkstra.Location=new System.Drawing.Point(0,220); this.grpEkstra.Size=new System.Drawing.Size(1100,70); this.grpEkstra.Text="Ekstra İşlemler (Trigger'lı Tablo: Urunler) - Arama / Kritik Stok / Log";
            this.lblAra.AutoSize=true; this.lblAra.Location=new System.Drawing.Point(20,32); this.lblAra.Text="Ürün adına göre ara (IX_Urunler_UrunAdi):";
            this.txtAra.Location=new System.Drawing.Point(260,29); this.txtAra.Size=new System.Drawing.Size(220,23);
            this.btnAdaGoreAra.BackColor=System.Drawing.Color.FromArgb(0,121,107); this.btnAdaGoreAra.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnAdaGoreAra.ForeColor=System.Drawing.Color.White; this.btnAdaGoreAra.Location=new System.Drawing.Point(490,25); this.btnAdaGoreAra.Size=new System.Drawing.Size(120,32); this.btnAdaGoreAra.Text="🔍 Ara"; this.btnAdaGoreAra.Click+=new System.EventHandler(this.btnAdaGoreAra_Click);
            this.btnKritikStok.BackColor=System.Drawing.Color.FromArgb(255,143,0); this.btnKritikStok.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnKritikStok.ForeColor=System.Drawing.Color.White; this.btnKritikStok.Location=new System.Drawing.Point(630,25); this.btnKritikStok.Size=new System.Drawing.Size(150,32); this.btnKritikStok.Text="⚠️ Kritik Stok"; this.btnKritikStok.Click+=new System.EventHandler(this.btnKritikStok_Click);
            this.btnUrunLoglari.BackColor=System.Drawing.Color.FromArgb(69,90,100); this.btnUrunLoglari.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnUrunLoglari.ForeColor=System.Drawing.Color.White; this.btnUrunLoglari.Location=new System.Drawing.Point(800,25); this.btnUrunLoglari.Size=new System.Drawing.Size(170,32); this.btnUrunLoglari.Text="📜 Ürün Logları (Trigger)"; this.btnUrunLoglari.Click+=new System.EventHandler(this.btnUrunLoglari_Click);
            this.grpEkstra.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnUrunLoglari,this.btnKritikStok,this.btnAdaGoreAra,this.txtAra,this.lblAra });
            // dgv
            this.dgv.AllowUserToAddRows=false; this.dgv.AllowUserToDeleteRows=false; this.dgv.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor=System.Drawing.Color.White; this.dgv.Dock=System.Windows.Forms.DockStyle.Fill; this.dgv.Location=new System.Drawing.Point(0,290); this.dgv.MultiSelect=false; this.dgv.ReadOnly=true; this.dgv.RowHeadersVisible=false; this.dgv.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgv.Size=new System.Drawing.Size(1100,330); this.dgv.CellClick+=new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // durum
            this.lblDurum.BackColor=System.Drawing.Color.FromArgb(245,245,245); this.lblDurum.Dock=System.Windows.Forms.DockStyle.Bottom; this.lblDurum.Location=new System.Drawing.Point(0,620); this.lblDurum.Padding=new System.Windows.Forms.Padding(10,0,0,0); this.lblDurum.Size=new System.Drawing.Size(1100,30); this.lblDurum.Text="Hazır."; this.lblDurum.TextAlign=System.Drawing.ContentAlignment.MiddleLeft;
            // form
            this.AutoScaleDimensions=new System.Drawing.SizeF(7F,15F); this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Font; this.BackColor=System.Drawing.Color.White; this.ClientSize=new System.Drawing.Size(1100,650);
            this.Controls.Add(this.dgv); this.Controls.Add(this.lblDurum); this.Controls.Add(this.grpEkstra); this.Controls.Add(this.grpForm); this.Controls.Add(this.lblBaslik);
            this.Font=new System.Drawing.Font("Segoe UI", 9F); this.Name="UrunlerForm"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent; this.Text="Ürünler (Trigger)"; this.Load+=new System.EventHandler(this.UrunlerForm_Load);
            this.grpForm.ResumeLayout(false); this.grpForm.PerformLayout(); this.grpEkstra.ResumeLayout(false); this.grpEkstra.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit(); this.ResumeLayout(false);
        }
        private System.Windows.Forms.Label lblBaslik; private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Label lblId; private System.Windows.Forms.TextBox txtId; private System.Windows.Forms.Label lblAd; private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblKategori; private System.Windows.Forms.ComboBox cmbKategori; private System.Windows.Forms.Label lblTedarikci; private System.Windows.Forms.ComboBox cmbTedarikci;
        private System.Windows.Forms.Label lblFiyat; private System.Windows.Forms.TextBox txtFiyat; private System.Windows.Forms.Label lblStok; private System.Windows.Forms.TextBox txtStok; private System.Windows.Forms.Label lblKritik; private System.Windows.Forms.TextBox txtKritik; private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Button btnEkle; private System.Windows.Forms.Button btnGuncelle; private System.Windows.Forms.Button btnSil; private System.Windows.Forms.Button btnListele; private System.Windows.Forms.Button btnGetir; private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.GroupBox grpEkstra; private System.Windows.Forms.Label lblAra; private System.Windows.Forms.TextBox txtAra; private System.Windows.Forms.Button btnAdaGoreAra; private System.Windows.Forms.Button btnKritikStok; private System.Windows.Forms.Button btnUrunLoglari;
        private System.Windows.Forms.DataGridView dgv; private System.Windows.Forms.Label lblDurum;
    }
}
