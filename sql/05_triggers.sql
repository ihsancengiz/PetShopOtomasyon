SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
/*
  05_triggers.sql
  Gereksinimler:
  - 3 tablo icin INSERT, UPDATE, DELETE trigger'lari: Urunler, SatisDetay, Musteriler
  - 1 tablo icin INSTEAD OF DELETE: Musteriler
  - Sonsuz dongu yok: RECURSIVE_TRIGGERS OFF + CONTEXT_INFO guard + trigger'lar sadece IslemLoglari'na yazar / stok gunceller
*/
USE PetShopDB;
GO

/* ============================================================
   URUNLER - AFTER INSERT / UPDATE / DELETE (AUDIT)
   ============================================================ */
CREATE OR ALTER TRIGGER dbo.tr_Urunler_AfterInsert
ON dbo.Urunler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN; -- 'TRGR' guard
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, YeniDeger, Aciklama)
    SELECT
        N'Urunler', N'INSERT', CAST(i.UrunID AS NVARCHAR(100)),
        CONCAT(N'UrunAdi=', i.UrunAdi, N'; Fiyat=', i.BirimFiyat, N'; Stok=', i.StokMiktari, N'; KategoriID=', i.KategoriID),
        N'Urun eklendi (trigger)'
    FROM inserted i;
END
GO

CREATE OR ALTER TRIGGER dbo.tr_Urunler_AfterUpdate
ON dbo.Urunler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN;
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, EskiDeger, YeniDeger, Aciklama)
    SELECT
        N'Urunler', N'UPDATE', CAST(i.UrunID AS NVARCHAR(100)),
        CONCAT(N'UrunAdi=', d.UrunAdi, N'; Fiyat=', d.BirimFiyat, N'; Stok=', d.StokMiktari, N'; AktifMi=', d.AktifMi),
        CONCAT(N'UrunAdi=', i.UrunAdi, N'; Fiyat=', i.BirimFiyat, N'; Stok=', i.StokMiktari, N'; AktifMi=', i.AktifMi),
        N'Urun guncellendi (trigger)'
    FROM inserted i
    JOIN deleted d ON d.UrunID = i.UrunID;
END
GO

CREATE OR ALTER TRIGGER dbo.tr_Urunler_AfterDelete
ON dbo.Urunler
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN;
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, EskiDeger, Aciklama)
    SELECT
        N'Urunler', N'DELETE', CAST(d.UrunID AS NVARCHAR(100)),
        CONCAT(N'UrunAdi=', d.UrunAdi, N'; Fiyat=', d.BirimFiyat, N'; Stok=', d.StokMiktari),
        N'Urun silindi (trigger)'
    FROM deleted d;
END
GO

/* ============================================================
   SATISDETAY - AFTER INSERT / UPDATE / DELETE
   - Stok hareketi yapar (Urunler.StokMiktari)
   - Audit log yazar
   Not: Urunler trigger'i calisacak ama o sadece IslemLoglari'na yazar -> dongu yok.
        RECURSIVE_TRIGGERS OFF oldugu icin ayni tabloya geri donus de yok.
   ============================================================ */
CREATE OR ALTER TRIGGER dbo.tr_SatisDetay_AfterInsert
ON dbo.SatisDetay
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN;

    -- Stok dus (satis yapildi)
    UPDATE u
    SET u.StokMiktari = u.StokMiktari - i.Adet
    FROM dbo.Urunler u
    JOIN inserted i ON i.UrunID = u.UrunID;

    -- Audit
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, YeniDeger, Aciklama)
    SELECT
        N'SatisDetay', N'INSERT', CAST(i.DetayID AS NVARCHAR(100)),
        CONCAT(N'SatisID=', i.SatisID, N'; UrunID=', i.UrunID, N'; Adet=', i.Adet, N'; BirimFiyat=', i.BirimFiyat),
        N'Satis detayi eklendi, stok dusuldu (trigger)'
    FROM inserted i;
END
GO

CREATE OR ALTER TRIGGER dbo.tr_SatisDetay_AfterUpdate
ON dbo.SatisDetay
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN;

    -- Stok farkini ayarla: eski adedi geri ekle, yeni adedi dus
    UPDATE u
    SET u.StokMiktari = u.StokMiktari + d.Adet - i.Adet
    FROM dbo.Urunler u
    JOIN inserted i ON i.UrunID = u.UrunID
    JOIN deleted d  ON d.DetayID = i.DetayID;

    -- Urun degisti ise (nadir ama guvenli olsun)
    -- Bu senaryoda PK ayni satirda urun degismesi: eski urune iade, yeni urunden dus
    -- (Normalde UPDATE UrunID yapmayiz ama trigger kapsamli olsun)
    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.DetayID=i.DetayID WHERE i.UrunID <> d.UrunID)
    BEGIN
        -- eski urune iade
        UPDATE u SET u.StokMiktari = u.StokMiktari + d.Adet
        FROM dbo.Urunler u
        JOIN deleted d ON d.UrunID = u.UrunID
        JOIN inserted i ON i.DetayID = d.DetayID
        WHERE i.UrunID <> d.UrunID;
        -- yeni urunden dus (yukarida ayni urun varsayimiyla dusmustuk, duzelt)
        UPDATE u SET u.StokMiktari = u.StokMiktari - i.Adet - d.Adet
        FROM dbo.Urunler u
        JOIN inserted i ON i.UrunID = u.UrunID
        JOIN deleted d ON d.DetayID = i.DetayID
        WHERE i.UrunID <> d.UrunID;
        -- Not: basit durumda (urun ayni) yukaridaki ilk UPDATE yeterli. Bu blok sadece urun degisirse calisir.
    END

    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, EskiDeger, YeniDeger, Aciklama)
    SELECT
        N'SatisDetay', N'UPDATE', CAST(i.DetayID AS NVARCHAR(100)),
        CONCAT(N'SatisID=', d.SatisID, N'; UrunID=', d.UrunID, N'; Adet=', d.Adet, N'; Fiyat=', d.BirimFiyat),
        CONCAT(N'SatisID=', i.SatisID, N'; UrunID=', i.UrunID, N'; Adet=', i.Adet, N'; Fiyat=', i.BirimFiyat),
        N'Satis detayi guncellendi, stok ayarlandi (trigger)'
    FROM inserted i
    JOIN deleted d ON d.DetayID = i.DetayID;
END
GO

CREATE OR ALTER TRIGGER dbo.tr_SatisDetay_AfterDelete
ON dbo.SatisDetay
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN;

    -- Silinen detay icin stogu geri iade et
    UPDATE u
    SET u.StokMiktari = u.StokMiktari + d.Adet
    FROM dbo.Urunler u
    JOIN deleted d ON d.UrunID = u.UrunID;

    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, EskiDeger, Aciklama)
    SELECT
        N'SatisDetay', N'DELETE', CAST(d.DetayID AS NVARCHAR(100)),
        CONCAT(N'SatisID=', d.SatisID, N'; UrunID=', d.UrunID, N'; Adet=', d.Adet, N'; Fiyat=', d.BirimFiyat),
        N'Satis detayi silindi, stok iade edildi (trigger)'
    FROM deleted d;
END
GO

/* ============================================================
   MUSTERILER - AFTER INSERT / AFTER UPDATE / INSTEAD OF DELETE
   (3 tablo I/U/D kapsaminda Musteriler secildi; DELETE = INSTEAD OF)
   ============================================================ */
CREATE OR ALTER TRIGGER dbo.tr_Musteriler_AfterInsert
ON dbo.Musteriler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN;
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, YeniDeger, Aciklama)
    SELECT
        N'Musteriler', N'INSERT', CAST(i.MusteriID AS NVARCHAR(100)),
        CONCAT(N'AdSoyad=', i.Ad, N' ', i.Soyad, N'; Telefon=', i.Telefon, N'; AktifMi=', i.AktifMi),
        N'Musteri eklendi (trigger)'
    FROM inserted i;
END
GO

CREATE OR ALTER TRIGGER dbo.tr_Musteriler_AfterUpdate
ON dbo.Musteriler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF CONTEXT_INFO() = 0x54524752 RETURN;
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, EskiDeger, YeniDeger, Aciklama)
    SELECT
        N'Musteriler', N'UPDATE', CAST(i.MusteriID AS NVARCHAR(100)),
        CONCAT(N'AdSoyad=', d.Ad, N' ', d.Soyad, N'; Telefon=', d.Telefon, N'; AktifMi=', d.AktifMi),
        CONCAT(N'AdSoyad=', i.Ad, N' ', i.Soyad, N'; Telefon=', i.Telefon, N'; AktifMi=', i.AktifMi),
        N'Musteri guncellendi (trigger)'
    FROM inserted i
    JOIN deleted d ON d.MusteriID = i.MusteriID;
END
GO

CREATE OR ALTER TRIGGER dbo.tr_Musteriler_InsteadOfDelete
ON dbo.Musteriler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    /*
      Fiziksel silme YAPILMAZ.
      Musteri kaydi "iptal/arsiv" mantigiyla pasife cekilir (soft delete).
      Islem loglanir.
      CONTEXT_INFO guard: bu trigger'in yaptigi UPDATE, AFTER UPDATE trigger'ini tetikler;
      AFTER UPDATE trigger'i CONTEXT_INFO kontroluyle loglarken cift kayit olusabilir.
      Bu yuzden burada CONTEXT_INFO ayarlayip UPDATE'i yapiyoruz, sonra logu kendimiz yaziyoruz.
    */
    DECLARE @ctx VARBINARY(128) = CONTEXT_INFO();
    DECLARE @hadCtx BIT = CASE WHEN @ctx IS NULL THEN 0 ELSE 1 END;
    SET CONTEXT_INFO 0x54524752; -- 'TRGR' = trigger-guard marker

    -- Soft delete / arsiv
    UPDATE m
    SET m.AktifMi = 0
    FROM dbo.Musteriler m
    JOIN deleted d ON d.MusteriID = m.MusteriID
    WHERE m.AktifMi = 1;

    -- Zaten pasifse de log yaz (silme denemesi kaydi)
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, EskiDeger, YeniDeger, Aciklama)
    SELECT
        N'Musteriler', N'SOFT_DELETE', CAST(d.MusteriID AS NVARCHAR(100)),
        CONCAT(N'AdSoyad=', d.Ad, N' ', d.Soyad, N'; Telefon=', d.Telefon, N'; AktifMi=', d.AktifMi),
        N'AktifMi=0 (arsiv/iptal)',
        N'Musteri fiziksel silinmedi; INSTEAD OF DELETE ile pasife cekildi ve loglandi.'
    FROM deleted d;

    -- Context'i eski haline getir
    IF @hadCtx = 1
        SET CONTEXT_INFO @ctx;
    ELSE
        SET CONTEXT_INFO 0x;
END
GO

PRINT '05_triggers.sql tamamlandi.';
PRINT ' - Urunler: AFTER INSERT/UPDATE/DELETE';
PRINT ' - SatisDetay: AFTER INSERT/UPDATE/DELETE (stok hareketi + audit)';
PRINT ' - Musteriler: AFTER INSERT/UPDATE + INSTEAD OF DELETE (soft delete + log)';
PRINT ' - Dongu onlemi: RECURSIVE_TRIGGERS OFF + CONTEXT_INFO guard (0x54524752)';
GO


