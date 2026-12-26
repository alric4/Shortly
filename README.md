<h1 align="center">🔗 Shortly</h1>

<p align="center">
  Uzun internet adreslerini kısa bağlantılara dönüştüren, ziyaretçileri orijinal adrese yönlendiren ve tıklanma sayılarını takip eden bir ASP.NET Core Web API projesi.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4" alt=".NET 10" />
  <img src="https://img.shields.io/badge/C%23-ASP.NET%20Core-239120" alt="C# ASP.NET Core" />
  <img src="https://img.shields.io/badge/EF%20Core-10-6C3FC5" alt="EF Core 10" />
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Swagger-85EA2D" alt="Swagger" />
</p>

---

## Proje Hakkında

Shortly, kullanıcının gönderdiği uzun URL için benzersiz bir kısa kod üretir. Kısa bağlantı ziyaret edildiğinde kayıt bulunur, tıklanma sayısı artırılır ve ziyaretçi orijinal adrese **302 yönlendirmesi** ile gönderilir.

Proje; ASP.NET Core Web API, Entity Framework Core ve SQL Server kullanılarak geliştirilmiş bir backend çalışmasıdır. Ayrıca bağlantı oluşturma ve yönetme işlemleri için basit bir web arayüzü bulunur.

## Özellikler

- Benzersiz **6 karakterlik kısa kod** üretimi
- Kısa kod üzerinden orijinal adrese **302 yönlendirmesi**
- Her ziyarette tıklanma sayısını artırma
- Bağlantıları listeleme ve detaylarını görüntüleme
- Bağlantıları soft delete yaklaşımıyla pasifleştirme
- Boş, geçersiz ve HTTP/HTTPS dışındaki URL'leri doğrulama
- Kısa kod çakışmalarında otomatik yeniden deneme
- Swagger üzerinden API'yi inceleme ve test etme
- Web arayüzünden bağlantı oluşturma, kopyalama, listeleme ve pasifleştirme

## Teknolojiler

| Teknoloji | Kullanım amacı |
| --- | --- |
| C# / .NET 10 | Programlama dili ve platform |
| ASP.NET Core Web API | HTTP endpoint'leri ve yönlendirme |
| Entity Framework Core 10 | Veritabanı erişimi ve migration yönetimi |
| SQL Server | URL kayıtlarının saklanması |
| Swagger / Swashbuckle | API dokümantasyonu ve test arayüzü |
| Git / GitHub | Sürüm kontrolü |

## Nasıl Çalışır?

```mermaid
flowchart LR
    A[Kullanıcı] -->|POST /api/urls| B[Shortly API]
    B -->|Kısa kod üretir ve kaydeder| C[(SQL Server)]
    D[Ziyaretçi] -->|GET /{shortCode}| B
    B -->|Kaydı bulur ve sayacı artırır| C
    B -->|302 yönlendirmesi| D
```

## API Endpoint'leri

| HTTP | Endpoint | Açıklama | Başarılı yanıt |
| --- | --- | --- | --- |
| `POST` | `/api/urls` | Kısa bağlantı oluşturur | `201 Created` |
| `GET` | `/api/urls` | Bağlantıları listeler | `200 OK` |
| `GET` | `/api/urls/{id}` | Bağlantı detayını getirir | `200 OK` |
| `GET` | `/{shortCode}` | Orijinal adrese yönlendirir | `302 Found` |
| `DELETE` | `/api/urls/{id}` | Bağlantıyı pasifleştirir | `204 No Content` |

### Örnek: Kısa bağlantı oluşturma

```http
POST /api/urls
Content-Type: application/json

{
  "originalUrl": "https://www.wikipedia.org"
}
```

Örnek başarılı yanıt:

```json
{
  "shortUrl": "https://localhost:7221/aB3xYz"
}
```

## Veri Modeli

Uygulama, URL kayıtlarını `UrlMappings` tablosunda saklar.

| Alan | Tür | Açıklama |
| --- | --- | --- |
| `Id` | `int` | Birincil anahtar |
| `OriginalUrl` | `nvarchar(2048)` | Orijinal URL |
| `ShortCode` | `nvarchar(20)` | Benzersiz kısa kod |
| `CreatedAt` | `datetime2` | Oluşturulma zamanı (UTC) |
| `ClickCount` | `int` | Tıklanma sayısı |
| `IsActive` | `bit` | Bağlantının aktiflik durumu |

## Proje Yapısı

```text
Shortly/
├── Controllers/
│   ├── UrlsController.cs
│   └── RedirectController.cs
├── Data/
│   └── AppDbContext.cs
├── Dtos/
│   ├── CreateUrlDto.cs
│   └── UrlResponseDto.cs
├── Models/
│   └── UrlMapping.cs
├── Migrations/
├── Program.cs
└── wwwroot/
    └── index.html
```

## Kurulum

### Gereksinimler
- .NET 10 SDK
- SQL Server (Express kullanılabilir)
- Visual Studio veya .NET CLI

### Adımlar

1. Depoyu klonla:

   ```bash
   git clone https://github.com/alric4/Shortly.git
   ```

2. `appsettings.json` içindeki `DefaultConnection` bağlantı dizesini kendi SQL Server ortamına göre düzenle.

3. Paket Yöneticisi Konsolu'nda migration'ları uygula:

   ```powershell
   Update-Database
   ```

4. Projeyi çalıştır. Uygulama ve Swagger adresleri yerel çalıştırma profiline göre değişebilir.

## Ekran Görüntüleri

<img width="1902" height="778" alt="Shortly web arayüzü" src="https://github.com/user-attachments/assets/94aaedb5-08d9-4c73-b9c9-01d0c7720b7a" />
<img width="1917" height="898" alt="Shortly web arayüzü" src="https://github.com/user-attachments/assets/9347f2cd-9f40-49db-bde2-2043390068ad" />

## Sınırlamalar ve Geliştirme Alanları

Bu sürüm eğitim ve yerel geliştirme odaklıdır. Üretim ortamında değerlendirilmesi gereken başlıca konular:

- Rate limiting
- Kötü amaçlı URL kontrolü
- Daha kapsamlı güvenli yönlendirme politikası
- Otomatik testler
- Pasifleştirilen bağlantıları yeniden aktifleştirme akışı

Web arayüzü yapay zekâ desteğiyle oluşturulmuştur; backend tarafı (API, veritabanı ve iş kuralları) elle geliştirilmiştir.

## Yol Haritası

- [ ] Otomatik testler (xUnit)
- [ ] Rate limiting
- [x] Temel web arayüzü

---

<p align="center">
  Geliştirici: <a href="https://github.com/alric4">Ali Arslan (@alric4)</a>
</p>