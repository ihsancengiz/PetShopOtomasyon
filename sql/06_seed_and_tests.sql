SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
/*
  06_seed_and_tests.sql
  Idempotent demo veri + testler.
  - Demo veriler tekrar calistirmada cogalmaz (dogal anahtar / marker kontrolu).
  - CRUD SP'leri, trigger'lar, INSTEAD OF DELETE, indexler test edilir.
*/
USE PetShopDB;
GO
SET NOCOUNT ON;
GO

PRINT '============================================================';
PRINT 'BOLUM A: DEMO VERI (IDEMPOTENT)';
PRINT '============================================================';

-- Kategoriler
DECLARE @KatMama INT, @KatOyuncak INT, @KatAksesuar INT, @KatHigyen INT;
EXEC dbo.sp_Kategoriler_Ekle @KategoriAdi=N'Mama',      @Aciklama=N'Kedi ve kopek mamalari', @AktifMi=1, @YeniID=@KatMama OUTPUT;
EXEC dbo.sp_Kategoriler_Ekle @KategoriAdi=N'Oyuncak',   @Aciklama=N'Evcil hayvan oyuncaklari', @AktifMi=1, @YeniID=@KatOyuncak OUTPUT;
EXEC dbo.sp_Kategoriler_Ekle @KategoriAdi=N'Aksesuar',  @Aciklama=N'Tasma, kayis, tasima cantasi', @AktifMi=1, @YeniID=@KatAksesuar OUTPUT;
EXEC dbo.sp_Kategoriler_Ekle @KategoriAdi=N'Hijyen',    @Aciklama=N'Kum, sampuan, bakim urunleri', @AktifMi=1, @YeniID=@KatHigyen OUTPUT;
PRINT 'Kategoriler hazir.';

-- Tedarikciler
DECLARE @Ted1 INT, @Ted2 INT, @Ted3 INT;
EXEC dbo.sp_Tedarikciler_Ekle @FirmaAdi=N'Pati Gida A.S.',    @Yetkili=N'Ahmet Yilmaz', @Telefon=N'0212-111-0001', @Email=N'satis@patigida.com',  @Adres=N'Istanbul', @AktifMi=1, @YeniID=@Ted1 OUTPUT;
EXEC dbo.sp_Tedarikciler_Ekle @FirmaAdi=N'Mutlu Pati Ltd.',   @Yetkili=N'Ayse Demir',   @Telefon=N'0216-222-0002', @Email=N'info@mutlupati.com',  @Adres=N'Istanbul', @AktifMi=1, @YeniID=@Ted2 OUTPUT;
EXEC dbo.sp_Tedarikciler_Ekle @FirmaAdi=N'Ege Pet Dagitim',   @Yetkili=N'Mehmet Kaya',  @Telefon=N'0232-333-0003', @Email=N'satis@egepet.com',    @Adres=N'Izmir',    @AktifMi=1, @YeniID=@Ted3 OUTPUT;
PRINT 'Tedarikciler hazir.';

-- Musteriler
DECLARE @Mus1 INT, @Mus2 INT, @Mus3 INT;
EXEC dbo.sp_Musteriler_Ekle @Ad=N'Ali',   @Soyad=N'Veli',    @Telefon=N'0532-100-0001', @Email=N'ali.veli@mail.com',   @Adres=N'Kadikoy',  @AktifMi=1, @YeniID=@Mus1 OUTPUT;
EXEC dbo.sp_Musteriler_Ekle @Ad=N'Ayse',  @Soyad=N'Kara',    @Telefon=N'0533-200-0002', @Email=N'ayse.kara@mail.com',  @Adres=N'Besiktas', @AktifMi=1, @YeniID=@Mus2 OUTPUT;
EXEC dbo.sp_Musteriler_Ekle @Ad=N'Can',   @Soyad=N'Ozturk',  @Telefon=N'0534-300-0003', @Email=N'can.ozturk@mail.com', @Adres=N'Ankara',   @AktifMi=1, @YeniID=@Mus3 OUTPUT;
PRINT 'Musteriler hazir.';

-- Urunler
DECLARE @U1 INT, @U2 INT, @U3 INT, @U4 INT, @U5 INT;
EXEC dbo.sp_Urunler_Ekle @UrunAdi=N'Yetişkin Kedi Mamasi 2kg', @KategoriID=@KatMama,    @TedarikciID=@Ted1, @BirimFiyat=450.00, @StokMiktari=100, @KritikStok=10, @AktifMi=1, @YeniID=@U1 OUTPUT;
EXEC dbo.sp_Urunler_Ekle @UrunAdi=N'Kopek Mamasi 3kg',         @KategoriID=@KatMama,    @TedarikciID=@Ted1, @BirimFiyat=550.00, @StokMiktari=80,  @KritikStok=10, @AktifMi=1, @YeniID=@U2 OUTPUT;
EXEC dbo.sp_Urunler_Ekle @UrunAdi=N'Kedi Oyuncak Topu',       @KategoriID=@KatOyuncak, @TedarikciID=@Ted2, @BirimFiyat=75.00,  @StokMiktari=200, @KritikStok=20, @AktifMi=1, @YeniID=@U3 OUTPUT;
EXEC dbo.sp_Urunler_Ekle @UrunAdi=N'Ayarlanabilir Tasma',     @KategoriID=@KatAksesuar,@TedarikciID=@Ted2, @BirimFiyat=120.00, @StokMiktari=60,  @KritikStok=5,  @AktifMi=1, @YeniID=@U4 OUTPUT;
EXEC dbo.sp_Urunler_Ekle @UrunAdi=N'Kedi Kumu 10L',           @KategoriID=@KatHigyen,  @TedarikciID=@Ted3, @BirimFiyat=220.00, @StokMiktari=150, @KritikStok=15, @AktifMi=1, @YeniID=@U5 OUTPUT;
PRINT 'Urunler hazir.';

-- Satis + SatisDetay (idempotent: marker aciklama)
DECLARE @Satis1 INT, @Satis2 INT;
DECLARE @Detay1 INT, @Detay2 INT, @Detay3 INT;

SELECT @Satis1 = SatisID FROM dbo.Satislar WHERE Aciklama = N'DEMO_SATIS_1';
IF @Satis1 IS NULL
BEGIN
    EXEC dbo.sp_Satislar_Ekle @MusteriID=@Mus1, @OdemeTipi=N'KrediKarti', @Aciklama=N'DEMO_SATIS_1', @Durum=N'Tamamlandi', @YeniID=@Satis1 OUTPUT;
    EXEC dbo.sp_SatisDetay_Ekle @SatisID=@Satis1, @UrunID=@U1, @Adet=2, @BirimFiyat=NULL, @YeniID=@Detay1 OUTPUT;
    EXEC dbo.sp_SatisDetay_Ekle @SatisID=@Satis1, @UrunID=@U3, @Adet=3, @BirimFiyat=NULL, @YeniID=@Detay2 OUTPUT;
    PRINT 'DEMO_SATIS_1 olusturuldu.';
END
ELSE
BEGIN
    PRINT 'DEMO_SATIS_1 zaten mevcut, atlandi (idempotent).';
END

SELECT @Satis2 = SatisID FROM dbo.Satislar WHERE Aciklama = N'DEMO_SATIS_2';
IF @Satis2 IS NULL
BEGIN
    EXEC dbo.sp_Satislar_Ekle @MusteriID=@Mus2, @OdemeTipi=N'Nakit', @Aciklama=N'DEMO_SATIS_2', @Durum=N'Tamamlandi', @YeniID=@Satis2 OUTPUT;
    EXEC dbo.sp_SatisDetay_Ekle @SatisID=@Satis2, @UrunID=@U5, @Adet=1, @BirimFiyat=NULL, @YeniID=@Detay3 OUTPUT;
    PRINT 'DEMO_SATIS_2 olusturuldu.';
END
ELSE
BEGIN
    PRINT 'DEMO_SATIS_2 zaten mevcut, atlandi (idempotent).';
END
GO

PRINT '';
PRINT '============================================================';
PRINT 'BOLUM B: CRUD SP TESTLERI';
PRINT '============================================================';

-- KATEGORI CRUD
PRINT '--- Kategoriler CRUD ---';
DECLARE @YeniKat INT;
EXEC dbo.sp_Kategoriler_Ekle @KategoriAdi=N'TestKategori', @Aciklama=N'Test', @AktifMi=1, @YeniID=@YeniKat OUTPUT;
PRINT CONCAT('Eklendi KategoriID=', @YeniKat);
EXEC dbo.sp_Kategoriler_Guncelle @KategoriID=@YeniKat, @KategoriAdi=N'TestKategoriGuncel', @Aciklama=N'Guncellendi', @AktifMi=1;
PRINT 'Guncellendi.';
EXEC dbo.sp_Kategoriler_Getir @KategoriID=@YeniKat;
EXEC dbo.sp_Kategoriler_Sil @KategoriID=@YeniKat;
PRINT 'Silindi (CRUD tamam).';

-- TEDARIKCI CRUD
PRINT '--- Tedarikciler CRUD ---';
DECLARE @YeniTed INT;
EXEC dbo.sp_Tedarikciler_Ekle @FirmaAdi=N'Test Tedarikci', @Yetkili=N'Test', @Telefon=N'000', @Email=N't@t.com', @Adres=N'Test', @AktifMi=1, @YeniID=@YeniTed OUTPUT;
EXEC dbo.sp_Tedarikciler_Guncelle @TedarikciID=@YeniTed, @FirmaAdi=N'Test Tedarikci G', @Yetkili=N'T2', @Telefon=N'111', @Email=N't2@t.com', @Adres=N'Adres2', @AktifMi=1;
EXEC dbo.sp_Tedarikciler_Getir @TedarikciID=@YeniTed;
EXEC dbo.sp_Tedarikciler_Sil @TedarikciID=@YeniTed;
PRINT 'Tedarikci CRUD tamam.';

-- MUSTERI CRUD (silme INSTEAD OF ile soft delete olacak)
PRINT '--- Musteriler CRUD ---';
DECLARE @YeniMus INT;
EXEC dbo.sp_Musteriler_Ekle @Ad=N'Test', @Soyad=N'Kullanici', @Telefon=N'0599-999-9999', @Email=N'test@k.com', @Adres=N'Test', @AktifMi=1, @YeniID=@YeniMus OUTPUT;
EXEC dbo.sp_Musteriler_Guncelle @MusteriID=@YeniMus, @Ad=N'Test2', @Soyad=N'Kullanici2', @Telefon=N'0599-999-9999', @Email=N't2@k.com', @Adres=N'Adr2', @AktifMi=1;
EXEC dbo.sp_Musteriler_Getir @MusteriID=@YeniMus;
PRINT 'Musteri silme (INSTEAD OF DELETE bekleniyor)...';
EXEC dbo.sp_Musteriler_Sil @MusteriID=@YeniMus;
PRINT 'Musteri silme SP calisti. Kayit fiziksel olarak duruyor mu? (AktifMi=0 olmali):';
SELECT MusteriID, Ad, Soyad, Telefon, AktifMi FROM dbo.Musteriler WHERE MusteriID=@YeniMus;

-- URUN CRUD
PRINT '--- Urunler CRUD ---';
DECLARE @KatRef INT = (SELECT TOP 1 KategoriID FROM dbo.Kategoriler WHERE KategoriAdi=N'Mama');
DECLARE @TedRef INT = (SELECT TOP 1 TedarikciID FROM dbo.Tedarikciler WHERE FirmaAdi=N'Pati Gida A.S.');
DECLARE @YeniUrun INT;
EXEC dbo.sp_Urunler_Ekle @UrunAdi=N'Test Urun', @KategoriID=@KatRef, @TedarikciID=@TedRef, @BirimFiyat=10.00, @StokMiktari=5, @KritikStok=1, @AktifMi=1, @YeniID=@YeniUrun OUTPUT;
EXEC dbo.sp_Urunler_Guncelle @UrunID=@YeniUrun, @UrunAdi=N'Test Urun G', @KategoriID=@KatRef, @TedarikciID=@TedRef, @BirimFiyat=20.00, @StokMiktari=8, @KritikStok=2, @AktifMi=1;
EXEC dbo.sp_Urunler_Getir @UrunID=@YeniUrun;
EXEC dbo.sp_Urunler_Sil @UrunID=@YeniUrun;
PRINT 'Urun CRUD tamam.';

-- SATIS + SATIS DETAY CRUD (stok etkisi trigger ile)
PRINT '--- Satislar & SatisDetay CRUD (trigger stok testi) ---';
DECLARE @MusRef INT = (SELECT TOP 1 MusteriID FROM dbo.Musteriler WHERE Telefon=N'0532-100-0001');
DECLARE @UrunRef INT = (SELECT TOP 1 UrunID FROM dbo.Urunler WHERE UrunAdi=N'Kedi Oyuncak Topu');
DECLARE @StokOnce INT = (SELECT StokMiktari FROM dbo.Urunler WHERE UrunID=@UrunRef);
DECLARE @SatisTest INT, @DetayTest INT;
PRINT CONCAT('Stok once: ', @StokOnce);

EXEC dbo.sp_Satislar_Ekle @MusteriID=@MusRef, @OdemeTipi=N'Nakit', @Aciklama=N'TEST_SATIS_CRUD', @Durum=N'Tamamlandi', @YeniID=@SatisTest OUTPUT;
EXEC dbo.sp_SatisDetay_Ekle @SatisID=@SatisTest, @UrunID=@UrunRef, @Adet=5, @BirimFiyat=NULL, @YeniID=@DetayTest OUTPUT;

DECLARE @StokSonraEkle INT = (SELECT StokMiktari FROM dbo.Urunler WHERE UrunID=@UrunRef);
PRINT CONCAT('Stok detay eklenince (5 dusmeli): ', @StokSonraEkle);

EXEC dbo.sp_SatisDetay_Guncelle @DetayID=@DetayTest, @Adet=2, @BirimFiyat=75.00;
DECLARE @StokSonraGuncelle INT = (SELECT StokMiktari FROM dbo.Urunler WHERE UrunID=@UrunRef);
PRINT CONCAT('Stok detay guncellenince adet=2 (3 geri gelmeli): ', @StokSonraGuncelle);

EXEC dbo.sp_SatisDetay_Getir @DetayID=@DetayTest;
EXEC dbo.sp_Satislar_Getir @SatisID=@SatisTest;

EXEC dbo.sp_SatisDetay_Sil @DetayID=@DetayTest;
DECLARE @StokSonraSil INT = (SELECT StokMiktari FROM dbo.Urunler WHERE UrunID=@UrunRef);
PRINT CONCAT('Stok detay silinince (2 iade, basa donmeli): ', @StokSonraSil);

EXEC dbo.sp_Satislar_Sil @SatisID=@SatisTest;
PRINT 'Satislar/SatisDetay CRUD tamam.';

-- ISLEMLOGLARI CRUD
PRINT '--- IslemLoglari CRUD ---';
DECLARE @YeniLog INT;
EXEC dbo.sp_IslemLoglari_Ekle @TabloAdi=N'ManuelTest', @IslemTipi=N'INSERT', @KayitPK=N'0', @EskiDeger=NULL, @YeniDeger=N'test', @Aciklama=N'Manuel test logu', @YeniID=@YeniLog OUTPUT;
EXEC dbo.sp_IslemLoglari_Guncelle @LogID=@YeniLog, @Aciklama=N'Manuel test logu (guncellendi)';
EXEC dbo.sp_IslemLoglari_Getir @LogID=@YeniLog;
EXEC dbo.sp_IslemLoglari_Sil @LogID=@YeniLog;
PRINT 'IslemLoglari CRUD tamam.';
GO

PRINT '';
PRINT '============================================================';
PRINT 'BOLUM C: LISTELEME (SP) ORNEKLERI';
PRINT '============================================================';
EXEC dbo.sp_Kategoriler_Listele;
EXEC dbo.sp_Tedarikciler_Listele;
EXEC dbo.sp_Musteriler_Listele;
EXEC dbo.sp_Urunler_Listele;
EXEC dbo.sp_Satislar_Listele;
EXEC dbo.sp_SatisDetay_Listele;
GO

PRINT '';
PRINT '============================================================';
PRINT 'BOLUM D: INSTEAD OF DELETE KANITI (Musteriler)';
PRINT '============================================================';
-- Musteri silme denemesi: kayit fiziksel olarak silinmemeli, AktifMi=0 olmali ve log dusmeli
DECLARE @MusSil INT = (SELECT TOP 1 MusteriID FROM dbo.Musteriler WHERE Telefon=N'0534-300-0003');
PRINT CONCAT('Silinecek (soft delete) MusteriID=', @MusSil);
DELETE FROM dbo.Musteriler WHERE MusteriID = @MusSil; -- dogrudan DELETE komutu; trigger devreye girecek
SELECT MusteriID, Ad, Soyad, Telefon, AktifMi AS 'AktifMi(0 beklenir)' FROM dbo.Musteriler WHERE MusteriID=@MusSil;
SELECT TOP 5 LogID, TabloAdi, IslemTipi, KayitPK, EskiDeger, YeniDeger, Aciklama, IslemTarihi
FROM dbo.IslemLoglari WHERE TabloAdi=N'Musteriler' AND KayitPK=CAST(@MusSil AS NVARCHAR(100))
ORDER BY LogID DESC;
GO

PRINT '';
PRINT '============================================================';
PRINT 'BOLUM E: TRIGGER LOG KANITI (Urunler, SatisDetay, Musteriler)';
PRINT '============================================================';
SELECT TOP 30 LogID, TabloAdi, IslemTipi, KayitPK, LEFT(ISNULL(EskiDeger,''),80) AS EskiDeger, LEFT(ISNULL(YeniDeger,''),80) AS YeniDeger, Aciklama
FROM dbo.IslemLoglari
ORDER BY LogID DESC;
GO

PRINT '';
PRINT '============================================================';
PRINT 'BOLUM F: INDEX KANITI (PK disi arama indexleri)';
PRINT '============================================================';
SELECT t.name AS TabloAdi, i.name AS IndexAdi, i.type_desc, i.is_unique,
       STUFF((SELECT ', ' + c.name
              FROM sys.index_columns ic
              JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
              WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 0
              ORDER BY ic.key_ordinal
              FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'),1,2,'') AS KeyColumns
FROM sys.indexes i
JOIN sys.tables t ON t.object_id = i.object_id
WHERE t.name IN (N'Urunler', N'Musteriler', N'Satislar')
  AND i.name IS NOT NULL
  AND i.is_primary_key = 0
ORDER BY t.name, i.name;
GO

PRINT '';
PRINT '============================================================';
PRINT 'BOLUM G: OZET SAYIMLAR';
PRINT '============================================================';
SELECT 'Kategoriler' AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Kategoriler
UNION ALL SELECT 'Tedarikciler', COUNT(*) FROM dbo.Tedarikciler
UNION ALL SELECT 'Musteriler',   COUNT(*) FROM dbo.Musteriler
UNION ALL SELECT 'Urunler',      COUNT(*) FROM dbo.Urunler
UNION ALL SELECT 'Satislar',     COUNT(*) FROM dbo.Satislar
UNION ALL SELECT 'SatisDetay',   COUNT(*) FROM dbo.SatisDetay
UNION ALL SELECT 'IslemLoglari', COUNT(*) FROM dbo.IslemLoglari;
GO

PRINT '06_seed_and_tests.sql tamamlandi.';
GO

