import os, textwrap

base = r"C:\Users\ASUS\Documents\Varsayılan Proje\PetShopOtomasyon\Forms"

def w(name, content):
    path = os.path.join(base, name)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content)
    print('wrote', name)

# ---------------- Tedarikciler ----------------
w('TedarikcilerForm.cs', r'''using System;
using System.Data;
using System.Windows.Forms;

namespace PetShopOtomasyon.Forms
{
    public partial class TedarikcilerForm : Form
    {
        public TedarikcilerForm() { InitializeComponent(); }
        private void TedarikcilerForm_Load(object sender, EventArgs e) { Listele(); }
        private void Listele()
        {
            try { dgv.DataSource = Db.ExecuteTable("dbo.sp_Tedarikciler_Listele"); dgv.ClearSelection(); lblDurum.Text = "Toplam kayıt: " + ((DataTable)dgv.DataSource).Rows.Count; }
            catch (Exception ex) { Db.ShowError(ex, "Listele"); }
        }
        private void Temizle() { txtId.Clear(); txtFirma.Clear(); txtYetkili.Clear(); txtTelefon.Clear(); txtEmail.Clear(); txtAdres.Clear(); chkAktif.Checked = true; txtFirma.Focus(); }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.CurrentRow == null) return;
            var r = dgv.CurrentRow;
            txtId.Text = r.Cells["TedarikciID"].Value?.ToString();
            txtFirma.Text = r.Cells["FirmaAdi"].Value?.ToString();
            txtYetkili.Text = r.Cells["Yetkili"].Value?.ToString();
            txtTelefon.Text = r.Cells["Telefon"].Value?.ToString();
            txtEmail.Text = r.Cells["Email"].Value?.ToString();
            txtAdres.Text = r.Cells["Adres"].Value?.ToString();
            chkAktif.Checked = r.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(r.Cells["AktifMi"].Value);
        }
        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirma.Text)) { Db.ShowInfo("Firma adı zorunludur.", "Uyarı"); return; }
                var pOut = Db.OutInt("@YeniID");
                Db.ExecuteNonQuery("dbo.sp_Tedarikciler_Ekle",
                    Db.In("@FirmaAdi", txtFirma.Text.Trim()), Db.In("@Yetkili", txtYetkili.Text.Trim()),
                    Db.In("@Telefon", txtTelefon.Text.Trim()), Db.In("@Email", txtEmail.Text.Trim()),
                    Db.In("@Adres", txtAdres.Text.Trim()), Db.In("@AktifMi", chkAktif.Checked), pOut);
                Db.ShowInfo("Tedarikçi eklendi. ID: " + pOut.Value, "Başarılı"); Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Ekle"); }
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Güncellemek için listeden kayıt seçin.", "Uyarı"); return; }
                Db.ExecuteNonQuery("dbo.sp_Tedarikciler_Guncelle", Db.In("@TedarikciID", id),
                    Db.In("@FirmaAdi", txtFirma.Text.Trim()), Db.In("@Yetkili", txtYetkili.Text.Trim()),
                    Db.In("@Telefon", txtTelefon.Text.Trim()), Db.In("@Email", txtEmail.Text.Trim()),
                    Db.In("@Adres", txtAdres.Text.Trim()), Db.In("@AktifMi", chkAktif.Checked));
                Db.ShowInfo("Tedarikçi güncellendi.", "Başarılı"); Listele();
            }
            catch (Exception ex) { Db.ShowError(ex, "Güncelle"); }
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Silmek için listeden kayıt seçin.", "Uyarı"); return; }
                if (!Db.Confirm("Seçili tedarikçi silinsin mi? ID: " + id, "Silme Onayı")) return;
                Db.ExecuteNonQuery("dbo.sp_Tedarikciler_Sil", Db.In("@TedarikciID", id));
                Db.ShowInfo("Tedarikçi silindi.", "Başarılı"); Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Sil"); }
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Getirmek için ID girin.", "Uyarı"); return; }
                var dt = Db.ExecuteTable("dbo.sp_Tedarikciler_Getir", Db.In("@TedarikciID", id));
                if (dt.Rows.Count == 0) { Db.ShowInfo("Kayıt bulunamadı.", "Bilgi"); return; }
                var r = dt.Rows[0];
                txtFirma.Text = r["FirmaAdi"].ToString(); txtYetkili.Text = r["Yetkili"].ToString();
                txtTelefon.Text = r["Telefon"].ToString(); txtEmail.Text = r["Email"].ToString(); txtAdres.Text = r["Adres"].ToString();
                chkAktif.Checked = Convert.ToBoolean(r["AktifMi"]); dgv.DataSource = dt;
            }
            catch (Exception ex) { Db.ShowError(ex, "Getir"); }
        }
    }
}
''')

w('TedarikcilerForm.Designer.cs', r'''namespace PetShopOtomasyon.Forms
{
    partial class TedarikcilerForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.lblId = new System.Windows.Forms.Label(); this.txtId = new System.Windows.Forms.TextBox();
            this.lblFirma = new System.Windows.Forms.Label(); this.txtFirma = new System.Windows.Forms.TextBox();
            this.lblYetkili = new System.Windows.Forms.Label(); this.txtYetkili = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label(); this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label(); this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label(); this.txtAdres = new System.Windows.Forms.TextBox();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.btnEkle = new System.Windows.Forms.Button(); this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button(); this.btnListele = new System.Windows.Forms.Button();
            this.btnGetir = new System.Windows.Forms.Button(); this.btnTemizle = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView(); this.lblDurum = new System.Windows.Forms.Label();
            this.grpForm.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit(); this.SuspendLayout();
            // lblBaslik
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(129, 199, 132); this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold); this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(20, 50, 20);
            this.lblBaslik.Location = new System.Drawing.Point(0, 0); this.lblBaslik.Name = "lblBaslik"; this.lblBaslik.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(980, 50); this.lblBaslik.TabIndex = 0; this.lblBaslik.Text = "🚚  Tedarikçiler Yönetimi"; this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // grpForm
            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnTemizle,this.btnGetir,this.btnListele,this.btnSil,this.btnGuncelle,this.btnEkle,this.chkAktif,this.txtAdres,this.lblAdres,this.txtEmail,this.lblEmail,this.txtTelefon,this.lblTelefon,this.txtYetkili,this.lblYetkili,this.txtFirma,this.lblFirma,this.txtId,this.lblId });
            this.grpForm.Dock = System.Windows.Forms.DockStyle.Top; this.grpForm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpForm.Location = new System.Drawing.Point(0, 50); this.grpForm.Name = "grpForm"; this.grpForm.Size = new System.Drawing.Size(980, 175); this.grpForm.TabIndex = 1; this.grpForm.TabStop = false; this.grpForm.Text = "Tedarikçi Bilgileri (CRUD - Stored Procedure)";
            // labels/textboxes
            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(20, 30); this.lblId.Text = "Tedarikçi ID:";
            this.txtId.Location = new System.Drawing.Point(110, 27); this.txtId.Size = new System.Drawing.Size(100, 23);
            this.lblFirma.AutoSize = true; this.lblFirma.Location = new System.Drawing.Point(240, 30); this.lblFirma.Text = "Firma Adı:";
            this.txtFirma.Location = new System.Drawing.Point(320, 27); this.txtFirma.Size = new System.Drawing.Size(220, 23);
            this.lblYetkili.AutoSize = true; this.lblYetkili.Location = new System.Drawing.Point(570, 30); this.lblYetkili.Text = "Yetkili:";
            this.txtYetkili.Location = new System.Drawing.Point(630, 27); this.txtYetkili.Size = new System.Drawing.Size(180, 23);
            this.lblTelefon.AutoSize = true; this.lblTelefon.Location = new System.Drawing.Point(20, 65); this.lblTelefon.Text = "Telefon:";
            this.txtTelefon.Location = new System.Drawing.Point(110, 62); this.txtTelefon.Size = new System.Drawing.Size(150, 23);
            this.lblEmail.AutoSize = true; this.lblEmail.Location = new System.Drawing.Point(290, 65); this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(340, 62); this.txtEmail.Size = new System.Drawing.Size(200, 23);
            this.lblAdres.AutoSize = true; this.lblAdres.Location = new System.Drawing.Point(560, 65); this.lblAdres.Text = "Adres:";
            this.txtAdres.Location = new System.Drawing.Point(610, 62); this.txtAdres.Size = new System.Drawing.Size(200, 23);
            this.chkAktif.AutoSize = true; this.chkAktif.Checked = true; this.chkAktif.CheckState = System.Windows.Forms.CheckState.Checked; this.chkAktif.Location = new System.Drawing.Point(830, 30); this.chkAktif.Text = "✅ Aktif";
            // buttons
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(76,175,80); this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnEkle.ForeColor = System.Drawing.Color.White; this.btnEkle.Location = new System.Drawing.Point(20, 110); this.btnEkle.Size = new System.Drawing.Size(110, 32); this.btnEkle.Text = "➕ Ekle"; this.btnEkle.UseVisualStyleBackColor=false; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(33,150,243); this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnGuncelle.ForeColor = System.Drawing.Color.White; this.btnGuncelle.Location = new System.Drawing.Point(140, 110); this.btnGuncelle.Size = new System.Drawing.Size(110, 32); this.btnGuncelle.Text = "✏️ Güncelle"; this.btnGuncelle.UseVisualStyleBackColor=false; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(229,57,53); this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnSil.ForeColor = System.Drawing.Color.White; this.btnSil.Location = new System.Drawing.Point(260, 110); this.btnSil.Size = new System.Drawing.Size(110, 32); this.btnSil.Text = "🗑️ Sil"; this.btnSil.UseVisualStyleBackColor=false; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(96,125,139); this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnListele.ForeColor = System.Drawing.Color.White; this.btnListele.Location = new System.Drawing.Point(380, 110); this.btnListele.Size = new System.Drawing.Size(110, 32); this.btnListele.Text = "📋 Listele"; this.btnListele.UseVisualStyleBackColor=false; this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            this.btnGetir.BackColor = System.Drawing.Color.FromArgb(255,152,0); this.btnGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnGetir.ForeColor = System.Drawing.Color.White; this.btnGetir.Location = new System.Drawing.Point(500, 110); this.btnGetir.Size = new System.Drawing.Size(110, 32); this.btnGetir.Text = "🔎 Getir (ID)"; this.btnGetir.UseVisualStyleBackColor=false; this.btnGetir.Click += new System.EventHandler(this.btnGetir_Click);
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(158,158,158); this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnTemizle.ForeColor = System.Drawing.Color.White; this.btnTemizle.Location = new System.Drawing.Point(620, 110); this.btnTemizle.Size = new System.Drawing.Size(110, 32); this.btnTemizle.Text = "🧹 Temizle"; this.btnTemizle.UseVisualStyleBackColor=false; this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // dgv
            this.dgv.AllowUserToAddRows=false; this.dgv.AllowUserToDeleteRows=false; this.dgv.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor=System.Drawing.Color.White; this.dgv.Dock=System.Windows.Forms.DockStyle.Fill; this.dgv.Location=new System.Drawing.Point(0,225);
            this.dgv.MultiSelect=false; this.dgv.ReadOnly=true; this.dgv.RowHeadersVisible=false; this.dgv.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size=new System.Drawing.Size(980,295); this.dgv.TabIndex=2; this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // lblDurum
            this.lblDurum.BackColor = System.Drawing.Color.FromArgb(245,245,245); this.lblDurum.Dock=System.Windows.Forms.DockStyle.Bottom; this.lblDurum.Location=new System.Drawing.Point(0,520); this.lblDurum.Padding=new System.Windows.Forms.Padding(10,0,0,0); this.lblDurum.Size=new System.Drawing.Size(980,30); this.lblDurum.Text="Hazır."; this.lblDurum.TextAlign=System.Drawing.ContentAlignment.MiddleLeft;
            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.BackColor=System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(980, 550); this.Controls.Add(this.dgv); this.Controls.Add(this.lblDurum); this.Controls.Add(this.grpForm); this.Controls.Add(this.lblBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 9F); this.Name = "TedarikcilerForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Tedarikçiler"; this.Load += new System.EventHandler(this.TedarikcilerForm_Load);
            this.grpForm.ResumeLayout(false); this.grpForm.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit(); this.ResumeLayout(false);
        }
        private System.Windows.Forms.Label lblBaslik; private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Label lblId; private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblFirma; private System.Windows.Forms.TextBox txtFirma;
        private System.Windows.Forms.Label lblYetkili; private System.Windows.Forms.TextBox txtYetkili;
        private System.Windows.Forms.Label lblTelefon; private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEmail; private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAdres; private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Button btnEkle; private System.Windows.Forms.Button btnGuncelle; private System.Windows.Forms.Button btnSil; private System.Windows.Forms.Button btnListele; private System.Windows.Forms.Button btnGetir; private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgv; private System.Windows.Forms.Label lblDurum;
    }
}
''')
print('tedarikciler done')
