# Yazılım Projesi Hata (Bug) ve Sürüm Takip Sistemi

AYZ201 Web Servisleri ve API dönem projesi.

**Müşteri problemi:** Test uzmanlarının yazılımda buldukları hataları kaydettiği, geliştiricilerin çözüm sürecini ve test geri bildirimlerini canlı yürüttüğü bir hata takip sistemi.

**Teknolojiler:** .NET 10, Scalar, PostgreSQL + EF Core, FluentValidation, Serilog, JWT + BCrypt, SignalR, React + Vite, Docker Compose.

---

## 1. Tasarım

### 1.1 Entity (Varlıklar ve İlişkiler)

Ana kayıt (1): **Bug**. Alt kayıtlar (N): **BugComment** (yorum, test geri bildirimi, hareket geçmişi).

```
Role 1─N User
Project 1─N Release
Project 1─N Bug 1─N BugComment
Release 1─N Bug   (FoundInRelease, FixedInRelease)
User    1─N Bug   (Reporter, Assignee)
User    1─N BugComment
```

| Varlık | Alanlar |
|---|---|
| Bug | Title, Description, StepsToReproduce, Environment, Severity, Status, ProjectId, FoundInReleaseId, FixedInReleaseId, ReporterId, AssigneeId, UpdatedAt |
| BugComment | BugId, AuthorId, Type (Comment / TestFeedback / StatusChange), Text |
| Project | Name, Code |
| Release | ProjectId, Version, Notes |
| User | FullName, Email, PasswordHash, RoleId |

### 1.2 Role (Roller ve Veri Sahipliği)

| İşlem | TESTER | DEVELOPER | ADMIN |
|---|:-:|:-:|:-:|
| Hataları görme | Yalnız kendi açtıkları | Hepsi | Hepsi |
| Hata kaydetme | ✓ | – | ✓ |
| Geliştirme adımları (başla, teste gönder, reddet) | – | Boştaki veya kendine atanmış | ✓ |
| Test kararı (kapat, yeniden aç) | Kendi hatasında | – | ✓ |
| Geliştirici atama | – | Yalnız kendine | ✓ |
| Sürüm ekleme | – | ✓ | ✓ |
| Proje ekleme, rol değiştirme | – | – | ✓ |

Kayıt olan herkes TESTER olur. Başkasının hatasını isteyen test uzmanı `404` alır (kaydın varlığı sızmaz).

### 1.3 State (Durum Akışı)

```
New ──► InProgress ──► ReadyForTest ──► Closed
 │          │              │
 │          │              └──► Reopened ──► InProgress
 └──────────┴──► Rejected ──► Closed | Reopened      (Reopened ──► Rejected da olabilir)
```

Engellenen geçişler: tabloda olmayan her geçiş `400` döner. Örneğin `New → Closed` yapılamaz (test edilmeden kapanmaz) ve `Closed` son durumdur.

### 1.4 Doğrulama ve İş Kuralları

**FluentValidation** (`Validators/Validators.cs`):
- Başlık 5-150, açıklama ve tekrarlama adımları 10-2000 karakter.
- Önem derecesi yalnız `Low, Medium, High, Critical`.
- Sürüm numarası `1.2.0` biçiminde; proje kodu 2-10 harf/rakam.
- Parola 8-64 karakter ve en az bir rakam; geçerli e-posta.

**Servis katmanı iş kuralları** (ihlalde `400`):
- Kapanmış hataya yorum eklenemez.
- Aynı projede aynı başlıklı açık hata ikinci kez kaydedilemez.
- Teste göndermek için çözüm sürümü zorunludur ve bulunduğu sürümden yeni olmalıdır.
- Reddetme ve yeniden açmada açıklama zorunludur.

### 1.5 Event (Canlı Olaylar)

Hub adresi: `/hubs/bugs`

| Olay | Ne zaman | Kime (grup) |
|---|---|---|
| `CommentAdded` | Yorum veya hareket eklendi | `bug-{id}` |
| `BugUpdated` | Durum veya atama değişti | `bug-{id}` |
| `BugCreated` | Yeni hata | `staff`, `user-{bildirenId}` |
| `BugListChanged` | Durum veya atama değişti | `staff`, `user-{bildirenId}` |

Bağlanan herkes `user-{id}` grubuna, geliştirici ve admin ayrıca `staff` grubuna girer. Detay ekranı `JoinBug(id)` ile odaya katılır; sunucu sahipliği denetler.

---

## 2. Çalıştırma

Gereken: Docker Desktop.

### İlk kurulum (yalnızca bir kez)

Veritabanı migration dosyaları üretilmelidir:

```bash
docker compose run --rm migration
```

`BugTracker.Api/Data/Migrations` klasörü oluşur. **Bu klasörü Git'e ekleyin**; teslimden sonra bu adım gerekmez.

### Başlatma

```bash
docker compose up --build
```

| Servis | Adres |
|---|---|
| Web arayüzü | http://localhost:3000 |
| Scalar | http://localhost:5000/scalar |

Demo hesapları (parola `Demo123!`): `admin@demo.com`, `developer@demo.com`, `tester@demo.com`

Scalar'da korumalı uçları denemek için `/api/auth/login` yanıtındaki token'ı `Authorization: Bearer <token>` başlığı olarak ekleyin.

### Docker dışında geliştirme

```bash
docker compose up -d db
cd BugTracker.Api && dotnet run                      # http://localhost:5000
cd bugtracker-web && npm install && npm run dev      # http://localhost:5173
```

### Canlı güncellemeyi denemek

Bir pencerede `tester`, gizli pencerede `developer` ile girin. Test uzmanı hata açınca geliştiricinin listesi; durum veya yorum değişince iki detay ekranı sayfa yenilemeden güncellenir.

---

## 3. Katmanlar

```
BugTracker.Api/
  Controllers/    HTTP isteklerini karşılar
  Services/       İş kuralları (BugWorkflow: durum makinesi)
  Repositories/   IGenericRepository<T>, EfGenericRepository<T>, EfBugRepository
  Data/           DbContext, DbSeeder, Migrations
  Entities/ Dtos/ Validators/ Middlewares/ Hubs/ Exceptions/
bugtracker-web/   React istemcisi
```

Akış: `Controller > Service > Repository > Data`. Entity sınıfları dışarı açılmaz.
