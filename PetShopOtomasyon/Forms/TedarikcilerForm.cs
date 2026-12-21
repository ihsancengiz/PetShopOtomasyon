using System;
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
