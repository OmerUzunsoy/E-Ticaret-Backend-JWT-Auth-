# 🛒 E-Ticaret Backend API (JWT Authentication)

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 9"/>
  <img src="https://img.shields.io/badge/JWT-Authentication-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white" alt="JWT"/>
  <img src="https://img.shields.io/badge/Entity_Framework-Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="EF Core"/>
  <img src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" alt="Swagger"/>
</p>

<p align="center">
  <b>ASP.NET Core Web API ile geliştirilmiş, JWT tabanlı güvenli e-ticaret backend sistemi</b>
</p>

---

## 📋 İçindekiler

- [Özellikler](#-özellikler)
- [Teknolojiler](#-teknolojiler)
- [Kurulum](#-kurulum)
- [API Endpoints](#-api-endpoints)
- [Kullanım Örnekleri](#-kullanım-örnekleri)
- [Proje Yapısı](#-proje-yapısı)
- [Güvenlik](#-güvenlik)

---

## ✨ Özellikler

| Özellik | Açıklama |
|---------|----------|
| 🔐 **JWT Authentication** | Güvenli token tabanlı kimlik doğrulama |
| 👤 **Kullanıcı Yönetimi** | Kayıt, giriş ve rol bazlı yetkilendirme |
| 🛍️ **Ürün Yönetimi** | CRUD operasyonları (Create, Read, Update, Delete) |
| 🔒 **Şifre Güvenliği** | BCrypt ile şifre hashleme |
| 📚 **Swagger UI** | Interaktif API dokümantasyonu |
| 🎭 **Rol Bazlı Erişim** | Admin ve User rolleri |

---

## 🛠 Teknolojiler

- **Framework:** ASP.NET Core 9.0
- **Authentication:** JWT Bearer Token
- **ORM:** Entity Framework Core (InMemory)
- **Password Hashing:** BCrypt.Net
- **API Documentation:** Swagger / OpenAPI
- **Language:** C# 12

---

## 🚀 Kurulum

### Gereksinimler
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Adımlar

```bash
# 1. Repoyu klonla
git clone https://github.com/OmerUzunsoy/E-Ticaret-Backend-JWT-Auth-.git

# 2. Proje klasörüne git
cd E-Ticaret-Backend-JWT-Auth-/ECommerceAPI

# 3. Bağımlılıkları yükle
dotnet restore

# 4. Uygulamayı çalıştır
dotnet run
```

### 🌐 Erişim
- **API:** http://localhost:5000
- **Swagger UI:** http://localhost:5000

### 🔑 Varsayılan Admin Hesabı
```
Kullanıcı Adı: admin
Şifre: admin123
```

---

## 📡 API Endpoints

### 🔓 Authentication (Kimlik Doğrulama)

| Method | Endpoint | Açıklama | Auth |
|--------|----------|----------|------|
| `POST` | `/api/auth/register` | Yeni kullanıcı kaydı | ❌ |
| `POST` | `/api/auth/login` | Giriş yap & Token al | ❌ |

### 📦 Products (Ürünler)

| Method | Endpoint | Açıklama | Auth |
|--------|----------|----------|------|
| `GET` | `/api/products` | Tüm ürünleri listele | ❌ |
| `GET` | `/api/products/{id}` | Tek ürün getir | ❌ |
| `POST` | `/api/products` | Yeni ürün ekle | ✅ Token |
| `PUT` | `/api/products/{id}` | Ürün güncelle | ✅ Token |
| `DELETE` | `/api/products/{id}` | Ürün sil | ✅ Admin |

---

## 💡 Kullanım Örnekleri

### 1️⃣ Kullanıcı Kaydı
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"kullanici","password":"sifre123"}'
```

### 2️⃣ Giriş Yap & Token Al
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

**Yanıt:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "role": "Admin",
  "expiration": "2025-11-29T12:00:00Z"
}
```

### 3️⃣ Ürünleri Listele (Token Gerekmez)
```bash
curl http://localhost:5000/api/products
```

### 4️⃣ Yeni Ürün Ekle (Token Gerekli)
```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {TOKEN}" \
  -d '{"name":"iPhone 16","price":74999.99,"stock":50}'
```

---

## 📁 Proje Yapısı

```
ECommerceAPI/
├── 📂 Controllers/
│   ├── AuthController.cs        # Kayıt & Giriş işlemleri
│   └── ProductsController.cs    # Ürün CRUD operasyonları
├── 📂 Data/
│   └── AppDbContext.cs          # Entity Framework DbContext
├── 📂 DTOs/
│   ├── AuthDtos.cs              # Login/Register DTO'ları
│   └── ProductDto.cs            # Ürün DTO
├── 📂 Models/
│   ├── User.cs                  # Kullanıcı Entity
│   └── Product.cs               # Ürün Entity
├── 📂 Services/
│   ├── IAuthService.cs          # Auth Interface
│   └── AuthService.cs           # JWT Token üretimi
├── Program.cs                   # Uygulama konfigürasyonu
└── appsettings.json             # JWT ayarları
```

---

## 🔐 Güvenlik

### JWT Token Yapısı
```
Header.Payload.Signature
```

### Token İçeriği (Payload)
- `NameIdentifier`: Kullanıcı ID
- `Name`: Kullanıcı adı
- `Role`: Kullanıcı rolü (Admin/User)
- `exp`: Token geçerlilik süresi

### Güvenlik Önlemleri
- ✅ Şifreler BCrypt ile hashlenir
- ✅ Token'lar 24 saat geçerlidir
- ✅ Hassas endpoint'ler `[Authorize]` ile korunur
- ✅ Admin işlemleri rol kontrolüyle sınırlandırılır

---

## 📊 Veritabanı Şeması

### User (Kullanıcı)
| Alan | Tip | Açıklama |
|------|-----|----------|
| Id | int | Primary Key |
| Username | string | Benzersiz kullanıcı adı |
| PasswordHash | string | BCrypt hash |
| Role | string | "Admin" veya "User" |
| CreatedAt | DateTime | Kayıt tarihi |

### Product (Ürün)
| Alan | Tip | Açıklama |
|------|-----|----------|
| Id | int | Primary Key |
| Name | string | Ürün adı |
| Price | decimal | Fiyat (TL) |
| Stock | int | Stok miktarı |
| CreatedAt | DateTime | Eklenme tarihi |

---

## 🧪 Test

Swagger UI üzerinden tüm endpoint'leri test edebilirsiniz:

1. http://localhost:5000 adresine gidin
2. `/api/auth/login` ile token alın
3. "Authorize" butonuna tıklayın
4. Token'ı girin
5. Korumalı endpoint'leri test edin

---

## 👨‍💻 Geliştirici

**Ömer Uzunsoy**

[![GitHub](https://img.shields.io/badge/GitHub-OmerUzunsoy-181717?style=flat-square&logo=github)](https://github.com/OmerUzunsoy)

---

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

---

<p align="center">
  ⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!
</p>
