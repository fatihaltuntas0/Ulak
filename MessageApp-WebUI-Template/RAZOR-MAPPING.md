# Razor eşleme notu

Bu şablon düz HTML'dir. Ortak bölümler HTML yorumlarıyla işaretlenmiştir. Her işaret çifti bir Razor dosyasına karşılık gelir:

| İşaret | Razor dosyası |
|---|---|
| `<!-- LAYOUT:_AppLayout START/END -->` | `Views/Shared/_AppLayout.cshtml` |
| `<!-- LAYOUT:_AppLayout BODY START/END -->` | Bu iki işaretin arası `@RenderBody()` olur. İçerik ilgili view'a taşınır |
| `<!-- LAYOUT:_AuthLayout ... -->` | `Views/Shared/_AuthLayout.cshtml` |
| `<!-- VIEWCOMPONENT:Sidebar -->` | `ViewComponents/SidebarViewComponent.cs` + `Views/Shared/Components/Sidebar/Default.cshtml` |
| `<!-- PARTIAL:_Alerts -->` | `Views/Shared/_Alerts.cshtml` (TempData["Success"] / ["Error"]) |
| `<!-- PARTIAL:_MessageFilters -->` | `Views/Mail/_MessageFilters.cshtml` (model: `MessageQuery`) |
| `<!-- PARTIAL:_MessageRow -->` | `Views/Mail/_MessageRow.cshtml` (model: liste DTO'su + klasör bilgisi) |
| `<!-- PARTIAL:_Pager -->` | `Views/Shared/_Pager.cshtml` (model: `PagedResult<T>` meta bilgisi) |
| `<!-- PARTIAL:_EmptyState -->` | `Views/Shared/_EmptyState.cshtml` |
| `<!-- PARTIAL:_ComposeForm -->` | `Views/Shared/_ComposeForm.cshtml` (Mail ve Drafts view'larının ikisi de kullandığı için Shared'da) |
| `<!-- PARTIAL:_ConfirmDeleteModal -->` | `Views/Shared/_ConfirmDeleteModal.cshtml` |
| `<!-- PARTIAL:_ReportModal -->` | `Views/Mail/_ReportModal.cshtml` |
| `<!-- PARTIAL:_RolesModal -->` | `Views/Admin/_RolesModal.cshtml` |

## Sayfa → view

| HTML | View | API |
|---|---|---|
| `mail/inbox.html`, `sent.html`, `drafts.html`, `starred.html`, `trash.html`, `category.html` | **Tek view:** `Views/Mail/Index.cshtml` (`folder` route değeri + `MessageQuery`) | `GET /api/messages` |
| `mail/empty.html` | `Index.cshtml` içinde `Items.Count == 0` durumu | — |
| `mail/message.html` | `Views/Mail/Detail.cshtml` | `GET /{id}`, ardından alıcıysa `PUT /{id}/read` |
| `mail/compose.html` | `Views/Mail/Compose.cshtml` | `POST /api/messages`, `POST /api/drafts` |
| `mail/draft-edit.html` | `Views/Drafts/Edit.cshtml` | `PUT /api/drafts/{id}`, `POST /{id}/send`, `DELETE /{id}` |
| `mail/reply.html` | `Views/Mail/Reply.cshtml` | `POST /api/messages/{id}/reply` |
| `mail/categories.html` | `Views/Categories/Index.cshtml` | `/api/categories` |
| `account/profile.html` | `Views/Profile/Index.cshtml` | `/api/profile`, `/password`, `/photo` |
| `auth/*.html` | `Views/Auth/*.cshtml` (Login, Register, ForgotPassword, ResetPassword, ConfirmEmail) | `/api/auth/*` |
| `admin/dashboard.html` | `Views/Admin/Dashboard.cshtml` | `GET /api/admin/stats` |
| `admin/users.html` | `Views/Admin/Users.cshtml` | `/api/admin/users` |
| `admin/reports.html`, `report-detail.html` | `Views/Admin/Reports.cshtml`, `ReportDetail.cshtml` | `/api/admin/reports` |
| `errors/404.html`, `error.html` | `Views/Shared/NotFound.cshtml`, `Error.cshtml` | — |

Klasör sayfalarının hepsi aynı liste yapısını kullanır. Bunun nedeni CLAUDE.md'deki "tek liste ucu" kararı: klasörler arasındaki farklar (Kime/Kimden, okundu durumu, geri yükleme butonları) `_MessageRow` içinde klasöre göre gösterilir.

## Aktarırken yapılacaklar

1. **`data-demo="true"` özniteliklerini sil.** Bu öznitelik, statik önizlemede formların gönderilmesini engellemek için konuldu.
2. **`<!-- @Html.AntiForgeryToken() -->` yorumları:** Global antiforgery filtresi ve `asp-action` kullanan `<form>` tag helper'ları token'ı zaten otomatik ekler. Yorumları silmen yeterli.
3. **`action="#"` ve `href="..."` değerlerini** `asp-controller` / `asp-action` / `asp-route-id` tag helper'larıyla değiştir. Silme ve çıkış işlemleri zaten POST formu olarak yazıldı (CLAUDE.md, Aşama 7).
4. **Taslak formundaki iki buton** (`intent=send` / `intent=save`): ya `asp-action` ile iki ayrı action'a bağla, ya da `formaction` kullan.
5. **Tarihler:** API'den UTC gelir. Görünümde `Europe/Istanbul` saatine çevir. Bugün ise `HH:mm`, dün ise "Dün", bu yıl ise `d MMM`, daha eskiyse `dd.MM.yyyy` formatında göster. `<time datetime>` özniteliğine UTC değeri yaz.
6. **Kategori renkleri:** `Category` modelinde renk alanı yok. CSS'te `.cat-0` … `.cat-5` sınıfları var; sınıf `cat-@((uint)category.Id.GetHashCode() % 6)` ile seçilir (`Math.Abs` kullanma, `int.MinValue` ile hata verir). İstersen bu noktaları tamamen kaldırabilirsin.
7. **Sidebar sayıları:** `GET /api/mailbox/counts` hata verirse ViewComponent sayıları gizler, menü yine görünür. "Yönetim" bölümü yalnızca `User.IsInRole("Admin")` ise gösterilir.
8. **Şikayet butonu:** Yalnızca kullanıcı mesajın alıcısıysa ve daha önce şikayet etmediyse göster. Formda yalnızca `Reason` var (`Spam`, `Harassment`, `Inappropriate`, `Fraud`, `Other`), çünkü `MessageReport` modelinde açıklama alanı yok. Açıklama istersen önce modele bir alan ekle.
11. **Filtreleri birleştirme:** Çipler (Okunmamış, Yıldızlı) mevcut sorgu parametrelerini korumalı. Gelişmiş filtre formu `IsRead`, `IsStarred` ve gizli `Search` alanlarını taşır; böylece tüm filtreler birlikte çalışır.
12. **Roller modalı:** Tek modal kullanılıyor; `app.js`, düğmedeki `data-name`, `data-action` ve `data-roles` değerlerini modala aktarır. Razor'da `data-action` değerini `Url.Action("Roles", "Admin", new { id })` ile ver.
13. **Bekleyen şikayet sayısı:** Sidebar'daki bu sayı `/api/mailbox/counts`'tan gelmez. Admin için ayrı bir kaynağa ihtiyaç var (örneğin `/api/admin/stats`); yoksa sayıyı gizle.
9. **Hata metinleri:** Login ve şifremi unuttum ekranlarındaki mesajlar yorum olarak bırakıldı. Kullanıcının var olup olmadığına bakılmaksızın hep aynı metin gösterilir.
10. **CDN:** Bootstrap 5.3.3 ve Bootstrap Icons 1.11.3 CDN'den yükleniyor. İstersen LibMan ile `wwwroot/lib` altına alabilirsin. `assets/app.css` ve `app.js` dosyaları `wwwroot/css` ve `wwwroot/js` klasörlerine gider.

## Tasarım tokenları (`app.css`)

| Token | Değer | Kullanım |
|---|---|---|
| `--ma-ink` | `#17233A` | Sidebar, başlıklar |
| `--ma-paper` | `#F3F5F9` | Sayfa arka planı |
| `--ma-air` | `#1D56B8` | Birincil eylem |
| `--ma-stamp` | `#C9283E` | Airmail şeridi, tehlike |
| `--ma-star` | `#B7791F` | Yıldız |

Fontlar: Bricolage Grotesque (başlık), IBM Plex Sans (metin), IBM Plex Mono (tarih ve sayılar).
