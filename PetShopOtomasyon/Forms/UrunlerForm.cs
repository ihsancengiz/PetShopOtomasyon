using System;
using System.Data;
using System.Windows.Forms;

namespace PetShopOtomasyon.Forms
{
    public partial class UrunlerForm : Form
    {
        public UrunlerForm() { InitializeComponent(); }
        private void UrunlerForm_Load(object sender, EventArgs e) { KategorileriYukle(); TedarikcileriYukle(); Listele(); }

        private void KategorileriYukle()
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Kategoriler_Listele");
                cmbKategori.DataSource = dt; cmbKategori.DisplayMember = "KategoriAdi"; cmbKategori.ValueMember = "KategoriID"; cmbKategori.SelectedIndex = -1;
            }
            catch (Exception ex) { Db.ShowError(ex, "Kategoriler yüklenirken"); }
        }
        private void TedarikcileriYukle()
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Tedarikciler_Listele");
                cmbTedarikci.DataSource = dt; cmbTedarikci.DisplayMember = "FirmaAdi"; cmbTedarikci.ValueMember = "TedarikciID"; cmbTedarikci.SelectedIndex = -1;
            }
            catch (Exception ex) { Db.ShowError(ex, "Tedarikçiler yüklenirken"); }
        }

        private void Listele()
        {
            try { dgv.DataSource = Db.ExecuteTable("dbo.sp_Urunler_Listele"); dgv.ClearSelection(); lblDurum.Text = "Toplam ürün: " + ((DataTable)dgv.DataSource).Rows.Count + " | Trigger: Urunler INSERT/UPDATE/DELETE -> IslemLoglari"; }
            catch (Exception ex) { Db.ShowError(ex, "Listele"); }
        }
        private void Temizle()
        {
            txtId.Clear(); txtAd.Clear(); txtFiyat.Text = "0"; txtStok.Text = "0"; txtKritik.Text = "5";
            cmbKategori.SelectedIndex = -1; cmbTedarikci.SelectedIndex = -1; chkAktif.Checked = true; txtAd.Focus();
        }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.CurrentRow == null) return;
            var r = dgv.CurrentRow;
            txtId.Text = r.Cells["UrunID"].Value?.ToString();
            txtAd.Text = r.Cells["UrunAdi"].Value?.ToString();
            if (r.Cells["KategoriID"].Value != DBNull.Value) cmbKategori.SelectedValue = Convert.ToInt32(r.Cells["KategoriID"].Value);
            if (r.Cells["TedarikciID"].Value != DBNull.Value) cmbTedarikci.SelectedValue = Convert.ToInt32(r.Cells["TedarikciID"].Value);
            txtFiyat.Text = r.Cells["BirimFiyat"].Value?.ToString();
            txtStok.Text = r.Cells["StokMiktari"].Value?.ToString();
            txtKritik.Text = r.Cells["KritikStok"].Value?.ToString();
            chkAktif.Checked = r.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(r.Cells["AktifMi"].Value);
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text)) { Db.ShowInfo("Ürün adı zorunludur.", "Uyarı"); return; }
                if (cmbKategori.SelectedValue == null || cmbTedarikci.SelectedValue == null) { Db.ShowInfo("Kategori ve tedarikçi seçin.", "Uyarı"); return; }
                if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat) || !int.TryParse(txtStok.Text, out int stok) || !int.TryParse(txtKritik.Text, out int kritik))
                { Db.ShowInfo("Fiyat/Stok/Kritik sayısal olmalıdır.", "Uyarı"); return; }
                var pOut = Db.OutInt("@YeniID");
                Db.ExecuteNonQuery("dbo.sp_Urunler_Ekle",
                    Db.In("@UrunAdi", txtAd.Text.Trim()),
                    Db.In("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    Db.In("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    Db.In("@BirimFiyat", fiyat), Db.In("@StokMiktari", stok), Db.In("@KritikStok", kritik),
                    Db.In("@AktifMi", chkAktif.Checked), pOut);
                Db.ShowInfo("Ürün eklendi. ID: " + pOut.Value + "\n(Trigger: Urunler INSERT logu yazıldı)", "Başarılı");
                Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Ekle"); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Güncellemek için kayıt seçin.", "Uyarı"); return; }
                if (cmbKategori.SelectedValue == null || cmbTedarikci.SelectedValue == null) { Db.ShowInfo("Kategori ve tedarikçi seçin.", "Uyarı"); return; }
                if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat) || !int.TryParse(txtStok.Text, out int stok) || !int.TryParse(txtKritik.Text, out int kritik))
                { Db.ShowInfo("Fiyat/Stok/Kritik sayısal olmalıdır.", "Uyarı"); return; }
                Db.ExecuteNonQuery("dbo.sp_Urunler_Guncelle",
                    Db.In("@UrunID", id), Db.In("@UrunAdi", txtAd.Text.Trim()),
                    Db.In("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    Db.In("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    Db.In("@BirimFiyat", fiyat), Db.In("@StokMiktari", stok), Db.In("@KritikStok", kritik),
                    Db.In("@AktifMi", chkAktif.Checked));
                Db.ShowInfo("Ürün güncellendi.\n(Trigger: Urunler UPDATE logu yazıldı)", "Başarılı");
                Listele();
            }
            catch (Exception ex) { Db.ShowError(ex, "Güncelle"); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Silmek için kayıt seçin.", "Uyarı"); return; }
                if (!Db.Confirm("Seçili ürün silinsin mi? ID: " + id + "\n(Satış detayı varsa silinemez)", "Silme Onayı")) return;
                Db.ExecuteNonQuery("dbo.sp_Urunler_Sil", Db.In("@UrunID", id));
                Db.ShowInfo("Ürün silindi.\n(Trigger: Urunler DELETE logu yazıldı)", "Başarılı");
                Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Sil"); }
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Getirmek için ID girin.", "Uyarı"); return; }
                var dt = Db.ExecuteTable("dbo.sp_Urunler_Getir", Db.In("@UrunID", id));
                if (dt.Rows.Count == 0) { Db.ShowInfo("Kayıt bulunamadı.", "Bilgi"); return; }
                dgv.DataSource = dt;
                var r = dt.Rows[0];
                txtAd.Text = r["UrunAdi"].ToString();
                cmbKategori.SelectedValue = Convert.ToInt32(r["KategoriID"]);
                cmbTedarikci.SelectedValue = Convert.ToInt32(r["TedarikciID"]);
                txtFiyat.Text = r["BirimFiyat"].ToString(); txtStok.Text = r["StokMiktari"].ToString(); txtKritik.Text = r["KritikStok"].ToString();
                chkAktif.Checked = Convert.ToBoolean(r["AktifMi"]);
            }
            catch (Exception ex) { Db.ShowError(ex, "Getir"); }
        }

        // --- Ekstra butonlar (trigger tablosu) ---
        private void btnKritikStok_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Urunler_Listele");
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows)
                {
                    int stok = Convert.ToInt32(r["StokMiktari"]);
                    int kritik = Convert.ToInt32(r["KritikStok"]);
                    if (stok <= kritik) filtered.ImportRow(r);
                }
                dgv.DataSource = filtered;
                lblDurum.Text = "Kritik stokta olan ürün sayısı: " + filtered.Rows.Count;
                if (filtered.Rows.Count == 0) Db.ShowInfo("Kritik stokta ürün yok.", "Bilgi");
            }
            catch (Exception ex) { Db.ShowError(ex, "Kritik Stok"); }
        }

        private void btnAdaGoreAra_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Urunler_Listele");
                string q = (txtAra.Text ?? "").Trim().ToLowerInvariant();
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows)
                {
                    string ad = (r["UrunAdi"]?.ToString() ?? "").ToLowerInvariant();
                    if (string.IsNullOrEmpty(q) || ad.Contains(q)) filtered.ImportRow(r);
                }
                dgv.DataSource = filtered;
                lblDurum.Text = "Arama sonucu: " + filtered.Rows.Count + " kayıt (UrunAdi indexi: IX_Urunler_UrunAdi).";
            }
            catch (Exception ex) { Db.ShowError(ex, "Ara"); }
        }

        private void btnUrunLoglari_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_IslemLoglari_Listele");
                var filtered = dt.Clone();
                foreach (DataRow r in dt.Rows)
                {
                    if (string.Equals(r["TabloAdi"]?.ToString(), "Urunler", StringComparison.OrdinalIgnoreCase))
                        filtered.ImportRow(r);
                }
                dgv.DataSource = filtered;
                lblDurum.Text = "Urunler trigger logları: " + filtered.Rows.Count + " kayıt gösteriliyor.";
            }
            catch (Exception ex) { Db.ShowError(ex, "Loglar"); }
        }
    }
}
