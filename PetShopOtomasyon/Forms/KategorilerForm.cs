using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PetShopOtomasyon.Forms
{
    public partial class KategorilerForm : Form
    {
        public KategorilerForm() { InitializeComponent(); }

        private void KategorilerForm_Load(object sender, EventArgs e) { Listele(); }

        private void Listele()
        {
            try
            {
                dgv.DataSource = Db.ExecuteTable("dbo.sp_Kategoriler_Listele");
                dgv.ClearSelection();
                lblDurum.Text = "Toplam kayit: " + ((DataTable)dgv.DataSource).Rows.Count;
            }
            catch (Exception ex) { Db.ShowError(ex, "Listele"); }
        }

        private void Temizle()
        {
            txtId.Clear(); txtAd.Clear(); txtAciklama.Clear(); chkAktif.Checked = true; txtAd.Focus();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.CurrentRow == null) return;
            var r = dgv.CurrentRow;
            txtId.Text = r.Cells["KategoriID"].Value?.ToString();
            txtAd.Text = r.Cells["KategoriAdi"].Value?.ToString();
            txtAciklama.Text = r.Cells["Aciklama"].Value?.ToString();
            chkAktif.Checked = r.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(r.Cells["AktifMi"].Value);
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text)) { Db.ShowInfo("Kategori adı zorunludur.", "Uyarı"); return; }
                var pOut = Db.OutInt("@YeniID");
                Db.ExecuteNonQuery("dbo.sp_Kategoriler_Ekle",
                    Db.In("@KategoriAdi", txtAd.Text.Trim()),
                    Db.In("@Aciklama", txtAciklama.Text.Trim()),
                    Db.In("@AktifMi", chkAktif.Checked),
                    pOut);
                Db.ShowInfo("Kategori eklendi. ID: " + pOut.Value, "Başarılı");
                Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Ekle"); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Güncellemek için listeden bir kayıt seçin.", "Uyarı"); return; }
                if (string.IsNullOrWhiteSpace(txtAd.Text)) { Db.ShowInfo("Kategori adı zorunludur.", "Uyarı"); return; }
                Db.ExecuteNonQuery("dbo.sp_Kategoriler_Guncelle",
                    Db.In("@KategoriID", id),
                    Db.In("@KategoriAdi", txtAd.Text.Trim()),
                    Db.In("@Aciklama", txtAciklama.Text.Trim()),
                    Db.In("@AktifMi", chkAktif.Checked));
                Db.ShowInfo("Kategori güncellendi.", "Başarılı");
                Listele();
            }
            catch (Exception ex) { Db.ShowError(ex, "Güncelle"); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Silmek için listeden bir kayıt seçin.", "Uyarı"); return; }
                if (!Db.Confirm("Seçili kategori silinsin mi?\nID: " + id, "Silme Onayı")) return;
                Db.ExecuteNonQuery("dbo.sp_Kategoriler_Sil", Db.In("@KategoriID", id));
                Db.ShowInfo("Kategori silindi.", "Başarılı");
                Listele(); Temizle();
            }
            catch (Exception ex) { Db.ShowError(ex, "Sil"); }
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id)) { Db.ShowInfo("Getirmek için ID girin.", "Uyarı"); return; }
                var dt = Db.ExecuteTable("dbo.sp_Kategoriler_Getir", Db.In("@KategoriID", id));
                if (dt.Rows.Count == 0) { Db.ShowInfo("Kayıt bulunamadı.", "Bilgi"); return; }
                var r = dt.Rows[0];
                txtAd.Text = r["KategoriAdi"].ToString();
                txtAciklama.Text = r["Aciklama"].ToString();
                chkAktif.Checked = Convert.ToBoolean(r["AktifMi"]);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { Db.ShowError(ex, "Getir"); }
        }
    }
}
