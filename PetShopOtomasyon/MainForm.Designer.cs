namespace PetShopOtomasyon
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.TableLayoutPanel();
            this.btnKategoriler = new System.Windows.Forms.Button();
            this.btnTedarikciler = new System.Windows.Forms.Button();
            this.btnUrunler = new System.Windows.Forms.Button();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnSatislar = new System.Windows.Forms.Button();
            this.btnSatisDetay = new System.Windows.Forms.Button();
            this.btnIslemLoglari = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(87)))), ((int)(((byte)(122)))));
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(984, 100);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(500, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "🐾 PetShop Satış ve Stok";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(26, 65);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(520, 20);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "MSSQL tabanlı otomasyon - Tablo yönetimi için bir butona tıklayın";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.pnlMenu.ColumnCount = 4;
            this.pnlMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlMenu.Controls.Add(this.btnKategoriler, 0, 0);
            this.pnlMenu.Controls.Add(this.btnTedarikciler, 1, 0);
            this.pnlMenu.Controls.Add(this.btnUrunler, 2, 0);
            this.pnlMenu.Controls.Add(this.btnMusteriler, 3, 0);
            this.pnlMenu.Controls.Add(this.btnSatislar, 0, 1);
            this.pnlMenu.Controls.Add(this.btnSatisDetay, 1, 1);
            this.pnlMenu.Controls.Add(this.btnIslemLoglari, 2, 1);
            this.pnlMenu.Controls.Add(this.btnCikis, 3, 1);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.Location = new System.Drawing.Point(0, 140);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(20);
            this.pnlMenu.RowCount = 2;
            this.pnlMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlMenu.Size = new System.Drawing.Size(984, 399);
            this.pnlMenu.TabIndex = 2;
            // 
            // btnKategoriler
            // 
            this.btnKategoriler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(183)))), ((int)(((byte)(77)))));
            this.btnKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnKategoriler.FlatAppearance.BorderSize = 0;
            this.btnKategoriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKategoriler.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnKategoriler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(40)))), ((int)(((byte)(20)))));
            this.btnKategoriler.Location = new System.Drawing.Point(30, 30);
            this.btnKategoriler.Margin = new System.Windows.Forms.Padding(10);
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.Size = new System.Drawing.Size(216, 159);
            this.btnKategoriler.TabIndex = 0;
            this.btnKategoriler.Text = "📁\r\nKategoriler\r\n\r\n(Kategori CRUD)";
            this.btnKategoriler.UseVisualStyleBackColor = false;
            this.btnKategoriler.Click += new System.EventHandler(this.btnKategoriler_Click);
            // 
            // btnTedarikciler
            // 
            this.btnTedarikciler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(199)))), ((int)(((byte)(132)))));
            this.btnTedarikciler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTedarikciler.FlatAppearance.BorderSize = 0;
            this.btnTedarikciler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTedarikciler.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnTedarikciler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(20)))));
            this.btnTedarikciler.Location = new System.Drawing.Point(266, 30);
            this.btnTedarikciler.Margin = new System.Windows.Forms.Padding(10);
            this.btnTedarikciler.Name = "btnTedarikciler";
            this.btnTedarikciler.Size = new System.Drawing.Size(216, 159);
            this.btnTedarikciler.TabIndex = 1;
            this.btnTedarikciler.Text = "🚚\r\nTedarikçiler\r\n\r\n(Firma CRUD)";
            this.btnTedarikciler.UseVisualStyleBackColor = false;
            this.btnTedarikciler.Click += new System.EventHandler(this.btnTedarikciler_Click);
            // 
            // btnUrunler
            // 
            this.btnUrunler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(195)))), ((int)(((byte)(247)))));
            this.btnUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUrunler.FlatAppearance.BorderSize = 0;
            this.btnUrunler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunler.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnUrunler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnUrunler.Location = new System.Drawing.Point(502, 30);
            this.btnUrunler.Margin = new System.Windows.Forms.Padding(10);
            this.btnUrunler.Name = "btnUrunler";
            this.btnUrunler.Size = new System.Drawing.Size(216, 159);
            this.btnUrunler.TabIndex = 2;
            this.btnUrunler.Text = "🦴\r\nÜrünler\r\n\r\n(Stok + Trigger)";
            this.btnUrunler.UseVisualStyleBackColor = false;
            this.btnUrunler.Click += new System.EventHandler(this.btnUrunler_Click);
            // 
            // btnMusteriler
            // 
            this.btnMusteriler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(101)))));
            this.btnMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMusteriler.FlatAppearance.BorderSize = 0;
            this.btnMusteriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriler.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnMusteriler.ForeColor = System.Drawing.Color.White;
            this.btnMusteriler.Location = new System.Drawing.Point(738, 30);
            this.btnMusteriler.Margin = new System.Windows.Forms.Padding(10);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(216, 159);
            this.btnMusteriler.TabIndex = 3;
            this.btnMusteriler.Text = "👤\r\nMüşteriler\r\n\r\n(Soft Delete + Trigger)";
            this.btnMusteriler.UseVisualStyleBackColor = false;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            // 
            // btnSatislar
            // 
            this.btnSatislar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(117)))), ((int)(((byte)(205)))));
            this.btnSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSatislar.FlatAppearance.BorderSize = 0;
            this.btnSatislar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatislar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSatislar.ForeColor = System.Drawing.Color.White;
            this.btnSatislar.Location = new System.Drawing.Point(30, 209);
            this.btnSatislar.Margin = new System.Windows.Forms.Padding(10);
            this.btnSatislar.Name = "btnSatislar";
            this.btnSatislar.Size = new System.Drawing.Size(216, 160);
            this.btnSatislar.TabIndex = 4;
            this.btnSatislar.Text = "🧾\r\nSatışlar\r\n\r\n(Satış Başlığı)";
            this.btnSatislar.UseVisualStyleBackColor = false;
            this.btnSatislar.Click += new System.EventHandler(this.btnSatislar_Click);
            // 
            // btnSatisDetay
            // 
            this.btnSatisDetay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(182)))), ((int)(((byte)(172)))));
            this.btnSatisDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSatisDetay.FlatAppearance.BorderSize = 0;
            this.btnSatisDetay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatisDetay.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSatisDetay.ForeColor = System.Drawing.Color.White;
            this.btnSatisDetay.Location = new System.Drawing.Point(266, 209);
            this.btnSatisDetay.Margin = new System.Windows.Forms.Padding(10);
            this.btnSatisDetay.Name = "btnSatisDetay";
            this.btnSatisDetay.Size = new System.Drawing.Size(216, 160);
            this.btnSatisDetay.TabIndex = 5;
            this.btnSatisDetay.Text = "🛒\r\nSatış Detay\r\n\r\n(Stok Trigger)";
            this.btnSatisDetay.UseVisualStyleBackColor = false;
            this.btnSatisDetay.Click += new System.EventHandler(this.btnSatisDetay_Click);
            // 
            // btnIslemLoglari
            // 
            this.btnIslemLoglari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.btnIslemLoglari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnIslemLoglari.FlatAppearance.BorderSize = 0;
            this.btnIslemLoglari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIslemLoglari.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnIslemLoglari.ForeColor = System.Drawing.Color.White;
            this.btnIslemLoglari.Location = new System.Drawing.Point(502, 209);
            this.btnIslemLoglari.Margin = new System.Windows.Forms.Padding(10);
            this.btnIslemLoglari.Name = "btnIslemLoglari";
            this.btnIslemLoglari.Size = new System.Drawing.Size(216, 160);
            this.btnIslemLoglari.TabIndex = 6;
            this.btnIslemLoglari.Text = "📋\r\nİşlem Logları\r\n\r\n(Audit / İzleme)";
            this.btnIslemLoglari.UseVisualStyleBackColor = false;
            this.btnIslemLoglari.Click += new System.EventHandler(this.btnIslemLoglari_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(110)))), ((int)(((byte)(122)))));
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(738, 209);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(10);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(216, 160);
            this.btnCikis.TabIndex = 7;
            this.btnCikis.Text = "🚪\r\nÇıkış\r\n\r\n(Uygulamayı Kapat)";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(225)))));
            this.lblBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(60)))), ((int)(((byte)(20)))));
            this.lblBilgi.Location = new System.Drawing.Point(0, 100);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblBilgi.Size = new System.Drawing.Size(984, 40);
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Text = "💡 Her tablo kendi formunda açılır. CRUD işlemleri Stored Procedure ile yapılır. " +
    "Trigger'lı tablolar: Ürünler, Satış Detay, Müşteriler.";
            this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum});
            this.statusStrip.Location = new System.Drawing.Point(0, 539);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(984, 22);
            this.statusStrip.TabIndex = 3;
            // 
            // lblDurum
            // 
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(42, 17);
            this.lblDurum.Text = "Hazır.";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetShop Satış ve Stok Otomasyonu";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.TableLayoutPanel pnlMenu;
        private System.Windows.Forms.Button btnKategoriler;
        private System.Windows.Forms.Button btnTedarikciler;
        private System.Windows.Forms.Button btnUrunler;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnSatislar;
        private System.Windows.Forms.Button btnSatisDetay;
        private System.Windows.Forms.Button btnIslemLoglari;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
    }
}
