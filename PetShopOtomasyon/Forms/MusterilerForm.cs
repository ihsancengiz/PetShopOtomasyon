using System;
using System.Data;
using System.Windows.Forms;

namespace PetShopOtomasyon.Forms
{
    public partial class MusterilerForm : Form
    {
        public MusterilerForm() { InitializeComponent(); }
        private void MusterilerForm_Load(object sender, EventArgs e) { Listele(); }
        private void Listele()
        {
            try { dgv.DataSource = Db.ExecuteTable("dbo.sp_Musteriler_Listele"); dgv.ClearSelection(); lblDurum.Text = "Toplam müşteri: " + ((DataTable)dgv.DataSource).Rows.Count + " | Trigger: INSERT/UPDATE + INSTEAD OF DELETE (soft delete)"; }
            catch (Exception ex) { Db.ShowError(ex, "Listele"); }
        }
        private void Temizle() { txtId.Clear(); txtAd.Clear(); txtSoyad.Clear(); txtTelefon.Clear(); txtEmail.Clear(); txtAdres.Clear(); chkAktif.Checked = true; txtAd.Focus(); }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.CurrentRow == null) return; var r = dgv.CurrentRow;
            txtId.Text = r.Cells["MusteriID"].Value?.ToString();
            txtAd.Text = r.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = r.Cells["Soyad"].Value?.ToString();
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
                if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
                { Db.ShowInfo("Ad, Soyad ve Telefon zorunludur.", "Uyarı"); return; }
                var pOut = Db.OutInt("@YeniID");
                Db.ExecuteNonQuery("dbo.sp_Musteriler_Ekle", Db.In("@Ad", txtAd.Text.Trim()), Db.In("@Soyad", txtSoyad.Text.Trim()), Db.In("@Telefon", txtTelefon.Text.Trim()), Db.In("@Email", txtEmail.Text.Trim()), Db.In("@Adres", txtAdres.Text.Trim()), Db.In("@AktifMi", chkAktif.Checked), pOut);
                Db.ShowInfo("Müşteri eklendi. ID: " + pOut.Value + "\n(Trigger: AFTER INSERT log yazıldı)", "Başarılı"); Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Ekle"); }
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Güncellemek için kayıt seçin.", "Uyarı"); return; }
                Db.ExecuteNonQuery("dbo.sp_Musteriler_Guncelle", Db.In("@MusteriID", id), Db.In("@Ad", txtAd.Text.Trim()), Db.In("@Soyad", txtSoyad.Text.Trim()), Db.In("@Telefon", txtTelefon.Text.Trim()), Db.In("@Email", txtEmail.Text.Trim()), Db.In("@Adres", txtAdres.Text.Trim()), Db.In("@AktifMi", chkAktif.Checked));
                Db.ShowInfo("Müşteri güncellendi.\n(Trigger: AFTER UPDATE log yazıldı)", "Başarılı"); Listele();
            }
            catch (Exception ex) { Db.ShowError(ex, "Güncelle"); }
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Silmek için kayıt seçin.", "Uyarı"); return; }
                if (!Db.Confirm("Seçili müşteri için SİLME işlemi uygulanacak.\n\nNOT: Bu tabloda INSTEAD OF DELETE trigger vardır.\nKayıt fiziksel olarak silinmeyecek, AktifMi=0 (soft delete/arsiv) yapılacak ve IslemLoglari'na kaydedilecektir.\n\nDevam edilsin mi?", "Soft Delete Onayı")) return;
                Db.ExecuteNonQuery("dbo.sp_Musteriler_Sil", Db.In("@MusteriID", id));
                Db.ShowInfo("Silme komutu çalıştırıldı.\nINSTEAD OF DELETE trigger kaydı FİZİKSEL silmedi; müşteri pasife (AktifMi=0) çekildi ve loglandı.", "Başarılı (Soft Delete)");
                Listele();
            }
            catch (Exception ex) { Db.ShowError(ex, "Sil"); }
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Getirmek için ID girin.", "Uyarı"); return; }
                var dt = Db.ExecuteTable("dbo.sp_Musteriler_Getir", Db.In("@MusteriID", id));
                if (dt.Rows.Count == 0) { Db.ShowInfo("Kayıt bulunamadı.", "Bilgi"); return; }
                var r = dt.Rows[0]; txtAd.Text = r["Ad"].ToString(); txtSoyad.Text = r["Soyad"].ToString(); txtTelefon.Text = r["Telefon"].ToString(); txtEmail.Text = r["Email"].ToString(); txtAdres.Text = r["Adres"].ToString(); chkAktif.Checked = Convert.ToBoolean(r["AktifMi"]); dgv.DataSource = dt;
            }
            catch (Exception ex) { Db.ShowError(ex, "Getir"); }
        }

        // Ekstra (trigger tablosu)
        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Musteriler_Listele");
                string q = (txtAra.Text ?? "").Trim().ToLowerInvariant();
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows)
                {
                    string adsoyad = (r["AdSoyad"]?.ToString() ?? "").ToLowerInvariant();
                    string tel = (r["Telefon"]?.ToString() ?? "").ToLowerInvariant();
                    if (string.IsNullOrEmpty(q) || adsoyad.Contains(q) || tel.Contains(q)) filtered.ImportRow(r);
                }
                dgv.DataSource = filtered;
                lblDurum.Text = "Arama sonucu: " + filtered.Rows.Count + " kayıt. (Index: IX_Musteriler_AdSoyad, UQ_Musteriler_Telefon)";
            }
            catch (Exception ex) { Db.ShowError(ex, "Ara"); }
        }
        private void btnSadeceAktif_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Musteriler_Listele");
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows) if (r["AktifMi"] != DBNull.Value && Convert.ToBoolean(r["AktifMi"])) filtered.ImportRow(r);
                dgv.DataSource = filtered; lblDurum.Text = "Aktif müşteriler: " + filtered.Rows.Count;
            }
            catch (Exception ex) { Db.ShowError(ex, "Filtre"); }
        }
        private void btnPasifler_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Musteriler_Listele");
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows) if (r["AktifMi"] != DBNull.Value && !Convert.ToBoolean(r["AktifMi"])) filtered.ImportRow(r);
                dgv.DataSource = filtered; lblDurum.Text = "Pasif (soft-delete) müşteriler: " + filtered.Rows.Count;
            }
            catch (Exception ex) { Db.ShowError(ex, "Filtre"); }
        }
        private void btnMusteriLoglari_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_IslemLoglari_Listele");
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows) if (string.Equals(r["TabloAdi"]?.ToString(), "Musteriler", StringComparison.OrdinalIgnoreCase)) filtered.ImportRow(r);
                dgv.DataSource = filtered; lblDurum.Text = "Musteriler trigger logları: " + filtered.Rows.Count + " kayıt.";
            }
            catch (Exception ex) { Db.ShowError(ex, "Loglar"); }
        }
    }
}
