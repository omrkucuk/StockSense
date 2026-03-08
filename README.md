# StockSense — Stok Yönetim Sistemi

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-blue)
![React](https://img.shields.io/badge/React-18-61DAFB)
![TypeScript](https://img.shields.io/badge/TypeScript-5.0-3178C6)
![MSSQL](https://img.shields.io/badge/MSSQL-Server-CC2927)

**Onion Architecture** ve **CQRS** pattern'i ile geliştirilmiş, backend'de ASP.NET Core 8, frontend'de React + TypeScript kullanan full-stack bir stok yönetim sistemidir.

---

## Özellikler

- **Ürün Yönetimi** — SKU, barkod, kategori, tedarikçi ve kritik stok seviyesi ile ürün oluşturma, güncelleme ve soft-delete
- **Kategori Yönetimi** — Üst/alt kategori desteği ile hiyerarşik kategori yapısı
- **Tedarikçi Yönetimi** — Aktif/pasif durum takibi ile tedarikçi CRUD işlemleri
- **Depo Yönetimi** — Çoklu depo desteği; depo bazlı stok değeri ve ürün sayısı takibi
- **Stok Hareketleri** — Depolar arası stok giriş, çıkış, transfer ve düzeltme işlemlerinin kaydı
- **Satın Alma Talepleri** — Çok kalemli satın alma talebi oluşturma; onay/red akışı
- **Kritik Stok Bildirimi** — Kritik seviyenin altına düşen ürünler için otomatik e-posta bildirimi (Hangfire + MailKit)
- **Günlük Stok Özeti** — Her sabah 08:00'de planlı e-posta raporu
- **Dashboard** — Toplam stok değeri, kritik stok sayısı, aylık hareket grafiği ve en çok hareket eden ürünler
- **Kimlik Doğrulama** — Rol destekli JWT tabanlı giriş ve kayıt

---

## Teknoloji Stack'i

### Backend
| Teknoloji | Kullanım Amacı |
|---|---|
| ASP.NET Core 8 | Web API |
| Onion Architecture | Katmanlı proje yapısı |
| CQRS + MediatR | Command/Query ayrımı |
| Entity Framework Core | ORM, code-first migration |
| Dapper | Performans gerektiren sorgular için raw SQL |
| AutoMapper | Nesne dönüşümleri |
| FluentValidation | Request doğrulama pipeline'ı |
| JWT Bearer | Kimlik doğrulama ve yetkilendirme |
| Hangfire | Arka plan görevleri ve zamanlanmış işler |
| MailKit | SMTP e-posta servisi |
| Serilog | Yapılandırılmış loglama |

### Frontend
| Teknoloji | Kullanım Amacı |
|---|---|
| React 18 + TypeScript | UI framework |
| React Query | Sunucu state yönetimi ve önbellek |
| Redux Toolkit | İstemci state yönetimi (auth) |
| React Hook Form + Zod | Form yönetimi ve doğrulama |
| Tailwind CSS v4 | Stil |
| Recharts | Dashboard grafikleri |
| Axios | HTTP istemcisi |

### Veritabanı
- **MSSQL Server** — Soft delete pattern ile ilişkisel veritabanı

---

## Mimari
```
StockSense/
├── src/
│   ├── Core/
│   │   ├── StockSense.Domain          # Entity'ler, Interface'ler, Enum'lar, Exception'lar
│   │   └── StockSense.Application     # CQRS Handler'lar, DTO'lar, Validator'lar, Mapping'ler
│   └── External/
│       ├── StockSense.Infrastructure  # EF Core, Repository'ler, Servisler, Hangfire
│       └── StockSense.WebAPI          # Controller'lar, Middleware, Program.cs
```

### Temel Pattern'ler
- **Onion Architecture** — Bağımlılık akışı içe doğrudur; Domain katmanının dış bağımlılığı yoktur
- **CQRS + MediatR** — Command (yazma) ve Query (okuma) operasyonları ayrıdır; loglama ve doğrulama için pipeline behavior'lar kullanılır
- **Repository + Unit of Work** — Veri erişimi soyutlanmıştır; transaction yönetimi merkezi olarak yapılır
- **Soft Delete** — Kayıtlar fiziksel olarak silinmez; `IsDeleted` flag'i ve global query filter kullanılır
- **Global Exception Handling** — Merkezi middleware, domain exception'larını HTTP response'larına dönüştürür

---

## Kurulum

### Gereksinimler
- .NET 8 SDK
- Node.js 18+
- MSSQL Server

### Backend
```bash
cd StockSense
dotnet restore

# appsettings.json dosyasını bağlantı dizesi ve SMTP ayarlarıyla güncelleyin
dotnet ef database update --project StockSense.Infrastructure --startup-project StockSense.WebAPI
dotnet run --project StockSense.WebAPI
```

### Frontend
```bash
cd stocksense-client
npm install
# .env dosyası oluşturun: VITE_API_URL=https://localhost:7240/api
npm run dev
```

---

## Ekran Görüntüleri

## Login

![Login](assets/Login.png)

---

## Dashboard

![Dashboard](assets/Dashboard.png)

---

## Categories

![Categories](assets/Categories.png)
![Categories Form](assets/CategoriesForm.png)

---

## Products

![Products](assets/Products.png)
![Products Form](assets/ProductsForm.png)

---

## Purchase Request

![Purchase Request](assets/PurchaseRequest.png)
![Purchase Request Form](assets/PurchaseRequestForm.png)

---

## Stock Movements

![Stock Movements](assets/StockMovements.png)
![Stock Movements Form](assets/StockMovementsForm.png)

---

## Suppliers

![Suppliers](assets/Suppliers.png)
![Suppliers Form](assets/SuppliersForm.png)

---

## Warehouses

![Warehouses](assets/Warehouses.png)
![Warehouses Form](assets/WarehousesForm.png)

---

## Lisans
MIT
