namespace PetShopOtomasyon.Forms
{
    partial class IslemLoglariForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.lblId = new System.Windows.Forms.Label(); this.txtId = new System.Windows.Forms.TextBox();
            this.lblTablo = new System.Windows.Forms.Label(); this.txtTablo = new System.Windows.Forms.TextBox();
            this.lblIslemTipi = new System.Windows.Forms.Label(); this.txtIslemTipi = new System.Windows.Forms.TextBox();
            this.lblKayitPK = new System.Windows.Forms.Label(); this.txtKayitPK = new System.Windows.Forms.TextBox();
            this.lblEski = new System.Windows.Forms.Label(); this.txtEski = new System.Windows.Forms.TextBox();
            this.lblYeni = new System.Windows.Forms.Label(); this.txtYeni = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label(); this.txtAciklama = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button(); this.btnGuncelle = new System.Windows.Forms.Button(); this.btnSil = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button(); this.btnGetir = new System.Windows.Forms.Button(); this.btnTemizle = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView(); this.lblDurum = new System.Windows.Forms.Label();
            this.grpForm.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit(); this.SuspendLayout();
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(120,144,156); this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top; this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White; this.lblBaslik.Location = new System.Drawing.Point(0,0); this.lblBaslik.Padding = new System.Windows.Forms.Padding(10,0,0,0);
            this.lblBaslik.Size = new System.Drawing.Size(1150,50); this.lblBaslik.Text = "📋  İşlem Logları (Audit)"; this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.grpForm.Dock = System.Windows.Forms.DockStyle.Top; this.grpForm.Location = new System.Drawing.Point(0,50); this.grpForm.Size = new System.Drawing.Size(1150,185); this.grpForm.Text = "Log Bilgileri (CRUD - Stored Procedure)";
            this.lblId.AutoSize=true; this.lblId.Location=new System.Drawing.Point(20,30); this.lblId.Text="Log ID:"; this.txtId.Location=new System.Drawing.Point(100,27); this.txtId.Size=new System.Drawing.Size(90,23);
            this.lblTablo.AutoSize=true; this.lblTablo.Location=new System.Drawing.Point(210,30); this.lblTablo.Text="Tablo Adı:"; this.txtTablo.Location=new System.Drawing.Point(280,27); this.txtTablo.Size=new System.Drawing.Size(160,23);
            this.lblIslemTipi.AutoSize=true; this.lblIslemTipi.Location=new System.Drawing.Point(460,30); this.lblIslemTipi.Text="İşlem Tipi:"; this.txtIslemTipi.Location=new System.Drawing.Point(530,27); this.txtIslemTipi.Size=new System.Drawing.Size(140,23);
            this.lblKayitPK.AutoSize=true; this.lblKayitPK.Location=new System.Drawing.Point(690,30); this.lblKayitPK.Text="Kayıt PK:"; this.txtKayitPK.Location=new System.Drawing.Point(750,27); this.txtKayitPK.Size=new System.Drawing.Size(100,23);
            this.lblEski.AutoSize=true; this.lblEski.Location=new System.Drawing.Point(20,65); this.lblEski.Text="Eski Değer:"; this.txtEski.Location=new System.Drawing.Point(100,62); this.txtEski.Size=new System.Drawing.Size(430,23);
            this.lblYeni.AutoSize=true; this.lblYeni.Location=new System.Drawing.Point(550,65); this.lblYeni.Text="Yeni Değer:"; this.txtYeni.Location=new System.Drawing.Point(620,62); this.txtYeni.Size=new System.Drawing.Size(430,23);
            this.lblAciklama.AutoSize=true; this.lblAciklama.Location=new System.Drawing.Point(20,100); this.lblAciklama.Text="Açıklama:"; this.txtAciklama.Location=new System.Drawing.Point(100,97); this.txtAciklama.Size=new System.Drawing.Size(950,23);
            this.btnEkle.BackColor=System.Drawing.Color.FromArgb(76,175,80); this.btnEkle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnEkle.ForeColor=System.Drawing.Color.White; this.btnEkle.Location=new System.Drawing.Point(20,135); this.btnEkle.Size=new System.Drawing.Size(110,35); this.btnEkle.Text="➕ Ekle"; this.btnEkle.Click+=new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.BackColor=System.Drawing.Color.FromArgb(33,150,243); this.btnGuncelle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnGuncelle.ForeColor=System.Drawing.Color.White; this.btnGuncelle.Location=new System.Drawing.Point(140,135); this.btnGuncelle.Size=new System.Drawing.Size(150,35); this.btnGuncelle.Text="✏️ Güncelle (Açıklama)"; this.btnGuncelle.Click+=new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.BackColor=System.Drawing.Color.FromArgb(229,57,53); this.btnSil.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSil.ForeColor=System.Drawing.Color.White; this.btnSil.Location=new System.Drawing.Point(300,135); this.btnSil.Size=new System.Drawing.Size(110,35); this.btnSil.Text="🗑️ Sil"; this.btnSil.Click+=new System.EventHandler(this.btnSil_Click);
            this.btnListele.BackColor=System.Drawing.Color.FromArgb(96,125,139); this.btnListele.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnListele.ForeColor=System.Drawing.Color.White; this.btnListele.Location=new System.Drawing.Point(420,135); this.btnListele.Size=new System.Drawing.Size(110,35); this.btnListele.Text="📋 Listele"; this.btnListele.Click+=new System.EventHandler(this.btnListele_Click);
            this.btnGetir.BackColor=System.Drawing.Color.FromArgb(255,152,0); this.btnGetir.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnGetir.ForeColor=System.Drawing.Color.White; this.btnGetir.Location=new System.Drawing.Point(540,135); this.btnGetir.Size=new System.Drawing.Size(110,35); this.btnGetir.Text="🔎 Getir (ID)"; this.btnGetir.Click+=new System.EventHandler(this.btnGetir_Click);
            this.btnTemizle.BackColor=System.Drawing.Color.FromArgb(158,158,158); this.btnTemizle.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnTemizle.ForeColor=System.Drawing.Color.White; this.btnTemizle.Location=new System.Drawing.Point(660,135); this.btnTemizle.Size=new System.Drawing.Size(110,35); this.btnTemizle.Text="🧹 Temizle"; this.btnTemizle.Click+=new System.EventHandler(this.btnTemizle_Click);
            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnTemizle,this.btnGetir,this.btnListele,this.btnSil,this.btnGuncelle,this.btnEkle,this.txtAciklama,this.lblAciklama,this.txtYeni,this.lblYeni,this.txtEski,this.lblEski,this.txtKayitPK,this.lblKayitPK,this.txtIslemTipi,this.lblIslemTipi,this.txtTablo,this.lblTablo,this.txtId,this.lblId });
            this.dgv.AllowUserToAddRows=false; this.dgv.AllowUserToDeleteRows=false; this.dgv.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgv.BackgroundColor=System.Drawing.Color.White; this.dgv.Dock=System.Windows.Forms.DockStyle.Fill; this.dgv.Location=new System.Drawing.Point(0,235); this.dgv.MultiSelect=false; this.dgv.ReadOnly=true; this.dgv.RowHeadersVisible=false; this.dgv.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgv.Size=new System.Drawing.Size(1150,385); this.dgv.CellClick+=new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            this.lblDurum.BackColor=System.Drawing.Color.FromArgb(245,245,245); this.lblDurum.Dock=System.Windows.Forms.DockStyle.Bottom; this.lblDurum.Location=new System.Drawing.Point(0,620); this.lblDurum.Padding=new System.Windows.Forms.Padding(10,0,0,0); this.lblDurum.Size=new System.Drawing.Size(1150,30); this.lblDurum.Text="Hazır."; this.lblDurum.TextAlign=System.Drawing.ContentAlignment.MiddleLeft;
            this.AutoScaleDimensions=new System.Drawing.SizeF(7F,15F); this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Font; this.BackColor=System.Drawing.Color.White; this.ClientSize=new System.Drawing.Size(1150,650);
            this.Controls.Add(this.dgv); this.Controls.Add(this.lblDurum); this.Controls.Add(this.grpForm); this.Controls.Add(this.lblBaslik);
            this.Font=new System.Drawing.Font("Segoe UI",9F); this.Name="IslemLoglariForm"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent; this.Text="İşlem Logları (Audit)"; this.Load+=new System.EventHandler(this.IslemLoglariForm_Load);
            this.grpForm.ResumeLayout(false); this.grpForm.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit(); this.ResumeLayout(false);
        }
        private System.Windows.Forms.Label lblBaslik; private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Label lblId; private System.Windows.Forms.TextBox txtId; private System.Windows.Forms.Label lblTablo; private System.Windows.Forms.TextBox txtTablo; private System.Windows.Forms.Label lblIslemTipi; private System.Windows.Forms.TextBox txtIslemTipi; private System.Windows.Forms.Label lblKayitPK; private System.Windows.Forms.TextBox txtKayitPK; private System.Windows.Forms.Label lblEski; private System.Windows.Forms.TextBox txtEski; private System.Windows.Forms.Label lblYeni; private System.Windows.Forms.TextBox txtYeni; private System.Windows.Forms.Label lblAciklama; private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnEkle; private System.Windows.Forms.Button btnGuncelle; private System.Windows.Forms.Button btnSil; private System.Windows.Forms.Button btnListele; private System.Windows.Forms.Button btnGetir; private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgv; private System.Windows.Forms.Label lblDurum;
    }
}
