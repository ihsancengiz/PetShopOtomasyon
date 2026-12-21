using System;
using System.Data;
using System.Windows.Forms;

namespace PetShopOtomasyon.Forms
{
    public partial class SatisDetayForm : Form
    {
        public SatisDetayForm() { InitializeComponent(); }
        private void SatisDetayForm_Load(object sender, EventArgs e) { SatislariYukle(); UrunleriYukle(); Listele(); }

        private void SatislariYukle()
        {
            try { var dt = Db.ExecuteTable("dbo.sp_Satislar_Listele"); cmbSatis.DataSource = dt; cmbSatis.DisplayMember = "SatisID"; cmbSatis.ValueMember = "SatisID"; cmbSatis.SelectedIndex = -1; }
            catch (Exception ex) { Db.ShowError(ex, "Satışlar yüklenirken"); }
        }
        private void UrunleriYukle()
        {
            try { var dt = Db.ExecuteTable("dbo.sp_Urunler_Listele"); cmbUrun.DataSource = dt; cmbUrun.DisplayMember = "UrunAdi"; cmbUrun.ValueMember = "UrunID"; cmbUrun.SelectedIndex = -1; }
            catch (Exception ex) { Db.ShowError(ex, "Ürünler yüklenirken"); }
        }
        private void Listele()
        {
            try { dgv.DataSource = Db.ExecuteTable("dbo.sp_SatisDetay_Listele", Db.In("@SatisID", DBNull.Value)); dgv.ClearSelection(); lblDurum.Text = "Toplam detay: " + ((DataTable)dgv.DataSource).Rows.Count + " | Trigger: INSERT/UPDATE/DELETE stok hareketi + log"; }
            catch (Exception ex) { Db.ShowError(ex, "Listele"); }
        }
        private void Temizle() { txtId.Clear(); cmbSatis.SelectedIndex = -1; cmbUrun.SelectedIndex = -1; txtAdet.Text = "1"; txtBirimFiyat.Clear(); }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.CurrentRow == null) return; var r = dgv.CurrentRow;
            txtId.Text = r.Cells["DetayID"].Value?.ToString();
            if (r.Cells["SatisID"].Value != DBNull.Value) cmbSatis.SelectedValue = Convert.ToInt32(r.Cells["SatisID"].Value);
            if (r.Cells["UrunID"].Value != DBNull.Value) cmbUrun.SelectedValue = Convert.ToInt32(r.Cells["UrunID"].Value);
            txtAdet.Text = r.Cells["Adet"].Value?.ToString();
            txtBirimFiyat.Text = r.Cells["BirimFiyat"].Value?.ToString();
        }
        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSatis.SelectedValue == null || cmbUrun.SelectedValue == null) { Db.ShowInfo("Satış ve Ürün seçin.", "Uyarı"); return; }
                if (!int.TryParse(txtAdet.Text, out int adet) || adet <= 0) { Db.ShowInfo("Adet 0'dan büyük olmalı.", "Uyarı"); return; }
                decimal? fiyat = null; if (decimal.TryParse(txtBirimFiyat.Text, out decimal pf)) fiyat = pf;
                var pOut = Db.OutInt("@YeniID");
                Db.ExecuteNonQuery("dbo.sp_SatisDetay_Ekle",
                    Db.In("@SatisID", Convert.ToInt32(cmbSatis.SelectedValue)),
                    Db.In("@UrunID", Convert.ToInt32(cmbUrun.SelectedValue)),
                    Db.In("@Adet", adet),
                    Db.In("@BirimFiyat", (object)fiyat ?? DBNull.Value),
                    pOut);
                Db.ShowInfo("Satış detayı eklendi. ID: " + pOut.Value + "\n(Trigger: stok düşüldü + log yazıldı)", "Başarılı");
                Listele(); UrunleriYukle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Ekle"); }
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Güncellemek için kayıt seçin.", "Uyarı"); return; }
                if (!int.TryParse(txtAdet.Text, out int adet) || adet <= 0) { Db.ShowInfo("Adet 0'dan büyük olmalı.", "Uyarı"); return; }
                if (!decimal.TryParse(txtBirimFiyat.Text, out decimal fiyat)) { Db.ShowInfo("Birim fiyat sayısal olmalı.", "Uyarı"); return; }
                Db.ExecuteNonQuery("dbo.sp_SatisDetay_Guncelle", Db.In("@DetayID", id), Db.In("@Adet", adet), Db.In("@BirimFiyat", fiyat));
                Db.ShowInfo("Detay güncellendi.\n(Trigger: stok farkı ayarlandı + log yazıldı)", "Başarılı"); Listele(); UrunleriYukle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Güncelle"); }
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Silmek için kayıt seçin.", "Uyarı"); return; }
                if (!Db.Confirm("Seçili satış detayı silinsin mi? (Stok iade edilecek)", "Silme Onayı")) return;
                Db.ExecuteNonQuery("dbo.sp_SatisDetay_Sil", Db.In("@DetayID", id));
                Db.ShowInfo("Detay silindi.\n(Trigger: stok iade edildi + log yazıldı)", "Başarılı"); Listele(); UrunleriYukle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Sil"); }
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Getirmek için ID girin.", "Uyarı"); return; }
                var dt = Db.ExecuteTable("dbo.sp_SatisDetay_Getir", Db.In("@DetayID", id));
                if (dt.Rows.Count == 0) { Db.ShowInfo("Kayıt bulunamadı.", "Bilgi"); return; }
                var r = dt.Rows[0]; cmbSatis.SelectedValue = Convert.ToInt32(r["SatisID"]); cmbUrun.SelectedValue = Convert.ToInt32(r["UrunID"]); txtAdet.Text = r["Adet"].ToString(); txtBirimFiyat.Text = r["BirimFiyat"].ToString(); dgv.DataSource = dt;
            }
            catch (Exception ex) { Db.ShowError(ex, "Getir"); }
        }

        // Ekstra (trigger tablosu)
        private void btnSatisinDetaylari_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSatis.SelectedValue == null) { Db.ShowInfo("Önce bir Satış seçin.", "Uyarı"); return; }
                int satisId = Convert.ToInt32(cmbSatis.SelectedValue);
                dgv.DataSource = Db.ExecuteTable("dbo.sp_SatisDetay_Listele", Db.In("@SatisID", satisId));
                // toplam göster
                decimal toplam = 0;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells["SatirTutari"].Value != null && row.Cells["SatirTutari"].Value != DBNull.Value)
                        toplam += Convert.ToDecimal(row.Cells["SatirTutari"].Value);
                }
                lblDurum.Text = "SatisID=" + satisId + " detayları listelendi. Satır sayısı: " + dgv.Rows.Count + " | Hesaplanan toplam: " + toplam.ToString("N2") + " TL";
            }
            catch (Exception ex) { Db.ShowError(ex, "Satış Detayları"); }
        }

        private void btnStokDurumu_Click(object sender, EventArgs e)
        {
            try { dgv.DataSource = Db.ExecuteTable("dbo.sp_Urunler_Listele"); lblDurum.Text = "Ürün stok durumu gösteriliyor (SatisDetay trigger'ı stokları etkiler)."; }
            catch (Exception ex) { Db.ShowError(ex, "Stok Durumu"); }
        }

        private void btnDetayLoglari_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_IslemLoglari_Listele");
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows) if (string.Equals(r["TabloAdi"]?.ToString(), "SatisDetay", StringComparison.OrdinalIgnoreCase)) filtered.ImportRow(r);
                dgv.DataSource = filtered; lblDurum.Text = "SatisDetay trigger logları: " + filtered.Rows.Count + " kayıt.";
            }
            catch (Exception ex) { Db.ShowError(ex, "Loglar"); }
        }
    }
}
