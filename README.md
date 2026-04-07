# StokWebForms

ASP.NET Web Forms ve DevExpress bileşenleri kullanılarak geliştirilmiş stok yönetim sistemi.

## Teknolojiler

- ASP.NET Web Forms (.NET Framework 4.7.2)
- C#
- DevExpress Web Components (v25.2)
- SQL Server / SQL Server Express
- ADO.NET
- Repository Pattern

## Özellikler

- Dashboard: Toplam ürün/kategori sayısı, en düşük stoklu ürünler, kategoriye göre ürün dağılımı
- Ürün yönetimi: Listeleme, ekleme, düzenleme, silme
- Kategori yönetimi: Listeleme, ekleme, düzenleme, silme

## Kurulum

1. Repoyu klonla
2. SQL Server'da veritabanını oluştur
3. Web.config dosyasındaki bağlantı dizesini güncelle:
   Data Source=.\SQLEXPRESS;Initial Catalog=StokDB;Integrated Security=True;
4. Visual Studio'da projeyi aç ve çalıştır

## Proje Yapısı

- Data/ - Repository sınıfları ve veritabanı bağlantısı
- Models/ - Veri modelleri
- Pages/ - ASPX sayfaları
