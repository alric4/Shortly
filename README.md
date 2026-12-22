<h1 align="center">🔗 Shortly</h1>

<p align="center">
  Uzun internet adreslerini kısa kodlara dönüştüren, kısa bağlantıyı orijinal adrese yönlendiren ve tıklanma sayısını tutan ASP.NET Core Web API projesi.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4" alt=".NET 10" />
  <img src="https://img.shields.io/badge/C%23-ASP.NET%20Core-239120" alt="C# ASP.NET Core" />
  <img src="https://img.shields.io/badge/EF%20Core-10-6C3FC5" alt="EF Core" />
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Swagger-85EA2D" alt="Swagger" />
</p>

---

## 📖 Proje Hakkında

Shortly, kullanıcının gönderdiği uzun bir URL için benzersiz bir kısa kod üretir. Kısa bağlantı ziyaret edildiğinde ilgili kaydı bulur, tıklanma sayısını artırır ve ziyaretçiyi orijinal adrese yönlendirir.

Bu proje, backend geliştirme pratiği yapmak ve ASP.NET Core, Entity Framework Core ve SQL Server kullanarak uçtan uca bir API yazmayı öğrenmek amacıyla, adım adım geliştirilmiş bir yan projedir.

## ✨ Özellikler

- 🔗 Uzun URL'den **benzersiz 6 karakterlik kısa kod** üretme
- ↪️ Kısa koddan orijinal adrese **302 yönlendirme**
- 📊 Her ziyarette **tıklanma sayacını** artırma
- 📋 Bağlantıları listeleme ve detayını görüntüleme
- 🗑️ Bağlantıyı **pasifleştirme** (soft delete): kayıt silinmez, yönlendirme durur
- ✅ Doğrulama: boş adres, geçersiz URL ve `http/https` dışındaki protokoller reddedilir
- 🔁 Kısa kod çakışmasında **otomatik yeniden deneme**
- 🧪 Swagger arayüzü ile tarayıcıdan test edilebilir
- 🖥️ Sade bir **web arayüzü**: kısaltma, kopyalama, son bağlantıları listeleme ve pasifleştirme

## 🛠️ Teknolojiler

| Teknoloji | Kullanım amacı |
| --- | --- |
| C# / .NET 10 | Backend programlama dili ve platform |
| ASP.NET Core Web API | HTTP endpoint'leri ve yönlendirme |
| Entity Framework Core | Veritabanı erişimi (Code First, migration) |
| SQL Server | URL kayıtlarını saklama |
| Swagger (Swashbuckle) | API dokümantasyonu ve test arayüzü |
| Git / GitHub | Sürüm kontrolü |
| Visual Studio 2026 | Geliştirme ortamı |

## 🧭 Nasıl Çalışır?

```mermaid
flowchart LR
    A[Kullanıcı] -->|POST /api/urls| B[Shortly API]
    B -->|benzersiz kod üretir ve kaydeder| C[(SQL Server)]
    D[Ziyaretçi] -->|GET /aB3xYz| B
    B -->|kaydı bulur, sayacı artırır| C
    B -->|302 + orijinal adres| D
```

## 🔌 API Endpoint'leri

| HTTP | Endpoint | Açıklama | Başarılı yanıt |
| --- | --- | --- | --- |
| `POST` | `/api/urls` | Yeni kısa bağlantı oluşturur | `201 Created` |
| `GET` | `/api/urls` | Bağlantıları en yeniden eskiye listeler | `200 OK` |
| `GET` | `/api/urls/{id}` | Bir bağlantının detayını getirir | `200 OK` |
| `GET` | `/{shortCode}` | Kısa kodu çözer, orijinal adrese yönlendirir | `302 Found` |
| `DELETE` | `/api/urls/{id}` | Bağlantıyı pasifleştirir | `204 No Content` |

### Örnek istek ve yanıtlar

**Kısa bağlantı oluşturma**

```http
POST /api/urls
Content-Type: application/json

{
  "originalUrl": "https://www.wikipedia.org"
}
```

```http
201 Created
Location: https://localhost:7221/api/Urls/1

{
  "shortUrl": "https://localhost:7221/aB3xYz"
}
```

**Bağlantı detayı**

```http
GET /api/urls/1
```

```json
{
  "id": 1,
  "originalUrl": "https://www.wikipedia.org",
  "shortCode": "aB3xYz",
  "createdAt": "2026-12-20T10:30:00Z",
  "clickCount": 3,
  "isActive": true
}
```

**Hata örnekleri**

| İstek | Yanıt |
| --- | --- |
| `originalUrl` boş veya geçersiz bir adres | `400 Bad Request` |
| `ftp://...` gibi `http/https` dışı bir adres | `400 Bad Request` |
| Olmayan `id` ile `GET` veya `DELETE` | `404 Not Found` |
| Olmayan veya pasif bir kısa kod | `404 Not Found` |

## 🗂️ Veri Modeli

Tek tablo: `UrlMappings`

| Alan | Tür | Açıklama |
| --- | --- | --- |
| `Id` | `int` | Birincil anahtar (otomatik artan) |
| `OriginalUrl` | `nvarchar(2048)` | Kullanıcının gönderdiği uzun adres |
| `ShortCode` | `nvarchar(20)` | Benzersiz kısa kod (unique index) |
| `CreatedAt` | `datetime2` | Oluşturulma zamanı (UTC) |
| `ClickCount` | `int` | Toplam yönlendirme sayısı |
| `IsActive` | `bit` | Bağlantı aktif mi |

## 📁 Proje Yapısı

```text
Shortly/
├── Controllers/
│   ├── UrlsController.cs        # oluşturma, listeleme, detay, pasifleştirme
│   └── RedirectController.cs    # kısa koddan yönlendirme
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext ve model kuralları
├── Dtos/
│   ├── CreateUrlDto.cs          # istek modeli ve doğrulama kuralları
│   └── UrlResponseDto.cs        # yanıt modeli
├── Models/
│   └── UrlMapping.cs            # veritabanı varlığı
├── Migrations/                  # EF Core migration dosyaları
└── ├── Program.cs               # uygulama başlangıcı ve servis kayıtları
└── wwwroot/
    └── index.html               # web arayüzü
```

## 🚀 Kurulum

**Gereksinimler:** .NET 10 SDK, SQL Server (Express de olur), Visual Studio 2026 (veya `dotnet` CLI)

1. Depoyu klonla:
   ```bash
   git clone https://github.com/alric4/Shortly.git
   ```
2. `Shortly/appsettings.json` dosyasında bağlantı dizesindeki sunucu adını kendi SQL Server'ına göre düzenle:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=SUNUCU_ADI;Database=ShortlyDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
3. Veritabanını oluştur. Visual Studio'da **Paket Yöneticisi Konsolu**'nda:
   ```powershell
   Update-Database
   ```
4. 4. Projeyi çalıştır (`F5`). Arayüz `https://localhost:7221` adresinde, Swagger ise `https://localhost:7221/swagger` adresinde açılır.

## 📸 Ekran Görüntüleri

<img width="1902" height="778" alt="Ekran görüntüsü 2026-12-20 211746" src="https://github.com/user-attachments/assets/94aaedb5-08d9-4c73-b9c9-01d0c7720b7a" />
<img width="1917" height="898" alt="Ekran görüntüsü 2026-12-22 223102" src="https://github.com/user-attachments/assets/9347f2cd-9f40-49db-bde2-2043390068ad" />


## 🔒 Notlar ve Sınırlamalar

Bu proje eğitim amaçlı, yerel ortamda çalışan temel bir sürümdür. Gerçek bir serviste ayrıca şunlar gerekir:

- Hız sınırlama (rate limiting)
- Kötü amaçlı adres kontrolü
- Güvenli yönlendirme politikası
- Otomatik testler
-  Pasifleştirilen bağlantılar API üzerinden yeniden aktifleştirilemez
- Web arayüzü yapay zekâ yardımıyla oluşturulmuştur, backend (API, veritabanı, iş kuralları) elle yazılmıştır

## 🗺️ Yol Haritası

- [ ] Otomatik testler (xUnit)
- [ ] Rate limiting
- [X] Basit bir arayüz (frontend)

---

<p align="center">
  Geliştirici: <a href="https://github.com/alric4">Ali Arslan (@alric4)</a>
</p>
