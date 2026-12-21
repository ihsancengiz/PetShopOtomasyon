using System;
using System.Data;
using System.Windows.Forms;

namespace PetShopOtomasyon.Forms
{
    public partial class SatislarForm : Form
    {
        public SatislarForm() { InitializeComponent(); }
        private void SatislarForm_Load(object sender, EventArgs e) { MusterileriYukle(); Listele(); }
        private void MusterileriYukle()
        {
            try
            {
                var dt = Db.ExecuteTable("dbo.sp_Musteriler_Listele");
                cmbMusteri.DataSource = dt; cmbMusteri.DisplayMember = "AdSoyad"; cmbMusteri.ValueMember = "MusteriID"; cmbMusteri.SelectedIndex = -1;
            }
            catch (Exception ex) { Db.ShowError(ex, "Müşteriler yüklenirken"); }
        }
        private void Listele()
        {
            try { dgv.DataSource = Db.ExecuteTable("dbo.sp_Satislar_Listele"); dgv.ClearSelection(); lblDurum.Text = "Toplam satış: " + ((DataTable)dgv.DataSource).Rows.Count; }
            catch (Exception ex) { Db.ShowError(ex, "Listele"); }
        }
        private void Temizle() { txtId.Clear(); cmbMusteri.SelectedIndex = -1; cmbOdeme.SelectedIndex = 0; cmbDurum.SelectedIndex = 0; txtAciklama.Clear(); }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.CurrentRow == null) return; var r = dgv.CurrentRow;
            txtId.Text = r.Cells["SatisID"].Value?.ToString();
            if (r.Cells["MusteriID"].Value != DBNull.Value) cmbMusteri.SelectedValue = Convert.ToInt32(r.Cells["MusteriID"].Value);
            cmbOdeme.Text = r.Cells["OdemeTipi"].Value?.ToString();
            cmbDurum.Text = r.Cells["Durum"].Value?.ToString();
            txtAciklama.Text = r.Cells["Aciklama"].Value?.ToString();
        }
        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMusteri.SelectedValue == null) { Db.ShowInfo("Müşteri seçin.", "Uyarı"); return; }
                var pOut = Db.OutInt("@YeniID");
                Db.ExecuteNonQuery("dbo.sp_Satislar_Ekle", Db.In("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue)), Db.In("@OdemeTipi", cmbOdeme.Text), Db.In("@Aciklama", txtAciklama.Text.Trim()), Db.In("@Durum", cmbDurum.Text), pOut);
                Db.ShowInfo("Satış oluşturuldu. ID: " + pOut.Value, "Başarılı"); Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Ekle"); }
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Güncellemek için kayıt seçin.", "Uyarı"); return; }
                if (cmbMusteri.SelectedValue == null) { Db.ShowInfo("Müşteri seçin.", "Uyarı"); return; }
                Db.ExecuteNonQuery("dbo.sp_Satislar_Guncelle", Db.In("@SatisID", id), Db.In("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue)), Db.In("@OdemeTipi", cmbOdeme.Text), Db.In("@Durum", cmbDurum.Text), Db.In("@Aciklama", txtAciklama.Text.Trim()));
                Db.ShowInfo("Satış güncellendi.", "Başarılı"); Listele();
            }
            catch (Exception ex) { Db.ShowError(ex, "Güncelle"); }
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Silmek için kayıt seçin.", "Uyarı"); return; }
                if (!Db.Confirm("Seçili satış silinsin mi? (Detayları varsa önce detaylar silinmeli) ID: " + id, "Silme Onayı")) return;
                Db.ExecuteNonQuery("dbo.sp_Satislar_Sil", Db.In("@SatisID", id));
                Db.ShowInfo("Satış silindi.", "Başarılı"); Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Sil"); }
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Getirmek için ID girin.", "Uyarı"); return; }
                var dt = Db.ExecuteTable("dbo.sp_Satislar_Getir", Db.In("@SatisID", id));
                if (dt.Rows.Count == 0) { Db.ShowInfo("Kayıt bulunamadı.", "Bilgi"); return; }
                var r = dt.Rows[0]; cmbMusteri.SelectedValue = Convert.ToInt32(r["MusteriID"]); cmbOdeme.Text = r["OdemeTipi"].ToString(); cmbDurum.Text = r["Durum"].ToString(); txtAciklama.Text = r["Aciklama"].ToString(); dgv.DataSource = dt;
            }
            catch (Exception ex) { Db.ShowError(ex, "Getir"); }
        }
    }
}
