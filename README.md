# PetShop Satış ve Stok Otomasyonu (MSSQL + WinForms)

Bu dizin iki parçadan oluşur:
1. **MSSQL veritabanı** (`sql/`) — Petshop satış/stok temalı, 3NF, SP/Trigger/Index/Test (tamamlandı).
2. **.NET Framework WinForms uygulaması** (`PetShopOtomasyon/`) — MSSQL `PetShopDB` veritabanına bağlı masaüstü arayüz.

---

## Bölüm A — Veritabanı (Tamamlandı)
- Veritabanı: `PetShopDB` (7 tablo, 3NF)
- Tablolar: `Kategoriler`, `Tedarikciler`, `Urunler`, `Musteriler`, `Satislar`, `SatisDetay`, `IslemLoglari`
- Tüm tablolar için CRUD Stored Procedure'leri mevcut.
- 3 tablo trigger'lı: `Urunler`, `SatisDetay`, `Musteriler` (I/U/D). `Musteriler`'de INSTEAD OF DELETE (soft delete + log).
- 3 tablo PK dışı index: `Urunler`, `Musteriler`, `Satislar`.
- Betikler idempotent; test çıktısı: `sql/test_output.txt`.

---

## Bölüm B — WinForms Uygulaması (Tamamlandı)

### Gereksinim Karşılama Planı
- [x] B0. README planı oluşturuldu/güncellendi (bu dosya).
- [x] B1. .NET Framework WinForms proje iskeleti oluşturuldu (`PetShopOtomasyon.sln`, `PetShopOtomasyon.csproj`, `App.config`, `Program.cs`).
- [x] B2. `App.config` içine bağlantı dizesi eklendi (`PetShopDb` -> `PetShopDB`, Windows Auth, TrustServerCertificate). Tüm DB erişimi parametreli.
- [x] B3. Ortak DB yardımcı sınıfı (`Db.cs`) oluşturuldu: parametreli SP çağrıları (`ExecuteTable/ExecuteNonQuery`), kullanıcı dostu hata mesajları (FK/unique/RAISERROR ayrımı).
- [x] B4. Ana ekran (`MainForm`) tasarlandı: Petshop teması + veritabanındaki **her tablo için 1 Button** (7 buton). Her buton ilgili tablo formunu açar.
- [x] B5. Tablolar için formlar (her birinde DataGridView, Label, TextBox'lar ve CRUD için ayrı butonlar; CRUD işlemleri SP ile):
  - [x] `KategorilerForm` (`sp_Kategoriler_Ekle/Guncelle/Sil/Listele/Getir`)
  - [x] `TedarikcilerForm` (`sp_Tedarikciler_*`)
  - [x] `UrunlerForm` (`sp_Urunler_*`) + **trigger tablosu ekstra bileşen/butonlar**
  - [x] `MusterilerForm` (`sp_Musteriler_*`) + **trigger tablosu ekstra bileşen/butonlar + INSTEAD OF DELETE bilgisi**
  - [x] `SatislarForm` (`sp_Satislar_*`)
  - [x] `SatisDetayForm` (`sp_SatisDetay_*`) + **trigger tablosu ekstra bileşen/butonlar (stok etkisi gösterimi)**
  - [x] `IslemLoglariForm` (`sp_IslemLoglari_*`)
- [x] B6. Trigger uygulanan 3 formda ekstra işlemler:
  - [x] `UrunlerForm`: Kritik stok filtreleme, ada göre arama (ürün adı arama), ürün trigger loglarını gösterme.
  - [x] `SatisDetayForm`: Seçili satışın detaylarını getir, ürün stok durumunu görüntüleme, satır toplamını gösterme, SatisDetay trigger loglarını gösterme.
  - [x] `MusterilerForm`: Ad-soyad/telefona göre arama, aktif/pasif filtre, soft-delete (INSTEAD OF DELETE) bilgilendirmesi ve müşteri loglarını gösterme.
- [x] B7. Tema/ikonlar: petshop renk paleti (turkuaz/turuncu/yeşil), butonlara emoji ikonlar, başlık şeritleri, durum etiketi ve bilgilendirme mesajları.
- [x] B8. Derleme (MSBuild) başarılı.
- [x] B9. README son durum + kullanım notları güncellendi.

### Tasarım Notları
- Hedef: .NET Framework 4.8, Windows Forms.
- Bağlantı dizesi: `App.config` (`connectionStrings`, adı: `PetShopDb`).
- Veri erişimi: `System.Data.SqlClient`, parametreli `SqlCommand` (Stored Procedure). SQL metni birleştirme yok.
- Kullanıcı dostu mesajlar: `MessageBox` ile başarı/hata/bilgi; beklenen hatalar (FK, stok yetersiz vb.) anlaşılır gösterilir.
- Tema: turuncu/yeşil/mor petshop paleti, büyük ikonlu butonlar, DataGridView satır seçimiyle form doldurma.

### Çalıştırma (WinForms)
1. `PetShopOtomasyon.sln` dosyasını Visual Studio ile açın.
2. Gerekirse `App.config` içindeki `Data Source=.` değerini kendi SQL Server sunucunuza göre değiştirin.
3. Önce `sql/` betiklerini sırayla çalıştırıp `PetShopDB`yi hazırlayın.
4. Visual Studio'da `Start` (F5) ile çalıştırın.

## Dosyalar
- `README.md`
- `sql/01_create_database.sql` ... `sql/06_seed_and_tests.sql`
- `sql/test_output.txt` (DB test çıktısı)
- `PetShopOtomasyon.sln`
- `PetShopOtomasyon/` (WinForms projesi: `App.config`, `Db.cs`, `MainForm`, 7 tablo formu)

## Test Sonuçları

### Veritabanı (çalıştırıldı)
- Tüm SQL betikleri `sqlcmd -S . -E -C -b` ile başarıyla çalıştırıldı.
- CRUD SP testleri (7 tablo) ✅
- SatisDetay trigger stok testi: `200 -> 195 -> 198 -> 200` ✅
- Musteriler INSTEAD OF DELETE testi: kayıt fiziksel silinmedi, `AktifMi=0` oldu, `IslemLoglari`na `SOFT_DELETE` yazıldı ✅
- Index/trigger/log kanıtları `sql/test_output.txt` içinde ✅

### WinForms (derleme)
- Derleme: **Başarılı** (`MSBuild PetShopOtomasyon.sln /t:Restore,Build /p:Configuration=Debug` -> 0 hata, 0 uyarı).
- Çalıştırma: Visual Studio ile açılıp F5 ile çalıştırılabilir (ön koşul: `PetShopDB` hazır).

## Kısa Kullanım Notları
- Ana ekrandaki 7 buton ilgili tablonun formunu açar.
- Her formda CRUD ayrı butonlardır ve SP üzerinden çalışır (`sp_<Tablo>_Ekle/Guncelle/Sil/Listele/Getir`).
- `Musteriler` formunda "Sil" fiziksel silme yapmaz; INSTEAD OF DELETE trigger'ı kaydı pasife çeker (soft delete) ve loglar.
- `Urunler` ve `SatisDetay` formlarındaki ekstra butonlar trigger etkisini/loglarını görmeyi sağlar.
- Bağlantı dizesi `PetShopOtomasyon/App.config` içindedir.
