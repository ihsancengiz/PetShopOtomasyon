using System;
using System.Data;
using System.Windows.Forms;

namespace PetShopOtomasyon.Forms
{
    public partial class IslemLoglariForm : Form
    {
        public IslemLoglariForm() { InitializeComponent(); }
        private void IslemLoglariForm_Load(object sender, EventArgs e) { Listele(); }
        private void Listele()
        {
            try { dgv.DataSource = Db.ExecuteTable("dbo.sp_IslemLoglari_Listele"); dgv.ClearSelection(); lblDurum.Text = "Toplam log: " + ((DataTable)dgv.DataSource).Rows.Count; }
            catch (Exception ex) { Db.ShowError(ex, "Listele"); }
        }
        private void Temizle() { txtId.Clear(); txtTablo.Clear(); txtIslemTipi.Clear(); txtKayitPK.Clear(); txtEski.Clear(); txtYeni.Clear(); txtAciklama.Clear(); }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.CurrentRow == null) return; var r = dgv.CurrentRow;
            txtId.Text = r.Cells["LogID"].Value?.ToString();
            txtTablo.Text = r.Cells["TabloAdi"].Value?.ToString();
            txtIslemTipi.Text = r.Cells["IslemTipi"].Value?.ToString();
            txtKayitPK.Text = r.Cells["KayitPK"].Value?.ToString();
            txtEski.Text = r.Cells["EskiDeger"].Value?.ToString();
            txtYeni.Text = r.Cells["YeniDeger"].Value?.ToString();
            txtAciklama.Text = r.Cells["Aciklama"].Value?.ToString();
        }
        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTablo.Text) || string.IsNullOrWhiteSpace(txtIslemTipi.Text)) { Db.ShowInfo("TabloAdi ve IslemTipi zorunludur.", "Uyarı"); return; }
                var pOut = Db.OutInt("@YeniID");
                Db.ExecuteNonQuery("dbo.sp_IslemLoglari_Ekle", Db.In("@TabloAdi", txtTablo.Text.Trim()), Db.In("@IslemTipi", txtIslemTipi.Text.Trim()), Db.In("@KayitPK", txtKayitPK.Text.Trim()), Db.In("@EskiDeger", txtEski.Text), Db.In("@YeniDeger", txtYeni.Text), Db.In("@Aciklama", txtAciklama.Text.Trim()), pOut);
                Db.ShowInfo("Log eklendi. ID: " + pOut.Value, "Başarılı"); Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Ekle"); }
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Güncellemek için kayıt seçin.", "Uyarı"); return; }
                Db.ExecuteNonQuery("dbo.sp_IslemLoglari_Guncelle", Db.In("@LogID", id), Db.In("@Aciklama", txtAciklama.Text.Trim()));
                Db.ShowInfo("Log açıklaması güncellendi. (Audit kaydı; sadece açıklama güncellenir)", "Başarılı"); Listele();
            }
            catch (Exception ex) { Db.ShowError(ex, "Güncelle"); }
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Silmek için kayıt seçin.", "Uyarı"); return; }
                if (!Db.Confirm("Seçili log silinsin mi? ID: " + id, "Silme Onayı")) return;
                Db.ExecuteNonQuery("dbo.sp_IslemLoglari_Sil", Db.In("@LogID", id));
                Db.ShowInfo("Log silindi.", "Başarılı"); Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Sil"); }
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Getirmek için ID girin.", "Uyarı"); return; }
                var dt = Db.ExecuteTable("dbo.sp_IslemLoglari_Getir", Db.In("@LogID", id));
                if (dt.Rows.Count == 0) { Db.ShowInfo("Kayıt bulunamadı.", "Bilgi"); return; }
                var r = dt.Rows[0]; txtTablo.Text = r["TabloAdi"].ToString(); txtIslemTipi.Text = r["IslemTipi"].ToString(); txtKayitPK.Text = r["KayitPK"].ToString(); txtEski.Text = r["EskiDeger"].ToString(); txtYeni.Text = r["YeniDeger"].ToString(); txtAciklama.Text = r["Aciklama"].ToString(); dgv.DataSource = dt;
            }
            catch (Exception ex) { Db.ShowError(ex, "Getir"); }
        }
    }
}
