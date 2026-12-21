SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
/*
  04_stored_procedures.sql
  Tum tablolar icin CRUD Stored Procedure'leri.
  Idempotent: CREATE OR ALTER kullanilir (SQL Server 2016+).
*/
USE PetShopDB;
GO

/* ============================================================
   KATEGORILER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Ekle
    @KategoriAdi NVARCHAR(100),
    @Aciklama    NVARCHAR(300) = NULL,
    @AktifMi     BIT = 1,
    @YeniID      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriAdi = @KategoriAdi)
    BEGIN
        SELECT @YeniID = KategoriID FROM dbo.Kategoriler WHERE KategoriAdi = @KategoriAdi;
        -- idempotent: mevcutsa guncelle
        UPDATE dbo.Kategoriler SET Aciklama = @Aciklama, AktifMi = @AktifMi WHERE KategoriID = @YeniID;
        RETURN;
    END
    INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama, AktifMi)
    VALUES (@KategoriAdi, @Aciklama, @AktifMi);
    SET @YeniID = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Guncelle
    @KategoriID  INT,
    @KategoriAdi NVARCHAR(100),
    @Aciklama    NVARCHAR(300) = NULL,
    @AktifMi     BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
    BEGIN
        RAISERROR('Kategori bulunamadi.', 16, 1);
        RETURN;
    END
    UPDATE dbo.Kategoriler
    SET KategoriAdi = @KategoriAdi, Aciklama = @Aciklama, AktifMi = @AktifMi
    WHERE KategoriID = @KategoriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Sil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
    BEGIN
        RAISERROR('Kategori bulunamadi.', 16, 1);
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE KategoriID = @KategoriID)
    BEGIN
        RAISERROR('Kategoriye bagli urunler var, silinemez.', 16, 1);
        RETURN;
    END
    DELETE FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KategoriID, KategoriAdi, Aciklama, AktifMi, OlusturmaTarihi
    FROM dbo.Kategoriler ORDER BY KategoriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Getir
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KategoriID, KategoriAdi, Aciklama, AktifMi, OlusturmaTarihi
    FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;
END
GO

/* ============================================================
   TEDARIKCILER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Ekle
    @FirmaAdi  NVARCHAR(150),
    @Yetkili   NVARCHAR(100) = NULL,
    @Telefon   NVARCHAR(20) = NULL,
    @Email     NVARCHAR(150) = NULL,
    @Adres     NVARCHAR(300) = NULL,
    @AktifMi   BIT = 1,
    @YeniID    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE FirmaAdi = @FirmaAdi)
    BEGIN
        SELECT @YeniID = TedarikciID FROM dbo.Tedarikciler WHERE FirmaAdi = @FirmaAdi;
        UPDATE dbo.Tedarikciler
        SET Yetkili=@Yetkili, Telefon=@Telefon, Email=@Email, Adres=@Adres, AktifMi=@AktifMi
        WHERE TedarikciID = @YeniID;
        RETURN;
    END
    INSERT INTO dbo.Tedarikciler (FirmaAdi, Yetkili, Telefon, Email, Adres, AktifMi)
    VALUES (@FirmaAdi, @Yetkili, @Telefon, @Email, @Adres, @AktifMi);
    SET @YeniID = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Guncelle
    @TedarikciID INT,
    @FirmaAdi    NVARCHAR(150),
    @Yetkili     NVARCHAR(100) = NULL,
    @Telefon     NVARCHAR(20) = NULL,
    @Email       NVARCHAR(150) = NULL,
    @Adres       NVARCHAR(300) = NULL,
    @AktifMi     BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
    BEGIN RAISERROR('Tedarikci bulunamadi.',16,1); RETURN; END
    UPDATE dbo.Tedarikciler
    SET FirmaAdi=@FirmaAdi, Yetkili=@Yetkili, Telefon=@Telefon, Email=@Email, Adres=@Adres, AktifMi=@AktifMi
    WHERE TedarikciID = @TedarikciID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Sil
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
    BEGIN RAISERROR('Tedarikci bulunamadi.',16,1); RETURN; END
    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE TedarikciID = @TedarikciID)
    BEGIN RAISERROR('Tedarikciye bagli urunler var, silinemez.',16,1); RETURN; END
    DELETE FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Tedarikciler ORDER BY TedarikciID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Getir
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID;
END
GO

/* ============================================================
   MUSTERILER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Ekle
    @Ad      NVARCHAR(50),
    @Soyad   NVARCHAR(50),
    @Telefon NVARCHAR(20),
    @Email   NVARCHAR(150) = NULL,
    @Adres   NVARCHAR(300) = NULL,
    @AktifMi BIT = 1,
    @YeniID  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Telefon = @Telefon)
    BEGIN
        SELECT @YeniID = MusteriID FROM dbo.Musteriler WHERE Telefon = @Telefon;
        UPDATE dbo.Musteriler SET Ad=@Ad, Soyad=@Soyad, Email=@Email, Adres=@Adres, AktifMi=@AktifMi
        WHERE MusteriID = @YeniID;
        RETURN;
    END
    INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Email, Adres, AktifMi)
    VALUES (@Ad, @Soyad, @Telefon, @Email, @Adres, @AktifMi);
    SET @YeniID = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Guncelle
    @MusteriID INT,
    @Ad        NVARCHAR(50),
    @Soyad     NVARCHAR(50),
    @Telefon   NVARCHAR(20),
    @Email     NVARCHAR(150) = NULL,
    @Adres     NVARCHAR(300) = NULL,
    @AktifMi   BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID)
    BEGIN RAISERROR('Musteri bulunamadi.',16,1); RETURN; END
    UPDATE dbo.Musteriler
    SET Ad=@Ad, Soyad=@Soyad, Telefon=@Telefon, Email=@Email, Adres=@Adres, AktifMi=@AktifMi
    WHERE MusteriID = @MusteriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Sil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    -- Fiziksel DELETE yerine; INSTEAD OF DELETE trigger devreye girip soft-delete yapacak.
    -- Bu sayede "silme" islemi SP uzerinden cagrilabilir ve trigger ile yonetilir.
    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID)
    BEGIN RAISERROR('Musteri bulunamadi.',16,1); RETURN; END
    DELETE FROM dbo.Musteriler WHERE MusteriID = @MusteriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriID, Ad, Soyad, Ad + ' ' + Soyad AS AdSoyad, Telefon, Email, Adres, AktifMi, OlusturmaTarihi
    FROM dbo.Musteriler ORDER BY MusteriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Getir
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Musteriler WHERE MusteriID = @MusteriID;
END
GO

/* ============================================================
   URUNLER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Ekle
    @UrunAdi     NVARCHAR(150),
    @KategoriID  INT,
    @TedarikciID INT,
    @BirimFiyat  DECIMAL(12,2),
    @StokMiktari INT = 0,
    @KritikStok  INT = 5,
    @AktifMi     BIT = 1,
    @YeniID      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID=@KategoriID)
    BEGIN RAISERROR('Kategori bulunamadi.',16,1); RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID=@TedarikciID)
    BEGIN RAISERROR('Tedarikci bulunamadi.',16,1); RETURN; END

    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunAdi = @UrunAdi)
    BEGIN
        SELECT @YeniID = UrunID FROM dbo.Urunler WHERE UrunAdi = @UrunAdi;
        UPDATE dbo.Urunler
        SET KategoriID=@KategoriID, TedarikciID=@TedarikciID, BirimFiyat=@BirimFiyat,
            StokMiktari=@StokMiktari, KritikStok=@KritikStok, AktifMi=@AktifMi
        WHERE UrunID = @YeniID;
        RETURN;
    END

    INSERT INTO dbo.Urunler (UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari, KritikStok, AktifMi)
    VALUES (@UrunAdi, @KategoriID, @TedarikciID, @BirimFiyat, @StokMiktari, @KritikStok, @AktifMi);
    SET @YeniID = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Guncelle
    @UrunID      INT,
    @UrunAdi     NVARCHAR(150),
    @KategoriID  INT,
    @TedarikciID INT,
    @BirimFiyat  DECIMAL(12,2),
    @StokMiktari INT,
    @KritikStok  INT,
    @AktifMi     BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
    BEGIN RAISERROR('Urun bulunamadi.',16,1); RETURN; END
    UPDATE dbo.Urunler
    SET UrunAdi=@UrunAdi, KategoriID=@KategoriID, TedarikciID=@TedarikciID,
        BirimFiyat=@BirimFiyat, StokMiktari=@StokMiktari, KritikStok=@KritikStok, AktifMi=@AktifMi
    WHERE UrunID = @UrunID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Sil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
    BEGIN RAISERROR('Urun bulunamadi.',16,1); RETURN; END
    IF EXISTS (SELECT 1 FROM dbo.SatisDetay WHERE UrunID = @UrunID)
    BEGIN RAISERROR('Urunun satis kayitlari var, silinemez.',16,1); RETURN; END
    DELETE FROM dbo.Urunler WHERE UrunID = @UrunID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunID, u.UrunAdi, u.KategoriID, k.KategoriAdi, u.TedarikciID, t.FirmaAdi AS Tedarikci,
           u.BirimFiyat, u.StokMiktari, u.KritikStok, u.AktifMi, u.OlusturmaTarihi
    FROM dbo.Urunler u
    JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    ORDER BY u.UrunID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Getir
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.*, k.KategoriAdi, t.FirmaAdi AS Tedarikci
    FROM dbo.Urunler u
    JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE u.UrunID = @UrunID;
END
GO

/* ============================================================
   SATISLAR
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Ekle
    @MusteriID   INT,
    @OdemeTipi   NVARCHAR(30) = N'Nakit',
    @Aciklama    NVARCHAR(300) = NULL,
    @Durum       NVARCHAR(20) = N'Tamamlandi',
    @YeniID      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID=@MusteriID AND AktifMi=1)
    BEGIN RAISERROR('Aktif musteri bulunamadi.',16,1); RETURN; END

    INSERT INTO dbo.Satislar (MusteriID, SatisTarihi, ToplamTutar, OdemeTipi, Durum, Aciklama)
    VALUES (@MusteriID, SYSDATETIME(), 0, @OdemeTipi, @Durum, @Aciklama);
    SET @YeniID = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Guncelle
    @SatisID    INT,
    @MusteriID  INT,
    @OdemeTipi  NVARCHAR(30),
    @Durum      NVARCHAR(20),
    @Aciklama   NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
    BEGIN RAISERROR('Satis bulunamadi.',16,1); RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID=@MusteriID)
    BEGIN RAISERROR('Musteri bulunamadi.',16,1); RETURN; END

    UPDATE dbo.Satislar
    SET MusteriID=@MusteriID, OdemeTipi=@OdemeTipi, Durum=@Durum, Aciklama=@Aciklama
    WHERE SatisID = @SatisID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Sil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
    BEGIN RAISERROR('Satis bulunamadi.',16,1); RETURN; END
    IF EXISTS (SELECT 1 FROM dbo.SatisDetay WHERE SatisID = @SatisID)
    BEGIN RAISERROR('Satisin detaylari var, once detaylar silinmeli.',16,1); RETURN; END
    DELETE FROM dbo.Satislar WHERE SatisID = @SatisID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.SatisID, s.SatisTarihi, s.MusteriID, m.Ad + ' ' + m.Soyad AS Musteri,
           s.ToplamTutar, s.OdemeTipi, s.Durum, s.Aciklama
    FROM dbo.Satislar s
    JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
    ORDER BY s.SatisID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Getir
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.*, m.Ad + ' ' + m.Soyad AS Musteri
    FROM dbo.Satislar s
    JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
    WHERE s.SatisID = @SatisID;
END
GO

/* ============================================================
   SATIS DETAY
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_SatisDetay_Ekle
    @SatisID    INT,
    @UrunID     INT,
    @Adet       INT,
    @BirimFiyat DECIMAL(12,2) = NULL, -- NULL ise urunun guncel fiyatini al
    @YeniID     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID=@SatisID)
    BEGIN RAISERROR('Satis bulunamadi.',16,1); RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID=@UrunID AND AktifMi=1)
    BEGIN RAISERROR('Aktif urun bulunamadi.',16,1); RETURN; END
    IF @Adet <= 0 BEGIN RAISERROR('Adet 0 dan buyuk olmali.',16,1); RETURN; END

    IF @BirimFiyat IS NULL
        SELECT @BirimFiyat = BirimFiyat FROM dbo.Urunler WHERE UrunID = @UrunID;

    -- Stok kontrolu
    DECLARE @Stok INT;
    SELECT @Stok = StokMiktari FROM dbo.Urunler WHERE UrunID = @UrunID;
    IF @Stok < @Adet
    BEGIN RAISERROR('Yetersiz stok.',16,1); RETURN; END

    -- Ayni urun ayni satista varsa idempotent: adedi guncelle
    IF EXISTS (SELECT 1 FROM dbo.SatisDetay WHERE SatisID=@SatisID AND UrunID=@UrunID)
    BEGIN
        SELECT @YeniID = DetayID FROM dbo.SatisDetay WHERE SatisID=@SatisID AND UrunID=@UrunID;
        UPDATE dbo.SatisDetay SET Adet=@Adet, BirimFiyat=@BirimFiyat WHERE DetayID=@YeniID;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.SatisDetay (SatisID, UrunID, Adet, BirimFiyat)
        VALUES (@SatisID, @UrunID, @Adet, @BirimFiyat);
        SET @YeniID = SCOPE_IDENTITY();
    END

    -- Toplam tutari guncelle
    UPDATE dbo.Satislar
    SET ToplamTutar = (SELECT ISNULL(SUM(SatirTutari),0) FROM dbo.SatisDetay WHERE SatisID=@SatisID)
    WHERE SatisID = @SatisID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetay_Guncelle
    @DetayID    INT,
    @Adet       INT,
    @BirimFiyat DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @SatisID INT, @UrunID INT;
    SELECT @SatisID=SatisID, @UrunID=UrunID FROM dbo.SatisDetay WHERE DetayID=@DetayID;
    IF @SatisID IS NULL BEGIN RAISERROR('Detay bulunamadi.',16,1); RETURN; END
    IF @Adet <= 0 BEGIN RAISERROR('Adet 0 dan buyuk olmali.',16,1); RETURN; END

    UPDATE dbo.SatisDetay SET Adet=@Adet, BirimFiyat=@BirimFiyat WHERE DetayID=@DetayID;

    UPDATE dbo.Satislar
    SET ToplamTutar = (SELECT ISNULL(SUM(SatirTutari),0) FROM dbo.SatisDetay WHERE SatisID=@SatisID)
    WHERE SatisID = @SatisID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetay_Sil
    @DetayID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @SatisID INT;
    SELECT @SatisID=SatisID FROM dbo.SatisDetay WHERE DetayID=@DetayID;
    IF @SatisID IS NULL BEGIN RAISERROR('Detay bulunamadi.',16,1); RETURN; END

    DELETE FROM dbo.SatisDetay WHERE DetayID=@DetayID;

    UPDATE dbo.Satislar
    SET ToplamTutar = (SELECT ISNULL(SUM(SatirTutari),0) FROM dbo.SatisDetay WHERE SatisID=@SatisID)
    WHERE SatisID = @SatisID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetay_Listele
    @SatisID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.DetayID, d.SatisID, d.UrunID, u.UrunAdi, d.Adet, d.BirimFiyat, d.SatirTutari
    FROM dbo.SatisDetay d
    JOIN dbo.Urunler u ON u.UrunID = d.UrunID
    WHERE (@SatisID IS NULL OR d.SatisID = @SatisID)
    ORDER BY d.DetayID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetay_Getir
    @DetayID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.*, u.UrunAdi
    FROM dbo.SatisDetay d JOIN dbo.Urunler u ON u.UrunID=d.UrunID
    WHERE d.DetayID = @DetayID;
END
GO

/* ============================================================
   ISLEM LOGLARI (CRUD - audit tablosu da SP ile yonetilsin)
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_IslemLoglari_Ekle
    @TabloAdi  NVARCHAR(100),
    @IslemTipi NVARCHAR(20),
    @KayitPK   NVARCHAR(100) = NULL,
    @EskiDeger NVARCHAR(MAX) = NULL,
    @YeniDeger NVARCHAR(MAX) = NULL,
    @Aciklama  NVARCHAR(400) = NULL,
    @YeniID    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTipi, KayitPK, EskiDeger, YeniDeger, Aciklama)
    VALUES (@TabloAdi, @IslemTipi, @KayitPK, @EskiDeger, @YeniDeger, @Aciklama);
    SET @YeniID = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IslemLoglari_Guncelle
    @LogID     INT,
    @Aciklama  NVARCHAR(400)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.IslemLoglari WHERE LogID=@LogID)
    BEGIN RAISERROR('Log bulunamadi.',16,1); RETURN; END
    -- Audit kayitlari normalde degistirilmez; sadece aciklama duzeltmesine izin veriyoruz.
    UPDATE dbo.IslemLoglari SET Aciklama = @Aciklama WHERE LogID = @LogID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IslemLoglari_Sil
    @LogID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.IslemLoglari WHERE LogID=@LogID)
    BEGIN RAISERROR('Log bulunamadi.',16,1); RETURN; END
    DELETE FROM dbo.IslemLoglari WHERE LogID = @LogID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IslemLoglari_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 500 * FROM dbo.IslemLoglari ORDER BY LogID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IslemLoglari_Getir
    @LogID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.IslemLoglari WHERE LogID = @LogID;
END
GO

PRINT '04_stored_procedures.sql tamamlandi. Tum tablolarda CRUD SP''leri hazir.';
GO

