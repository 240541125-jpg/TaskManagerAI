# TaskManagerAI

Yapay zeka destekli proje ve görev takip sistemi. Nesne Tabanlı Programlama dersi dönem projesidir.

## Özellikler
- Proje ekleme, görev ekleme / düzenleme / silme / listeleme (CRUD)
- Girdi doğrulama ve anlamlı hata mesajları
- Google Gemini ile bir görevi otomatik alt görevlere bölme
- Görev durum dağılımı grafiği (DevExpress ChartControl)

## Teknolojiler
- C# / Windows Forms (.NET 8), Visual Studio 2026
- DevExpress WinForms (GridControl, ChartControl, XtraForm, LookUpEdit vb.)
- SQLite + Entity Framework Core 8
- Google Gemini API (HttpClient ile)

## Mimari
- `Entities`: BaseEntity, Kullanici, Proje, Gorev (kalıtım, kapsülleme)
- `Data`: AppDbContext, IRepository<T>, Repository<T>, GorevRepository
- `Services`: GorevService, ProjeService, IAiService, GeminiAiService
- `Forms`: Form1, GorevForm, ProjeForm, GrafikForm

## Çalıştırma
1. Visual Studio 2026 ile `TaskManagerAI.slnx` dosyasını aç.
2. DevExpress WinForms bileşenlerini kur (30 günlük deneme: devexpress.com/products/try).
3. Yapay zeka özelliği için bir Gemini API anahtarı al (aistudio.google.com) ve `GEMINI_API_KEY` adlı kullanıcı ortam değişkeni olarak kaydet. Visual Studio'yu yeniden başlat.
4. F5 ile çalıştır. Veritabanı (`taskmanager.db`) ilk açılışta otomatik oluşur.

> API anahtarı repoda tutulmaz, yalnızca ortam değişkeninden okunur.


## Uygulama Görüntüsü 
<img width="1280" height="720" alt="Ekran görüntüsü 2026-12-22 122601" src="https://github.com/user-attachments/assets/535b5109-6885-409d-a5f4-139776791cfc" />

