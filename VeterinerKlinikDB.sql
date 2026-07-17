-- =================================================================
-- VeterinerKlinikDB - Veritabanı Oluşturma Scripti
-- Veteriner Klinik Otomasyon Sistemi
-- =================================================================

-- Veritabanını oluştur
CREATE DATABASE VeterinerKlinikDB;
GO
USE VeterinerKlinikDB;
GO

-- =================================================================
-- 1. Kullanicilar Tablosu (Rol tabanlı giriş)
-- =================================================================
CREATE TABLE Kullanicilar (
    KullaniciID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(20) NOT NULL CHECK (Rol IN (N'Yönetici', N'Veteriner', N'HayvanSahibi')),
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100),
    Aktif BIT DEFAULT 1,
    KayitTarihi DATETIME DEFAULT GETDATE()
);
GO

-- =================================================================
-- 2. Sahipler Tablosu
-- =================================================================
CREATE TABLE Sahipler (
    SahipID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100),
    Adres NVARCHAR(250),
    KayitTarihi DATETIME DEFAULT GETDATE()
);
GO

-- =================================================================
-- 3. Hayvanlar Tablosu (Merkezi tablo)
-- =================================================================
CREATE TABLE Hayvanlar (
    HayvanID INT IDENTITY(1,1) PRIMARY KEY,
    SahipID INT NOT NULL FOREIGN KEY REFERENCES Sahipler(SahipID),
    HayvanAdi NVARCHAR(50) NOT NULL,
    Tur NVARCHAR(30) NOT NULL,
    Irk NVARCHAR(50),
    Cinsiyet NVARCHAR(10),
    DogumTarihi DATETIME,
    Kilo DECIMAL(6,2),
    Renk NVARCHAR(30),
    ChipNumarasi NVARCHAR(50),
    KayitTarihi DATETIME DEFAULT GETDATE()
);
GO

-- =================================================================
-- 4. Hizmetler Tablosu (Ücret tarifesi)
-- =================================================================
CREATE TABLE Hizmetler (
    HizmetID INT IDENTITY(1,1) PRIMARY KEY,
    HizmetAdi NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50),
    Ucret DECIMAL(10,2) NOT NULL,
    Aciklama NVARCHAR(250),
    Aktif BIT DEFAULT 1
);
GO

-- =================================================================
-- 5. Randevular Tablosu
-- =================================================================
CREATE TABLE Randevular (
    RandevuID INT IDENTITY(1,1) PRIMARY KEY,
    HayvanID INT NOT NULL FOREIGN KEY REFERENCES Hayvanlar(HayvanID),
    VeterinerID INT NOT NULL FOREIGN KEY REFERENCES Kullanicilar(KullaniciID),
    RandevuTarihi DATE NOT NULL,
    RandevuSaati TIME NOT NULL,
    Durum NVARCHAR(20) DEFAULT N'Bekliyor',
    Aciklama NVARCHAR(500)
);
GO

-- =================================================================
-- 6. Asilar Tablosu
-- =================================================================
CREATE TABLE Asilar (
    AsiID INT IDENTITY(1,1) PRIMARY KEY,
    HayvanID INT NOT NULL FOREIGN KEY REFERENCES Hayvanlar(HayvanID),
    AsiAdi NVARCHAR(100) NOT NULL,
    UygulamaTarihi DATETIME NOT NULL,
    SonrakiAsiTarihi DATETIME NULL,
    Notlar NVARCHAR(500),
    HizmetID INT NULL FOREIGN KEY REFERENCES Hizmetler(HizmetID)
);
GO

-- =================================================================
-- 7. Tedaviler Tablosu
-- =================================================================
CREATE TABLE Tedaviler (
    TedaviID INT IDENTITY(1,1) PRIMARY KEY,
    HayvanID INT NOT NULL FOREIGN KEY REFERENCES Hayvanlar(HayvanID),
    VeterinerID INT NOT NULL FOREIGN KEY REFERENCES Kullanicilar(KullaniciID),
    TedaviTarihi DATETIME NOT NULL,
    Tani NVARCHAR(250) NOT NULL,
    UygulananTedavi NVARCHAR(500) NOT NULL,
    Recete NVARCHAR(500),
    Notlar NVARCHAR(500),
    HizmetID INT NULL FOREIGN KEY REFERENCES Hizmetler(HizmetID)
);
GO

-- =================================================================
-- 8. Hatirlatmalar Tablosu
-- =================================================================
CREATE TABLE Hatirlatmalar (
    HatirlatmaID INT IDENTITY(1,1) PRIMARY KEY,
    HayvanID INT NOT NULL FOREIGN KEY REFERENCES Hayvanlar(HayvanID),
    HatirlatmaTipi NVARCHAR(50) NOT NULL,
    HatirlatmaTarihi DATETIME NOT NULL,
    Mesaj NVARCHAR(500) NOT NULL,
    Okundu BIT DEFAULT 0
);
GO

-- =================================================================
-- 9. Odemeler Tablosu
-- =================================================================
CREATE TABLE Odemeler (
    OdemeID INT IDENTITY(1,1) PRIMARY KEY,
    HayvanID INT NOT NULL FOREIGN KEY REFERENCES Hayvanlar(HayvanID),
    HizmetID INT NULL FOREIGN KEY REFERENCES Hizmetler(HizmetID),
    Tutar DECIMAL(10,2) NOT NULL,
    OdemeTarihi DATETIME NOT NULL,
    OdemeDurumu NVARCHAR(20) DEFAULT N'Bekliyor',
    OdemeTipi NVARCHAR(20),
    Aciklama NVARCHAR(250)
);
GO

-- =================================================================
-- 10. Loglar Tablosu (Denetim izi)
-- =================================================================
CREATE TABLE Loglar (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT NULL FOREIGN KEY REFERENCES Kullanicilar(KullaniciID),
    IslemTipi NVARCHAR(30) NOT NULL,
    TabloAdi NVARCHAR(50) NOT NULL,
    Aciklama NVARCHAR(500),
    IslemTarihi DATETIME DEFAULT GETDATE(),
    IpAdresi NVARCHAR(50)
);
GO

-- =================================================================
-- ÖRNEK VERİLER
-- =================================================================

-- Kullanıcılar (Yönetici, Veteriner, Hayvan Sahibi)
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol, Ad, Soyad, Email) VALUES
(N'admin', N'admin123', N'Yönetici', N'Ali', N'Yılmaz', N'admin@vetklinik.com'),
(N'drvet', N'vet123', N'Veteriner', N'Ayşe', N'Kara', N'ayse@vetklinik.com'),
(N'sahip1', N'sahip123', N'HayvanSahibi', N'Mehmet', N'Demir', N'mehmet@mail.com');
GO

-- Sahipler
INSERT INTO Sahipler (Ad, Soyad, Telefon, Email, Adres) VALUES
(N'Mehmet', N'Demir', N'0532-111-2233', N'mehmet@mail.com', N'Ankara, Çankaya'),
(N'Fatma', N'Çelik', N'0533-444-5566', N'fatma@mail.com', N'İstanbul, Kadıköy'),
(N'Ahmet', N'Öz', N'0535-777-8899', N'ahmet@mail.com', N'İzmir, Bornova');
GO

-- Hayvanlar
INSERT INTO Hayvanlar (SahipID, HayvanAdi, Tur, Irk, Cinsiyet, DogumTarihi, Kilo, Renk, ChipNumarasi) VALUES
(1, N'Pamuk', N'Kedi', N'İran Kedisi', N'Dişi', '2022-03-15', 4.2, N'Beyaz', N'TR001234567'),
(1, N'Karabaş', N'Köpek', N'Golden Retriever', N'Erkek', '2021-06-20', 32.5, N'Altın', N'TR001234568'),
(2, N'Minnoş', N'Kedi', N'British Shorthair', N'Erkek', '2023-01-10', 5.1, N'Gri', N'TR001234569'),
(3, N'Çakıl', N'Köpek', N'Labrador', N'Dişi', '2020-09-05', 28.0, N'Siyah', N'TR001234570');
GO

-- Hizmetler
INSERT INTO Hizmetler (HizmetAdi, Kategori, Ucret, Aciklama) VALUES
(N'Genel Muayene', N'Muayene', 350.00, N'Rutin sağlık kontrolü'),
(N'Kuduz Aşısı', N'Aşı', 250.00, N'Yıllık kuduz aşısı'),
(N'Karma Aşı', N'Aşı', 400.00, N'Kedi/Köpek karma aşısı'),
(N'Kısırlaştırma', N'Ameliyat', 2500.00, N'Kısırlaştırma ameliyatı'),
(N'Diş Temizliği', N'Muayene', 800.00, N'Ultrasonik diş temizliği'),
(N'Kan Tahlili', N'Laboratuvar', 500.00, N'Tam kan sayımı');
GO

-- Randevular (bugünün tarihi ile)
INSERT INTO Randevular (HayvanID, VeterinerID, RandevuTarihi, RandevuSaati, Durum, Aciklama) VALUES
(1, 2, CAST(GETDATE() AS DATE), '09:00', N'Bekliyor', N'Yıllık kontrol'),
(2, 2, CAST(GETDATE() AS DATE), '10:30', N'Bekliyor', N'Aşı yenileme'),
(3, 2, CAST(GETDATE() AS DATE), '14:00', N'Bekliyor', N'Diş kontrolü');
GO

-- Aşılar
INSERT INTO Asilar (HayvanID, AsiAdi, UygulamaTarihi, SonrakiAsiTarihi, Notlar, HizmetID) VALUES
(1, N'Kuduz Aşısı', '2025-06-15', DATEADD(YEAR, 1, '2025-06-15'), N'Sorunsuz uygulandı', 2),
(2, N'Karma Aşı', '2025-08-20', DATEADD(YEAR, 1, '2025-08-20'), N'İkinci doz', 3);
GO

-- Tedaviler
INSERT INTO Tedaviler (HayvanID, VeterinerID, TedaviTarihi, Tani, UygulananTedavi, Recete, Notlar, HizmetID) VALUES
(1, 2, '2025-09-10', N'Üriner enfeksiyon', N'Antibiyotik tedavisi', N'Amoxicillin 7 gün', N'Kontrol randevusu planlandı', 1),
(4, 2, '2025-10-05', N'Kulak iltihabı', N'Kulak damlası', N'Otipaks 2x1', N'1 hafta sonra kontrol', 1);
GO

-- Hatırlatmalar
INSERT INTO Hatirlatmalar (HayvanID, HatirlatmaTipi, HatirlatmaTarihi, Mesaj, Okundu) VALUES
(1, N'Aşı', CAST(GETDATE() AS DATE), N'Kuduz aşısı yenileme zamanı!', 0),
(2, N'Kontrol', CAST(GETDATE() AS DATE), N'Aylık kontrol zamanı geldi', 0),
(3, N'Aşı', DATEADD(DAY, 3, GETDATE()), N'Karma aşı hatırlatması', 0);
GO

-- Ödemeler
INSERT INTO Odemeler (HayvanID, HizmetID, Tutar, OdemeTarihi, OdemeDurumu, OdemeTipi, Aciklama) VALUES
(1, 2, 250.00, '2025-06-15', N'Ödendi', N'Nakit', N'Kuduz aşısı ücreti'),
(2, 3, 400.00, '2025-08-20', N'Ödendi', N'Kart', N'Karma aşı ücreti'),
(1, 1, 350.00, '2025-09-10', N'Bekliyor', N'', N'Muayene ücreti'),
(4, 1, 350.00, '2025-10-05', N'Bekliyor', N'', N'Muayene ücreti');
GO

PRINT N'VeterinerKlinikDB veritabanı ve örnek veriler başarıyla oluşturuldu!';
PRINT N'';
PRINT N'Giriş Bilgileri:';
PRINT N'  Yönetici  -> Kullanıcı: admin   / Şifre: admin123';
PRINT N'  Veteriner -> Kullanıcı: drvet   / Şifre: vet123';
PRINT N'  Sahip     -> Kullanıcı: sahip1  / Şifre: sahip123';
GO
