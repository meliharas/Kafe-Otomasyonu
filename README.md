# ☕ Cafe Management System (Kafe Otomasyon Sistemi)

Bu proje, işletmelerin sipariş ve mutfak süreçlerini optimize etmek amacıyla geliştirilmiş bulut tabanlı bir platformdur. Projede veri erişimi, iş mantığı ve sunum katmanları Çok Katmanlı Mimari prensiplerine uygun olarak ayrıştırılmıştır.

## 🚀 Öne Çıkan Teknik Özellikler

* **Gerçek Zamanlı (Real-Time) İletişim:** Garson paneli ile mutfak ekranı arasındaki anlık veri akışı, sayfa yenilenmesine gerek kalmadan **SignalR (WebSockets)** kütüphanesiyle gerçek zamanlı hale getirilmiştir.
* **Mimarî Yapı:** **Çok Katmanlı Mimari (N-Tier Architecture)** prensipleri kullanılarak modüler, sürdürülebilir ve temiz kod (Clean Code) standartlarında geliştirilmiştir.
* **Gelişmiş Raporlama Motoru:** Yönetim paneli için **LINQ ve Lambda Expressions** kullanılarak dinamik nakit/kart tahsilat raporlama motoru ve en çok satan ürün analiz algoritması entegre edilmiştir.
* **Bağımsız Terminal Desteği:** Uygulamanın yerel ağdaki (LAN) mobil cihaz ve tabletlerde bağımsız birer terminal olarak çalışabilmesi için **Kestrel sunucusu** üzerinde joker IP yapılandırması uygulanmıştır.

## 🛠️ Kullanılan Teknolojiler ve Araçlar

* **Backend / Framework:** .NET Core MVC, Entity Framework Core
* **Real-Time:** SignalR (WebSockets)
* **Veritabanı:** SQL Server (T-SQL), LINQ
* **Frontend:** Bootstrap, JavaScript, HTML5, CSS3
* **Versiyon Kontrol:** Git / GitHub

## 📂 Proje Katman Yapısı
* **Presentation Layer (MVC):** Kullanıcı arayüzleri, garson ve mutfak panelleri.
* **Business Logic Layer (BLL):** İş kuralları, doğrulama süreçleri ve raporlama algoritmaları.
* **Data Access Layer (DAL):** Veritabanı bağlantıları, EF Core Context ve CRUD operasyonları.
