# HotelCore (Digital Concierge / StaySphere)

Lüks otel arama ve rezervasyon yönlendirme platformu. Gerçek otel verileri **RapidAPI üzerinden Booking.com API'si** ile canlı olarak çekilir; proje kendi rezervasyon işlemi yapmaz, kullanıcıyı Booking.com'a yönlendirir.

> Bu proje öğrenme/portföy amaçlı geliştirilmiştir.

---

## İçindekiler

- [Genel Bakış](#genel-bakış)
- [Mimari](#mimari)
- [Proje Yapısı](#proje-yapısı)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [RapidAPI Entegrasyonu](#rapidapi-entegrasyonu)
- [Kurulum](#kurulum)
- [Sayfalar ve Akış](#sayfalar-ve-akış)
- [DTO Katmanı](#dto-katmanı)
- [Bilinen Sınırlamalar](#bilinen-sınırlamalar)
- [Yol Haritası](#yol-haritası)

---

## Genel Bakış

Kullanıcı bir şehir/rota, tarih aralığı ve misafir sayısı girerek otel arar. Sonuçlar filtrelenebilir, sıralanabilir ve sayfalanabilir şekilde listelenir. Bir otele tıklandığında; fotoğraf galerisi, otel açıklaması, olanaklar, check-in/check-out saatleri, misafir yorumları ve harita konumu içeren detaylı bir sayfa açılır. Nihai rezervasyon işlemi Booking.com üzerinden tamamlanır.

## Mimari

Proje üç katmanlı (N-Tier) bir ASP.NET Core MVC mimarisi kullanır:

```
Kullanıcı (Tarayıcı)
        │
        ▼
┌───────────────────┐
│  HotelCore.WebUI   │  ← Controllers, Views, wwwroot
│  (MVC)             │     Sadece DTO'larla konuşur, RapidAPI'nin
└─────────┬──────────┘     varlığından haberdar değildir
          │ IHotelService
          ▼
┌───────────────────────────┐
│ HotelCoreRapid.BusinessLayer│  ← HotelService (HttpClient ile RapidAPI çağrıları)
│ (Business Logic)            │     HotelMapper (ham JSON → temiz DTO dönüşümü)
└─────────┬────────────────┘
          │
          ▼
┌───────────────────┐
│  HotelCore.DtoLayer │  ← BookingDtos (temiz, uygulamaya özel modeller)
│  (DTO)              │     External (RapidAPI'nin ham JSON şekline birebir uyan modeller)
└───────────────────┘
          │
          ▼
   RapidAPI — Booking.com (booking-com15.p.rapidapi.com)
```

**Bağımlılık yönü:** `WebUI → BusinessLayer → DtoLayer`. `DtoLayer` hiçbir projeye bağımlı değildir (en alt katman). Bu sayede RapidAPI'nin JSON şekli değişirse ya da sağlayıcı değiştirilirse, sadece `BusinessLayer` içindeki mapper/servis kodları güncellenir; Controller ve View'lara hiç dokunulmaz.

### Neden iki ayrı model katmanı var (External vs. DTO)?

- **External modeller** (`DtoLayer/External/`): RapidAPI'nin döndürdüğü ham JSON'a birebir karşılık gelir (`snake_case` ya da `camelCase` alan adları, kullanılmayan onlarca alan dahil). Bu modeller **sadece deserialization** için var, Controller/View bunları asla görmez.
- **Temiz DTO'lar** (`DtoLayer/BookingDtos/`): Uygulamanın kendi ihtiyacına göre tasarlanmış, sade ve anlamlı modeller. View'lar sadece bunları kullanır.
- Aradaki dönüşüm **`HotelMapper`** (Business Layer) içinde yapılır.

## Proje Yapısı

```
HotelCore.sln
├── HotelCore.WebUI
│   ├── Controllers/
│   │   ├── HomeController.cs        → Anasayfa (hero + arama formu)
│   │   └── BookingController.cs     → Arama sonuçları + otel detay sayfası
│   ├── Views/
│   │   ├── Home/Index.cshtml        → Anasayfa
│   │   ├── Booking/Index.cshtml     → Sonuç listesi + filtreler + sayfalama
│   │   ├── Booking/Detail.cshtml    → Otel detay sayfası
│   │   └── Shared/_DashboardLayout.cshtml
│   ├── wwwroot/css/site.css
│   └── Program.cs                   → DI kaydı, middleware pipeline
│
├── HotelCoreRapid.BusinessLayer
│   ├── Abstract/
│   │   └── IHotelService.cs
│   ├── Concrete/
│   │   ├── HotelService.cs          → RapidAPI çağrıları
│   │   ├── HotelMapper.cs           → Ham JSON → DTO dönüşümü
│   │   └── CountryHelper.cs         → Ülke kodu → ülke adı (RegionInfo)
│
└── HotelCore.DtoLayer
    ├── BookingDtos/
    │   ├── HotelSearchDto.cs        → Arama formu girdisi
    │   ├── HotelListResultDto.cs    → Liste sonucu + HotelListItemDto + PriceDto
    │   ├── HotelListPageViewModel.cs
    │   ├── HotelDetailDto.cs        → Otel detay verisi
    │   ├── HotelReviewDto.cs        → Tek bir misafir yorumu
    │   └── HotelDetailPageViewModel.cs
    └── External/
        ├── BookingHotelSearchResponse.cs
        ├── BookingHotelDetailResponse.cs
        ├── BookingHotelPhotosResponse.cs
        ├── BookingHotelReviewsResponse.cs
        └── BookingHotelDescriptionResponse.cs
```

## Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Backend | ASP.NET Core MVC (.NET) |
| JSON işleme | Newtonsoft.Json |
| Dış veri kaynağı | RapidAPI — Booking.com (`booking-com15.p.rapidapi.com`) |
| Frontend (Anasayfa / Liste) | Kendi CSS'i (`site.css`, `dc-` prefix'li sınıflar) |
| Frontend (Detay sayfası) | Tailwind CSS (CDN) + Material Symbols |
| Harita | Google Maps Embed (iframe, API key gerektirmez) |
| Konfigürasyon/Gizli veri | ASP.NET Core User Secrets |

## RapidAPI Entegrasyonu

**Host:** `booking-com15.p.rapidapi.com`

Kullanılan endpoint'ler:

| Endpoint | Ne için kullanılıyor |
|---|---|
| `GET /api/v1/hotels/searchDestination` | Kullanıcının yazdığı şehir adından `dest_id` bulmak |
| `GET /api/v1/hotels/searchHotels` | `dest_id` + tarih + misafir bilgisiyle otel listesi çekmek |
| `GET /api/v1/hotels/getHotelDetails` | Tek bir otelin detaylı bilgisi (adres, fiyat, check-in/out, olanaklar özeti, koordinatlar) |
| `GET /api/v1/hotels/getHotelPhotos` | Otelin tüm fotoğraf galerisi |
| `GET /api/v1/hotels/getHotelReviews` | Misafir yorumları (yazar, puan, artı/eksi) |
| `GET /api/v1/hotels/getDescriptionAndInfo` | Genel otel açıklaması (paragraf metni) |

### API akışı (arama)

```
Kullanıcı "Roma" yazar
        │
        ▼
searchDestination(query="Roma") → dest_id bulunur (örn. -2092174)
        │
        ▼
searchHotels(dest_id, arrival_date, departure_date, adults, room_qty) → otel listesi
        │
        ▼
HotelMapper.ToResultDto() → HotelListResultDto → View'e gönderilir
```

### API akışı (detay)

```
Kullanıcı bir otel kartına tıklar (hotel_id ile)
        │
        ├── getHotelDetails(hotel_id, arrival_date, departure_date)  → temel bilgiler
        ├── getHotelPhotos(hotel_id)                                  → galeri
        ├── getHotelReviews(hotel_id)                                 → yorumlar
        └── getDescriptionAndInfo(hotel_id)                           → "Otel Hakkında" metni
        │
        ▼
HotelDetailPageViewModel → Booking/Detail.cshtml
```

## Kurulum

### 1. Gereksinimler

- .NET SDK (proje .NET 10 hedefliyor)
- Visual Studio 2022+ (veya `dotnet` CLI)
- RapidAPI hesabı ve **Booking.com (`booking-com15`)** API'sine abonelik (ücretsiz plan mevcut)

### 2. RapidAPI Key'i Ayarlama

Key'i **asla** koda hardcode etmeyin. User Secrets kullanın:

```bash
cd HotelCore.WebUI
dotnet user-secrets init
dotnet user-secrets set "RapidApi:Key" "SIZIN_RAPIDAPI_KEYINIZ"
```

Visual Studio'da alternatif: `HotelCore.WebUI` projesine sağ tık → **Manage User Secrets** → açılan `secrets.json`'a elle ekleyin:

```json
{
  "RapidApi": {
    "Key": "SIZIN_RAPIDAPI_KEYINIZ"
  }
}
```

### 3. Projeyi Çalıştırma

```bash
dotnet restore
dotnet build
dotnet run --project HotelCore.WebUI
```

Tarayıcıda `https://localhost:xxxx` adresine gidin.

## Sayfalar ve Akış

### 1. Anasayfa (`/` → `HomeController.Index`)

- Hero görseli + arama formu (Rota, Giriş/Çıkış tarihi, Yetişkin, Çocuk, Oda)
- "Neden [Marka]?" bölümü (Roma rakamlı, concierge-tarzı liste)
- CTA banner

Form submit edildiğinde `BookingController.Index`'e GET isteği gönderir.
<img width="1890" height="914" alt="Ekran görüntüsü 2026-07-21 233252" src="https://github.com/user-attachments/assets/9a75f02e-9761-45db-bb02-218c2d1a8a9e" />
<img width="1895" height="911" alt="Ekran görüntüsü 2026-07-21 233300" src="https://github.com/user-attachments/assets/813b4a0f-d52d-49c6-8aca-d8811422df4b" />
<img width="1128" height="251" alt="Ekran görüntüsü 2026-07-21 234516" src="https://github.com/user-attachments/assets/989baced-cb31-4a11-9c6f-60d3f24b5e61" />

### 2. Arama Sonuçları (`/Booking?destination=...` → `BookingController.Index`)

- Sol sidebar: fiyat aralığı, yıldız sayısı, minimum puan, sıralama filtreleri (form olarak, query string'e yansır)
- Sağda 6'şar otel gösteren kart grid'i + sayfalama
- Her kart: fotoğraf, puan rozeti, isim, şehir/ülke, yıldız, gecelik fiyat, "İncele" butonu

Filtreleme ve sayfalama **sunucu tarafında** (`BookingController.Index` içinde LINQ ile), API'den gelen tam listeyi süzerek yapılır.
<img width="1887" height="908" alt="Ekran görüntüsü 2026-07-21 234541" src="https://github.com/user-attachments/assets/65a7ea75-2917-4862-adf2-3fd2755f2467" />
<img width="1890" height="907" alt="Ekran görüntüsü 2026-07-21 234604" src="https://github.com/user-attachments/assets/f61371cf-d6ee-48df-ac4d-ef3ac9e8119e" />
<img width="1894" height="914" alt="Ekran görüntüsü 2026-07-21 234631" src="https://github.com/user-attachments/assets/6ff95765-48e2-40a2-b0f0-60050359ee1c" />
<img width="1892" height="919" alt="Ekran görüntüsü 2026-07-21 234648" src="https://github.com/user-attachments/assets/10c1c8bb-3daa-42b0-b74a-b83cc17c5f21" />

### 3. Otel Detayı (`/Booking/Detail/{id}` → `BookingController.Detail`)

- Fotoğraf galerisi + lightbox (tam ekran gezinme)
- Otel hakkında (kısaltılmış + "Devamını oku")
- Olanaklar grid'i
- Check-in / Check-out kutuları
- Misafir yorumları (yazar, tarih, puan, artı/eksi)
- Google Maps gömülü harita
- Sağ sidebar: puan özeti, tarih/misafir bilgisi, "Booking.com'da Gör" butonu
<img width="1891" height="915" alt="Ekran görüntüsü 2026-07-22 004652" src="https://github.com/user-attachments/assets/49901b62-621f-453b-9b4f-fa6986972c5d" />
<img width="1888" height="912" alt="Ekran görüntüsü 2026-07-22 004700" src="https://github.com/user-attachments/assets/94e0bc79-e64b-458f-b882-625661dc9ff6" />
<img width="1885" height="907" alt="Ekran görüntüsü 2026-07-22 004707" src="https://github.com/user-attachments/assets/64e3f2e9-4143-4a12-a1dd-366bb0c7e7f8" />
<img width="1893" height="914" alt="Ekran görüntüsü 2026-07-22 004716" src="https://github.com/user-attachments/assets/6ac56145-95e3-4877-be53-70246bd8e581" />

## DTO Katmanı

### Girdi DTO'su

```csharp
public class HotelSearchDto
{
    public string Destination { get; set; }
    public string? DestId { get; set; }
    public DateOnly? CheckIn { get; set; }
    public DateOnly? CheckOut { get; set; }
    public int Adults { get; set; } = 2;
    public int Children { get; set; } = 0;
    public int Rooms { get; set; } = 2;
}
```

### Liste DTO'su

```csharp
public class HotelListItemDto
{
    public int HotelId { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
    public string CountryName { get; set; }
    public int StarRating { get; set; }
    public double ReviewScore { get; set; }
    public string ReviewScoreWord { get; set; }
    public PriceDto Price { get; set; }
    public string ThumbnailUrl { get; set; }
    // ...
}
```

### Detay DTO'su

```csharp
public class HotelDetailDto
{
    public string Name { get; set; }
    public string About { get; set; }
    public List<string> Photos { get; set; }
    public List<HotelFacilityDto> Facilities { get; set; }
    public string CheckInFrom { get; set; }
    public string CheckOutUntil { get; set; }
    public string BookingUrl { get; set; }
    // ...
}
```

## Bilinen Sınırlamalar

- **Adres bilgisi liste sayfasında yok.** `searchHotels` cevabı tam sokak adresi döndürmüyor; bu yüzden liste kartlarında sadece şehir/ülke gösterilir, tam adres yalnızca detay sayfasında (`getHotelDetails`) mevcuttur.
- **Otel açıklaması bazı oteller için boş gelebilir.** `getDescriptionAndInfo` her otel için dolu içerik döndürmüyor (özellikle daha az bilinen/küçük tesisler); bu durumda "Bu otel için açıklama bulunmuyor." mesajı gösterilir.
- **Çocuk yaşı bilgisi basitleştirildi.** API `children_age` (her çocuğun yaşı) parametresi bekliyor; form şu an sadece çocuk sayısı alıyor.
- **Filtreleme ve sayfalama, API'den gelen tek sayfalık sonuç üzerinde yapılıyor** (RapidAPI'nin kendi sayfalama/filtre parametreleri kullanılmıyor); büyük sonuç kümelerinde bu yaklaşım tüm veriyi kapsamayabilir.
- **Fiyatlar gerçek zamanlı ama para birimi/vergi kuralları basitleştirilmiştir**, nihai fiyat/rezervasyon her zaman Booking.com üzerinden teyit edilmelidir.

## Yol Haritası

- [ ] Çocuk yaşı girişini forma eklemek (`children_age` parametresi tam desteklenecek)
- [ ] Filtreleme/sıralamayı RapidAPI'nin kendi parametreleriyle (sunucu tarafında, tüm sonuç kümesi üzerinde) yapmak
- [ ] "Öne Çıkan Özellikler" (kahvaltı dahil, ücretsiz iptal vb.) bölümünü detay sayfasına eklemek
- [ ] Favoriye ekleme ("Kaydet") işlevselliği
- [ ] Kullanıcı hesabı / geçmiş aramalar

---

*Bu README, projenin RapidAPI (Booking.com) entegrasyonuyla ASP.NET Core MVC + Business Layer + DTO Layer mimarisinde geliştirilme sürecini yansıtır.*
