USE YazilimMuhPortalDb;
GO

INSERT INTO Categories (Name, Slug, BadgeColor) VALUES
(N'Genel Duyuru', 'genel', 'primary'),
(N'Sýnav & Ders', 'sinav-ders', 'danger'),
(N'Etkinlik & Seminer', 'etkinlik', 'success'),
(N'Staj & Kariyer', 'staj-kariyer', 'warning');

INSERT INTO Announcements (Title, Summary, Content, ImageUrl, CategoryId, IsImportant, PublishDate, ExpiryDate) VALUES
(
    N'2026-2027 Güz Dönemi Vize Sýnav Takvimi Açýklandý',
    N'Bilgisayar ve Yazýlým Mühendisliði bölümü ara sýnav programý güncellenmiþtir.',
    N'2026-2027 Eðitim-Öðretim Yýlý Güz Yarýyýlý ara sýnavlarý 16-27 Kasým tarihleri arasýnda yapýlacaktýr. Öðrencilerimizin sýnav salonu ve saat bilgilerini OBS üzerinden kontrol etmeleri gerekmektedir.',
    '/assets/images/duyuru1.jpg', 2, 1, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 30, GETDATE())
),
(
    N'Yazýlým Mühendisliði Sektör Günleri ve Kariyer Buluþmasý',
    N'Sektörün önde gelen teknoloji firmalarý öðrencilerimizle buluþuyor.',
    N'Mühendislik Fakültesi Konferans Salonunda düzenlenecek etkinlikte staj imkanlarý, mülakat simülasyonlarý ve teknik paneller gerçekleþtirilecektir.',
    '/assets/images/duyuru2.jpg', 3, 1, DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, 20, GETDATE())
),
(
    N'Zorunlu Yaz Stajý Baþvuru Evraklarý Teslim Süreci',
    N'Staj yapacak öðrencilerin sigorta giriþ iþlemleri için son teslim tarihleri.',
    N'Yaz stajý yapacak tüm öðrencilerimizin staj kabul formlarýný en geç staj baþlangýcýndan 15 iþ günü önce bölüm sekreterliðine teslim etmeleri zorunludur.',
    '/assets/images/duyuru3.jpg', 4, 0, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 45, GETDATE())
);

INSERT INTO AcademicEvents (Title, Description, EventType, StartDate, EndDate, Location) VALUES
(N'Ders Ekle-Býrak Haftasý', N'Güz dönemi ders kayýt yenileme ve danýþman onaylarý.', 'Kayit', '2026-10-05 09:00', '2026-10-09 17:00', N'OBS / Danýþman Ofisleri'),
(N'Ara Sýnav (Vize) Haftasý', N'Tüm bölümler için merkezi ara sýnav dönemi.', 'Sinav', '2026-11-16 08:30', '2026-11-27 18:00', N'Mühendislik Fakültesi Derslikleri'),
(N'TÜBÝTAK 2209-A Proje Yazým Atölyesi', N'Öðrenci araþtýrma projeleri baþvuru rehberliði.', 'Etkinlik', '2026-12-03 14:00', '2026-12-03 16:30', N'Merkez Konferans Salonu'),
(N'Yarýyýl Sonu (Final) Sýnavlarý', N'Güz yarýyýlý final sýnavlarý baþlangýç ve bitiþ tarihleri.', 'Sinav', '2027-01-04 08:30', '2027-01-15 18:00', N'Mühendislik Fakültesi Derslikleri');

INSERT INTO Courses (Code, Name, Semester, Credits, Ects, Instructor, CourseType) VALUES
('YMH101', N'Algoritma ve Programlamaya Giriþ', 1, 4, 6, N'Dr. Öðr. Üyesi Ahmet Yýlmaz', 'Zorunlu'),
('YMH203', N'Nesne Yönelimli Programlama', 3, 4, 6, N'Doç. Dr. Zeynep Kaya', 'Zorunlu'),
('YMH301', N'Yazýlým Mühendisliði Prensipleri', 5, 3, 5, N'Prof. Dr. Mehmet Demir', 'Zorunlu'),
('YMH305', N'Veritabaný Yönetim Sistemleri', 5, 3, 5, N'Dr. Öðr. Üyesi Ayþe Þahin', 'Zorunlu'),
('YMH401', N'Yazýlým Mimarisi ve Tasarým Desenleri', 7, 3, 5, N'Doç. Dr. Caner Öztürk', 'Secmeli');