# 🎬 CineVerse

CineVerse, ziyaretçilerin film keşfedip yorum yazabildiği, yöneticilerin de bütün içeriği tek panelden yönettiği bir film platformudur. M&Y Akademi 12. Dönem bootcamp'inin case çalışması olarak ASP.NET Core MVC ile, N katmanlı mimariye uygun geliştirilmiştir.

Yapay zekâ destekli film asistanı, Türkçe ve İngilizce arayüz, PDF raporu ve grafikli dashboard içerir.

## İçindekiler

- [Özellikler](#özellikler)
- [Kullanılan teknolojiler](#kullanılan-teknolojiler)
- [Mimari](#mimari)
- [Veri ilişkileri](#veri-ilişkileri)
- [Kurulum](#kurulum)
- [Ekran görüntüleri](#ekran-görüntüleri)

## Özellikler

### Ziyaretçi tarafı

- **Ana sayfa:** öne çıkan filmler için slider, trend filmler, popüler kategoriler, yeni filmler ve en yüksek puanlılar
- **Film listesi:** film adına göre arama, kategori, IMDb puanı ve yıl filtreleri, sıralama ve sayfalama
- **Film detayı:** film bilgileri, fragman, oyuncu kadrosu, onaylı yorumlar, kullanıcı puanı ortalaması ve benzer filmler
- **Birlikte Ne İzleyelim? (beta):** iki kişi ne izlemek istediğini yazar, AI ikisine de uyan filmleri uyum puanı ve kişiye özel nedenleriyle önerir
- **AI yorum özeti:** film detayında izleyici yorumlarını birkaç cümleyle özetler
- **Yorum yazma:** yorumlar yönetici onayından sonra yayınlanır, bir kullanıcı aynı filme yalnızca bir yorum yazabilir
- **AI Film Asistanı:** ziyaretçi ne izlemek istediğini kendi cümlesiyle yazar, asistan sitedeki filmlerden öneri yapar ve nedenini açıklar
- **Çoklu dil:** Türkçe ve İngilizce; seçilen dil cookie'de saklanır, film adları ve açıklamaları da dile göre değişir
- **Responsive tasarım**

### Admin paneli

- **Yönetici girişi:** panel yalnızca giriş yapan yöneticiye açılır (cookie authentication)
- **Dashboard:** film, kategori, oyuncu, kullanıcı ve yorum sayıları, grafikler, en çok izlenen filmler, son yorumlar ve eksik içerikler
- **Film, kategori ve oyuncu yönetimi:** listeleme, ekleme, güncelleme ve silme
- **Kadro yönetimi:** filme oyuncu, karakter adı ve rol sırası ekleme
- **Yorum yönetimi:** yorumları onaylama ve yayından kaldırma, spoiler işaretleme
- **AI yorum analizi:** yorumların duygusunu (olumlu, olumsuz, nötr) ve spoiler içerip içermediğini bulur
- **Kullanıcı yönetimi:** kullanıcıları aktif veya pasif yapma
- **PDF raporu:** film listesini PDF olarak indirme
- **TMDB bağlantısı:** oyuncu fotoğraflarını tek düğmeyle getirme
- **Bildirimler:** onay bekleyen yorumlar üst menüde görünür

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Backend | ASP.NET Core MVC (.NET 10), C# |
| Veritabanı | SQL Server, Entity Framework Core 10 (Code First) |
| Doğrulama | FluentValidation |
| Yapay zekâ | Google Gemini API |
| Dış servis | TMDB API |
| Raporlama | QuestPDF |
| Grafikler | Chart.js |
| Arayüz | Razor Views, ViewComponent, Bootstrap 5.3, Bootstrap Icons, JavaScript |
| Çoklu dil | IStringLocalizer ve resource (.resx) dosyaları |

## Mimari

Proje dört katmandan oluşur:

| Katman | Görevi |
|---|---|
| `CineVerse.EntityLayer` | Entity sınıfları, filtre ve dashboard modelleri |
| `CineVerse.DataAccessLayer` | DbContext, Generic Repository, sorgular, migration'lar ve seed verileri |
| `CineVerse.BusinessLayer` | İş kuralları, doğrulama, PDF raporu, Gemini ve TMDB servisleri |
| `CineVerse.PresentationLayer` | Controller'lar, view'lar, ViewComponent'ler ve Admin alanı |

Bir istek şu yolu izler:

```mermaid
flowchart LR
    A[Controller / ViewComponent] --> B[Service]
    B --> C[Repository]
    C --> D[(SQL Server)]
    B --> E[Gemini API]
    B --> F[TMDB API]
```

- Controller'lar veritabanına doğrudan erişmez, yalnızca servis arayüzlerini kullanır.
- Ortak ekleme, silme, güncelleme ve listeleme işlemleri Generic Repository'dedir.
- Bağımlılıklar `ServiceRegistration` sınıfında, Dependency Injection ile tanımlanır.

## Veri ilişkileri

```mermaid
erDiagram
    Genre ||--o{ Movie : "içerir"
    Movie ||--o{ MovieActor : "kadrosu"
    Actor ||--o{ MovieActor : "rolleri"
    Movie ||--o{ Review : "yorumları"
    AppUser ||--o{ Review : "yazar"

    Genre {
        int GenreId PK
        string GenreTitle
        string GenreIcon
        bool GenreStatus
    }
    Movie {
        int MovieId PK
        string MovieTitle
        string MovieOriginalTitle
        decimal MovieImdbRating
        datetime MovieReleaseDate
        int GenreId FK
    }
    Actor {
        int ActorId PK
        string ActorName
        string ActorSurname
        string ActorImageUrl
    }
    MovieActor {
        int MovieActorId PK
        string CharacterName
        int CastOrder
        bool IsLeadingRole
        int MovieId FK
        int ActorId FK
    }
    Review {
        int ReviewId PK
        string ReviewComment
        int ReviewRating
        bool ReviewIsApproved
        int MovieId FK
        int AppUserId FK
    }
    AppUser {
        int AppUserId PK
        string Name
        string Surname
        string Email
    }
```

- Bir kategoride birden fazla film olabilir, her film bir kategoriye bağlıdır.
- Film ile oyuncu arasındaki çoka çok ilişki `MovieActor` tablosuyla kurulur. Karakter adı ve rol sırası bu tabloda tutulur.
- Her yorum bir filme ve bir kullanıcıya bağlıdır.

## Kurulum

### Gerekenler

- .NET 10 SDK
- SQL Server
- .NET 10 destekli bir Visual Studio sürümü

### Adımlar

1. **Projeyi indir**

   ```bash
   git clone https://github.com/dcanylmz/cineverse.git
   ```

2. **Bağlantı adresini kontrol et**

   Proje, bilgisayardaki varsayılan SQL Server'a (`localhost`) Windows kimliğiyle bağlanır. Sunucu adın farklıysa `CineVerse.DataAccessLayer/Context/CineverseContext.cs` içindeki `Server` değerini değiştir.

3. **Veritabanını oluştur**

   Visual Studio'da `CineVerse.PresentationLayer` projesini başlangıç projesi yap. Package Manager Console'da Default project olarak `CineVerse.DataAccessLayer` projesini seç ve çalıştır:

   ```powershell
   Update-Database
   ```

4. **Yönetici hesabını ve API anahtarlarını ekle**

   `CineVerse.PresentationLayer` projesine sağ tıkla, **Manage User Secrets** seç ve şunu yapıştır:

   ```json
   {
     "AdminSettings": {
       "UserName": "admin",
       "Password": "KENDI_SIFREN"
     },
     "AiSettings": {
       "ApiKey": "GEMINI_API_KEY"
     },
     "Tmdb": {
       "AccessToken": "TMDB_READ_ACCESS_TOKEN"
     }
   }
   ```

   Bu bilgiler kaynak kodda tutulmaz. Admin paneline girmek için `AdminSettings` gereklidir. API anahtarları olmadan da site çalışır; yalnızca AI özellikleri ve fotoğraf getirme kullanılamaz.

5. **Projeyi çalıştır**

   İlk açılışta örnek filmler, oyuncular, kullanıcılar ve yorumlar kendiliğinden eklenir.

| Sayfa | Adres |
|---|---|
| Site | `https://localhost:7028` |
| Admin paneli | `https://localhost:7028/Admin` |

## Ekran görüntüleri

### Ziyaretçi tarafı

**Ana sayfa**

![Ana sayfa](docs/screenshots/home.jpg)

**Birlikte Ne İzleyelim? (beta)**

![Birlikte Ne İzleyelim?](docs/screenshots/together.jpg)

| Film listesi | Oyuncular, yorumlar ve AI özeti |
|---|---|
| ![Film listesi](docs/screenshots/movie-list.jpg) | ![Oyuncular, yorumlar ve AI özeti](docs/screenshots/movie-reviews.jpg) |

| Film detayı | AI Film Asistanı |
|---|---|
| ![Film detayı](docs/screenshots/movie-detail.jpg) | ![AI Film Asistanı](docs/screenshots/ai-assistant.jpg) |

### Admin paneli

**Dashboard**

![Dashboard](docs/screenshots/admin-dashboard.jpg)

| Film yönetimi | Kategori yönetimi |
|---|---|
| ![Film yönetimi](docs/screenshots/admin-movies.jpg) | ![Kategori yönetimi](docs/screenshots/admin-genres.jpg) |

**Yorum yönetimi ve AI analizi**

![Yorum yönetimi](docs/screenshots/admin-reviews.jpg)

![AI duygu ve spoiler etiketleri](docs/screenshots/admin-review-analysis.jpg)

## Kaynaklar

Film görselleri ve oyuncu fotoğrafları [TMDB](https://www.themoviedb.org) kaynaklıdır, fragmanlar YouTube üzerinden gösterilir.

This product uses the TMDB API but is not endorsed or certified by TMDB.

## Geliştirici

**Doğancan Yılmaz** · [github.com/dcanylmz](https://github.com/dcanylmz)
