SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
/*
  03_indexes.sql
  Secilen 3 tablo (Urunler, Musteriler, Satislar) icin PK disi arama indexleri.
  Idempotent: IF NOT EXISTS.
*/
USE PetShopDB;
GO

/* Urunler - urun adi ile arama */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Urunler_UrunAdi' AND object_id = OBJECT_ID(N'dbo.Urunler'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi ON dbo.Urunler(UrunAdi);
    PRINT 'Index olusturuldu: IX_Urunler_UrunAdi';
END
ELSE PRINT 'Index zaten mevcut: IX_Urunler_UrunAdi';
GO

/* Urunler - kategori/tedarikci filtresi (arama) */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Urunler_KategoriID_TedarikciID' AND object_id = OBJECT_ID(N'dbo.Urunler'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID_TedarikciID ON dbo.Urunler(KategoriID, TedarikciID) INCLUDE (UrunAdi, BirimFiyat, StokMiktari);
    PRINT 'Index olusturuldu: IX_Urunler_KategoriID_TedarikciID';
END
ELSE PRINT 'Index zaten mevcut: IX_Urunler_KategoriID_TedarikciID';
GO

/* Musteriler - telefon ile arama (UNIQUE zaten index getirir ama arama amacli acikca isimlendiriyoruz; UNIQUE constraint var, ayrica ad-soyad indexi ekliyoruz) */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Musteriler_AdSoyad' AND object_id = OBJECT_ID(N'dbo.Musteriler'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Musteriler_AdSoyad ON dbo.Musteriler(Soyad, Ad) INCLUDE (Telefon, Email, AktifMi);
    PRINT 'Index olusturuldu: IX_Musteriler_AdSoyad';
END
ELSE PRINT 'Index zaten mevcut: IX_Musteriler_AdSoyad';
GO

/* Musteriler - email arama */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Musteriler_Email' AND object_id = OBJECT_ID(N'dbo.Musteriler'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Musteriler_Email ON dbo.Musteriler(Email) WHERE Email IS NOT NULL;
    PRINT 'Index olusturuldu: IX_Musteriler_Email';
END
ELSE PRINT 'Index zaten mevcut: IX_Musteriler_Email';
GO

/* Satislar - tarih + musteri aramasi */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Satislar_TarihMusteri' AND object_id = OBJECT_ID(N'dbo.Satislar'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Satislar_TarihMusteri ON dbo.Satislar(SatisTarihi DESC, MusteriID) INCLUDE (ToplamTutar, Durum, OdemeTipi);
    PRINT 'Index olusturuldu: IX_Satislar_TarihMusteri';
END
ELSE PRINT 'Index zaten mevcut: IX_Satislar_TarihMusteri';
GO

/* Satislar - durum aramasi */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Satislar_Durum' AND object_id = OBJECT_ID(N'dbo.Satislar'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Satislar_Durum ON dbo.Satislar(Durum) INCLUDE (SatisTarihi, MusteriID, ToplamTutar);
    PRINT 'Index olusturuldu: IX_Satislar_Durum';
END
ELSE PRINT 'Index zaten mevcut: IX_Satislar_Durum';
GO

PRINT '03_indexes.sql tamamlandi. (Urunler, Musteriler, Satislar tablolari icin PK disi indexler)';
GO

