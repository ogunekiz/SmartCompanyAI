# SmartCompanyAI - Akıllı ERP ve Departman Bazlı Yapay Zeka Asistanı Mimarisi

SmartCompanyAI; geleneksel kurumsal kaynak planlama (ERP) verilerini, modern Büyük Dil Modelleri (LLM) ve fonksiyon tetikleme (**Function Calling / Tool Calling**) mekanizmalarıyla birleştiren, departman bazlı bağımsız yapay zeka ajanlarına (**Agentic LLM**) sahip uçtan uca akıllı bir kurumsal yönetim platformudur.

Proje; kurumsal veritabanındaki verileri (Müşteri İlişkileri, Envanter/Stok, 2020'den Günümüze Finansal Raporlar) güvenli, izole ve soyutlanmış bir şekilde yapay zekaya birer araç (**Tool**) olarak sunar. Kullanıcı arayüzdeki sol menüden hangi departmanı seçerse, sistem ilgili .NET 8 Controller'ı üzerinden sadece o departmana yetkilendirilmiş bir Yapay Zeka Ajanı (**AIAgent**) ayağa kaldırır.

Örnek olarak; Müşteri İlişkileri, Stok / Ürün Takip ve Finans & Kar-Zarar ekranları aşağıdaki gibidir.

<img width="945" height="457" alt="image" src="https://github.com/user-attachments/assets/2c2b9dbd-4b0e-45f4-817b-810e38e28137" />

<img width="945" height="457" alt="image" src="https://github.com/user-attachments/assets/57de49e6-d015-4598-9485-90add3a6b47a" />

<img width="945" height="456" alt="image" src="https://github.com/user-attachments/assets/6d33d7b4-761a-471d-af1b-19ece623faf9" />

---

## 🏗 Uygulanan Mimari ve Tasarım Kalıpları (Design Patterns)

1. **Agentic LLM & Tool Calling (AIFunctionFactory):** Büyük dil modelleri doğrudan veritabanına erişmez. Bunun yerine .NET tarafında yazılan C# metotları `AIFunctionFactory.Create` ile yapay zekaya birer yetenek (`Tool`) olarak tanıtılır. LLM, kullanıcı sorusunu analiz ederek arka planda hangi fonksiyonu hangi parametrelerle çağıracağına kendisi karar verir (**Function Calling**).
2. **Departman Bazlı Rol İzolasyonu (Cross-Agent Security):** Her departman (`Customer`, `Product`, `Financial`) kendi Controller ve Servis katmanına sahiptir. Müşteri asistanına sadece müşteri fonksiyonları enjekte edilmiştir; bu sayede finansal verilere erişmesi engellenerek kurumsal veri güvenliği ve yetki sınırlandırması sağlanır.
3. **Dependency Inversion & Loose Coupling (Gevşek Bağlılık):** Tüm tool servisleri birer arayüz (`ICustomerToolService`, `IProductToolService`, `IFinancialToolService`) arkasına alınmış ve .NET IoC Container'a `AddScoped` olarak kaydedilmiştir. Controller sınıfları somut sınıflara değil, soyut arayüzlere bağımlıdır.
4. **Base Controller Örüntüsü:** `GetChatClient()` gibi ortak LLM yapılandırma lojikleri `BaseApiController` içinde toplanarak kod tekrarı önlenmiş ve **DRY (Don't Repeat Yourself)** prensibi uygulanmıştır.
5. **Automated Database Seeding (DbInitializer):** Docker container ilk ayağa kalktığında, 2020 yılından 2026 yılına kadar uzanan, enflasyon ve büyüme trendine sahip gerçekçi finansal ciro/gider verileri simüle edilerek SQL Server'a otomatik olarak basılır.

---

## 🛠 Kullanılan Teknolojiler

### Back-End (.NET 8 Web API)
* **.NET 8 Core Web API:** Yüksek performanslı, ölçeklenebilir ve cross-platform backend mimarisi.
* **Microsoft.Extensions.AI & Microsoft.Extensions.AI.Ollama:** Microsoft'un yeni standart yapay zeka ve ajan abstraction kütüphaneleri.
* **OpenAI SDK & Azure AI Inference:** Hem yerel hem de bulut LLM sağlayıcılarıyla OpenAI uyumlu (OpenAI-compatible) iletişim.
* **Entity Framework Core (EF Core):** SQL Server ile veri tabanı yönetimini sağlayan ORM aracı.
* **Docker & Docker Compose:** Veritabanı ve local yapay zeka container'larının taşınabilir yönetimi.

### Front-End (Angular)
* **Angular (v20):** Bileşen bazlı (Component-based), hızlı ve dinamik Single Page Application (SPA) arayüzü.
* **RxJS:** API isteklerinin asenkron ve reaktif yönetimi.
* **Tailwind CSS / Custom Grid:** Esnek ve modern sol menülü (Sidebar) ERP arayüz tasarımı.

---

## ⚙️ İstek Akışı ve Çalışma Mantığı



1. Angular Arayüzünden seçilen moda göre (`customer`, `product` veya `financial`) backend'deki ilgili Controller'a istek atılır.
2. `BaseApiController`'dan kalıtım alan Controller, `GetChatClient()` metodu yardımıyla `appsettings.json` ayarlarını okur ve ilgili LLM (Ollama veya GitHub Models) istemcisini hazırlar.
3. Microsoft'un `AsAIAgent` yapısı ile ilgili servisin metotları (`GetCustomerOrderSummaryToday` vb.) ajana araç (tool) olarak bağlanır.
4. LLM gelen soruyu anlar, eğer veri gerekiyorsa ilgili aracı tetikler, EF Core üzerinden SQL Server'dan canlı veriyi çeker ve kullanıcıya anlamlı bir Türkçe cümle halinde yanıt döner.

---

## 🚀 Kurulum ve Çalıştırma Talimatları

### 1. Ön Gereksinimler
Makinenizde **Docker Desktop**, **.NET 8 SDK** ve **Node.js (Angular CLI)** kurulu olmalıdır.

### 2. Alt Yapının Docker ile Ayağa Kaldırılması (SQL Server & Ollama)
Projenin kök dizininde bulunan ve altyapıyı barındıran `docker-compose.yml` dosyasının olduğu yerde terminali açın ve şu komutu çalıştırın:
```bash
docker compose up -d
```
Bu komut SQL Server'ı ve arka planda local LLM çalıştıracak Ollama container'ını ayağa kaldırır.

3. Local LLM Modelinin İndirilmesi (Ollama)

Eğer sistemi yerel yapay zeka ile çalıştıracaksanız, Ollama container'ı içine girerek hafif ve güçlü bir model olan qwen2.5:1.5b veya llama3.2 modelini çekmeniz gerekir:

```bash
docker exec -it smartcompany_ollama ollama run qwen2.5:1.5b
```

4. Back-End Yapılandırması (appsettings.json)

WebAPI projesindeki appsettings.json dosyasını açarak hangi modu kullanacağınızı seçin. OpenAI uyumlu endpoint mimarisi için url sonlarına /v1 eklenmiştir:

```bash
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=SmartCompanyAiDb;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;"
  },
  "AIConfig": {
    "UseLocalLLM": true, 
    "LocalLLM": {
      "Endpoint": "http://localhost:11434/v1",
      "Model": "qwen2.5:1.5b"
    },
    "GitHubModels": {
      "Token": "YOUR_GITHUB_TOKEN",
      "Model": "gpt-4o",
      "Endpoint": "[https://models.github.ai/inference/v1](https://models.github.ai/inference/v1)"
    }
  }
}
```

5. Back-End Projesinin Başlatılması

```bash
cd SmartCompanyAI.WebAPI
dotnet restore
dotnet run
```

Backend varsayılan olarak http://localhost:5123 portundan ayağa kalkacaktır.

6. Front-End (Angular) Projesinin Başlatılması

chat.service.ts dosyasındaki baseApiUrl değerinin backend portunuzla (http://localhost:5123/api) eşleştiğinden emin olun. Ardından:

```bash
cd SmartCompanyAI.UI
npm install
ng serve
```

Tarayıcınızdan http://localhost:4200 adresine giderek uygulamayı kullanmaya başlayabilirsiniz.

🧪 Örnek Test Senaryoları ve Sorular

Uygulama açıldığında sol menüden ilgili departmanı seçerek aşağıdaki canlı veri analizlerini yapabilirsiniz:

    Müşteri İlişkileri Modu: "Ahmet Yılmaz 1 isimli müşterimizin bugün sisteme girilmiş bir siparişi var mı, varsa ne kadar?"

    Stok / Ürün Takip Modu: "Depomuzda 'Ofis Koltuğu' ürünü için güncel stok durumu ve birim fiyatı nedir?"

    Finans & Kar-Zarar Modu (Trend Analizi): "Şirket olarak 2022 yılı net kârımız ile 2025 yılı net kârımızı kıyaslayıp bana yüzde kaç büyüdüğümüzü hesaplar mısın?"

    Güvenlik / Sınır Testi: Müşteri İlişkileri modundayken "Şirketin 2025 yılı toplam cirosunu söyler misin?" diye sorun. Müşteri ajanının finans yetkisi (tool'u) olmadığı için bilgi vermeyi reddettiğini göreceksiniz.
    
