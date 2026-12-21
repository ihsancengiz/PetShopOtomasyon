using System;
using System.Drawing;
using System.Windows.Forms;
using PetShopOtomasyon.Forms;

namespace PetShopOtomasyon
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblDurum.Text = "Hazir. Bir tablo secin.";
        }

        private void OpenForm(Form frm)
        {
            try
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this);
                lblDurum.Text = frm.Text + " kapatildi.";
            }
            catch (Exception ex)
            {
                Db.ShowError(ex, "Form acilirken hata");
            }
        }

        private void btnKategoriler_Click(object sender, EventArgs e) { OpenForm(new KategorilerForm()); }
        private void btnTedarikciler_Click(object sender, EventArgs e) { OpenForm(new TedarikcilerForm()); }
        private void btnUrunler_Click(object sender, EventArgs e) { OpenForm(new UrunlerForm()); }
        private void btnMusteriler_Click(object sender, EventArgs e) { OpenForm(new MusterilerForm()); }
        private void btnSatislar_Click(object sender, EventArgs e) { OpenForm(new SatislarForm()); }
        private void btnSatisDetay_Click(object sender, EventArgs e) { OpenForm(new SatisDetayForm()); }
        private void btnIslemLoglari_Click(object sender, EventArgs e) { OpenForm(new IslemLoglariForm()); }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
