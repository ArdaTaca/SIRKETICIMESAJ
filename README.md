# Şirket İçi Mesajlaşma

C# Windows Forms ve SQL Server ile yaptığım şirket içi mesajlaşma uygulaması. Çalışanlar kullanıcı adı ve şifreyle giriş yapıp birbirlerine mesaj gönderebiliyor, gelen ve giden mesajlarını görebiliyor.

## Özellikler

- Kullanıcı adı ve şifre ile giriş
- Gelen kutusu ve giden kutusu ayrı tablolarda listeleniyor
- Açılır listeden kişi seçip konu ve içerik yazarak mesaj gönderme
- Gelen mesaja çift tıklayınca içerik görüntüleniyor ve mesaj okundu olarak işaretleniyor
- Okunmamış mesajlar kalın yazıyla gösteriliyor, okunmamış mesaj sayısı ekranda yazıyor
- Timer ile 5 saniyede bir yeni mesaj kontrolü yapılıyor, yeni mesaj gelince bildirim çıkıyor

## Kullanılanlar

- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter, SqlDataReader)
- Stored procedure (gelen ve giden kutusu için)
- Timer

## Veritabanı

Veritabanının adı `SirketMesaj`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLKULLANICI | KULLANICIID, AD, SOYAD, KULLANICIADI, SIFRE |
| TBLMESAJ | MESAJID, GONDERENID, ALICIID, KONU, ICERIK, TARIH, OKUNDU |

`KULLANICIID` ve `MESAJID` otomatik artan (identity). `GONDERENID` ve `ALICIID` sütunları `TBLKULLANICI.KULLANICIID`'ye foreign key ile bağlı.

Gelen ve giden kutusu prosedürlerle çekiliyor:

```sql
CREATE PROCEDURE GelenKutusu @ID int
AS
SELECT MESAJID, AD + ' ' + SOYAD AS GONDEREN, KONU, ICERIK, TARIH, OKUNDU
FROM TBLMESAJ
INNER JOIN TBLKULLANICI ON TBLMESAJ.GONDERENID = TBLKULLANICI.KULLANICIID
WHERE ALICIID = @ID
ORDER BY TARIH DESC

CREATE PROCEDURE GidenKutusu @ID int
AS
SELECT MESAJID, AD + ' ' + SOYAD AS ALICI, KONU, ICERIK, TARIH
FROM TBLMESAJ
INNER JOIN TBLKULLANICI ON TBLMESAJ.ALICIID = TBLKULLANICI.KULLANICIID
WHERE GONDERENID = @ID
ORDER BY TARIH DESC
```

## Çalıştırma

1. SQL Server'da `SirketMesaj` veritabanını ve yukarıdaki tabloları oluşturun, iki prosedürü çalıştırın.
2. `TBLKULLANICI` tablosuna en az iki kullanıcı ekleyin.
3. `Form1.cs` ve `Form2.cs` içindeki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
4. Projeyi Visual Studio ile açıp çalıştırın. Programı iki kez açıp farklı kullanıcılarla giriş yaparak mesajlaşmayı deneyebilirsiniz.
