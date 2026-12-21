SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
/*
  02_create_tables.sql
  Tum tablolar (3NF) - idempotent.
*/
USE PetShopDB;
GO

/* IslemLoglari (audit) - once olusturulur cunku digerleri buna yazabilir */
IF OBJECT_ID(N'dbo.IslemLoglari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IslemLoglari (
        LogID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_IslemLoglari PRIMARY KEY,
        TabloAdi     NVARCHAR(100)  NOT NULL,
        IslemTipi    NVARCHAR(20)   NOT NULL, -- INSERT/UPDATE/DELETE/SOFT_DELETE
        KayitPK      NVARCHAR(100)  NULL,
        EskiDeger    NVARCHAR(MAX)  NULL,
        YeniDeger    NVARCHAR(MAX)  NULL,
        IslemTarihi  DATETIME2(0)   NOT NULL CONSTRAINT DF_IslemLoglari_Tarih DEFAULT (SYSDATETIME()),
        KullaniciAdi NVARCHAR(128)  NOT NULL CONSTRAINT DF_IslemLoglari_Kullanici DEFAULT (SUSER_SNAME()),
        Aciklama     NVARCHAR(400)  NULL
    );
    PRINT 'Tablo olusturuldu: IslemLoglari';
END
ELSE PRINT 'Tablo zaten mevcut: IslemLoglari';
GO

/* Kategoriler */
IF OBJECT_ID(N'dbo.Kategoriler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kategoriler (
        KategoriID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kategoriler PRIMARY KEY,
        KategoriAdi     NVARCHAR(100) NOT NULL,
        Aciklama        NVARCHAR(300) NULL,
        AktifMi         BIT NOT NULL CONSTRAINT DF_Kategoriler_Aktif DEFAULT (1),
        OlusturmaTarihi DATETIME2(0) NOT NULL CONSTRAINT DF_Kategoriler_Tarih DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Kategoriler_Adi UNIQUE (KategoriAdi)
    );
    PRINT 'Tablo olusturuldu: Kategoriler';
END
ELSE PRINT 'Tablo zaten mevcut: Kategoriler';
GO

/* Tedarikciler */
IF OBJECT_ID(N'dbo.Tedarikciler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tedarikciler (
        TedarikciID     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tedarikciler PRIMARY KEY,
        FirmaAdi        NVARCHAR(150) NOT NULL,
        Yetkili         NVARCHAR(100) NULL,
        Telefon         NVARCHAR(20)  NULL,
        Email           NVARCHAR(150) NULL,
        Adres           NVARCHAR(300) NULL,
        AktifMi         BIT NOT NULL CONSTRAINT DF_Tedarikciler_Aktif DEFAULT (1),
        OlusturmaTarihi DATETIME2(0) NOT NULL CONSTRAINT DF_Tedarikciler_Tarih DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Tedarikciler_FirmaAdi UNIQUE (FirmaAdi)
    );
    PRINT 'Tablo olusturuldu: Tedarikciler';
END
ELSE PRINT 'Tablo zaten mevcut: Tedarikciler';
GO

/* Musteriler */
IF OBJECT_ID(N'dbo.Musteriler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Musteriler (
        MusteriID       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Musteriler PRIMARY KEY,
        Ad              NVARCHAR(50)  NOT NULL,
        Soyad           NVARCHAR(50)  NOT NULL,
        Telefon         NVARCHAR(20)  NOT NULL,
        Email           NVARCHAR(150) NULL,
        Adres           NVARCHAR(300) NULL,
        AktifMi         BIT NOT NULL CONSTRAINT DF_Musteriler_Aktif DEFAULT (1),
        OlusturmaTarihi DATETIME2(0) NOT NULL CONSTRAINT DF_Musteriler_Tarih DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Musteriler_Telefon UNIQUE (Telefon),
        CONSTRAINT CK_Musteriler_AdSoyad CHECK (LEN(TRIM(Ad)) > 0 AND LEN(TRIM(Soyad)) > 0)
    );
    PRINT 'Tablo olusturuldu: Musteriler';
END
ELSE PRINT 'Tablo zaten mevcut: Musteriler';
GO

/* Urunler */
IF OBJECT_ID(N'dbo.Urunler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Urunler (
        UrunID          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Urunler PRIMARY KEY,
        UrunAdi         NVARCHAR(150) NOT NULL,
        KategoriID      INT NOT NULL,
        TedarikciID     INT NOT NULL,
        BirimFiyat      DECIMAL(12,2) NOT NULL,
        StokMiktari     INT NOT NULL CONSTRAINT DF_Urunler_Stok DEFAULT (0),
        KritikStok      INT NOT NULL CONSTRAINT DF_Urunler_Kritik DEFAULT (5),
        AktifMi         BIT NOT NULL CONSTRAINT DF_Urunler_Aktif DEFAULT (1),
        OlusturmaTarihi DATETIME2(0) NOT NULL CONSTRAINT DF_Urunler_Tarih DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Urunler_Kategoriler FOREIGN KEY (KategoriID) REFERENCES dbo.Kategoriler(KategoriID),
        CONSTRAINT FK_Urunler_Tedarikciler FOREIGN KEY (TedarikciID) REFERENCES dbo.Tedarikciler(TedarikciID),
        CONSTRAINT CK_Urunler_Fiyat CHECK (BirimFiyat >= 0),
        CONSTRAINT CK_Urunler_Stok CHECK (StokMiktari >= 0),
        CONSTRAINT CK_Urunler_Kritik CHECK (KritikStok >= 0),
        CONSTRAINT UQ_Urunler_Ad UNIQUE (UrunAdi)
    );
    PRINT 'Tablo olusturuldu: Urunler';
END
ELSE PRINT 'Tablo zaten mevcut: Urunler';
GO

/* Satislar */
IF OBJECT_ID(N'dbo.Satislar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Satislar (
        SatisID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Satislar PRIMARY KEY,
        MusteriID    INT NOT NULL,
        SatisTarihi  DATETIME2(0) NOT NULL CONSTRAINT DF_Satislar_Tarih DEFAULT (SYSDATETIME()),
        ToplamTutar  DECIMAL(12,2) NOT NULL CONSTRAINT DF_Satislar_Toplam DEFAULT (0),
        OdemeTipi    NVARCHAR(30)  NOT NULL CONSTRAINT DF_Satislar_Odeme DEFAULT (N'Nakit'),
        Durum        NVARCHAR(20)  NOT NULL CONSTRAINT DF_Satislar_Durum DEFAULT (N'Tamamlandi'),
        Aciklama     NVARCHAR(300) NULL,
        CONSTRAINT FK_Satislar_Musteriler FOREIGN KEY (MusteriID) REFERENCES dbo.Musteriler(MusteriID),
        CONSTRAINT CK_Satislar_Toplam CHECK (ToplamTutar >= 0),
        CONSTRAINT CK_Satislar_Odeme CHECK (OdemeTipi IN (N'Nakit', N'KrediKarti', N'Havale')),
        CONSTRAINT CK_Satislar_Durum CHECK (Durum IN (N'Tamamlandi', N'Iptal', N'Beklemede'))
    );
    PRINT 'Tablo olusturuldu: Satislar';
END
ELSE PRINT 'Tablo zaten mevcut: Satislar';
GO

/* SatisDetay */
IF OBJECT_ID(N'dbo.SatisDetay', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SatisDetay (
        DetayID     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SatisDetay PRIMARY KEY,
        SatisID     INT NOT NULL,
        UrunID      INT NOT NULL,
        Adet        INT NOT NULL,
        BirimFiyat  DECIMAL(12,2) NOT NULL,
        SatirTutari AS (CONVERT(DECIMAL(12,2), Adet * BirimFiyat)) PERSISTED,
        CONSTRAINT FK_SatisDetay_Satislar FOREIGN KEY (SatisID) REFERENCES dbo.Satislar(SatisID),
        CONSTRAINT FK_SatisDetay_Urunler FOREIGN KEY (UrunID) REFERENCES dbo.Urunler(UrunID),
        CONSTRAINT CK_SatisDetay_Adet CHECK (Adet > 0),
        CONSTRAINT CK_SatisDetay_Fiyat CHECK (BirimFiyat >= 0),
        CONSTRAINT UQ_SatisDetay_SatisUrun UNIQUE (SatisID, UrunID) -- ayni satista ayni urun tek satir (3NF/temizlik)
    );
    PRINT 'Tablo olusturuldu: SatisDetay';
END
ELSE PRINT 'Tablo zaten mevcut: SatisDetay';
GO

PRINT '02_create_tables.sql tamamlandi.';
GO

