# Kuaför Randevu Sistemi

C# Windows Forms ve SQL Server ile yaptığım basit bir kuaför randevu uygulaması. Çalışanlar ve müşteriler kaydediliyor, sonra seçilen çalışana tarih ve saat seçilerek randevu alınıyor.

## Özellikler

- Çalışan ekleme (ad, soyad)
- Müşteri ekleme (ad, soyad, telefon)
- Çalışan, müşteri ve tarih seçip saat butonlarından biriyle randevu alma
- Aynı çalışanın aynı tarih ve saatteki randevusu doluysa "Bu saat dolu" uyarısı
- Çalışanlar, müşteriler ve randevular tablo olarak görüntüleniyor

## Kullanılanlar

- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)

## Formlar

| Form | Görevi |
|---|---|
| Form1 | Ana menü |
| Form2 | Çalışan ve müşteri kayıt |
| Form3 | Randevu alma |

## Veritabanı

Veritabanının adı `KuaforRandevu`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLCALISAN | CALISANID, AD, SOYAD |
| TBLMUSTERI | MUSTERIID, AD, SOYAD, TELEFON |
| RANDEVUID | CALISANID, MUSTERIID, TARIH, SAAT |

## Çalıştırma

1. SQL Server'da `KuaforRandevu` veritabanını ve yukarıdaki tabloları oluşturun.
2. Formlardaki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. `KuaforRandevuSistemi.sln` dosyasını Visual Studio ile açıp çalıştırın.
