# 🌟 AI Destekli Çok Dilli Kurumsal Web Platformu  

Bu proje, yapay zeka ile güçlendirilmiş, çok dilli destek sunan, dinamik içerik yönetimine sahip bir kurumsal web çözümüdür.  
AI servisleri ile zenginleştirilmiş mimarisi sayesinde hem kullanıcı dostu hem de yönetici odaklı bir yapı sunar.  

---

## 📍 Proje Hakkında  
Bu platform, kurumsal ihtiyaçlara yönelik olarak geliştirilmiş; görsel ve metinsel içerikleri yapay zeka aracılığıyla üretebilen, yönetilebilir ve çok dilli destekli bir web altyapısıdır.  

Kullanıcılar içerik girerek **AI tabanlı görsel üretebilir**, admin panelden **dinamik veri girişi** sağlayabilir ve sistem çok dilli içerikleri otomatik yönlendirme ve kaynak dosyaları ile sunar.  

---

## 🛠️ Kullanılan Teknolojiler ve Araçlar  

| Teknoloji / Araç               | Açıklama |
|--------------------------------|----------|
| **ASP.NET MVC 5**              | Katmanlı mimari ile geliştirilmiş web yapısı |
| **Entity Framework (DbFirst)** | Mevcut veritabanı üzerinden güçlü modelleme |
| **OpenRouterModel (openai/gpt-4o-mini)** | AI ile otomatik içerik & soru üretimi |
| **HuggingFaceModel (black-forest-labs/FLUX.1-dev)** | Yapay zeka ile görsel üretimi |
| **.resx Resource Files**       | Türkçe & İngilizce içerik yönetimi |
| **Özel Routing + Content Tables** | İngilizce için sayfa bazlı esnek dil yönetimi |
| **Bootstrap 5 + FontAwesome**  | Modern ve mobil uyumlu kullanıcı arayüzü |
| **Razor View Engine**          | Dinamik sayfa render işlemleri |

---

## 🤖 Yapay Zeka Entegrasyonları  
- 🧠 **FAQ (Sık Sorulan Sorular) üretimi**: OpenRouterModel (openai/gpt-4o-mini) ile otomatik içerik oluşturma  
- 🖼️ **Görsel üretimi**: HuggingFaceModel (black-forest-labs/FLUX.1-dev) ile kullanıcı girdisinden AI tabanlı görsel üretimi  

---

## 🌍 Çok Dilli Mimari  

- **Türkçe & Fransızca**:  
  `.resx` dosyaları ile klasik kaynak dosya yönetimi, `Global.asax` üzerinden kültür ayarı  

- **İngilizce**:  
  `/en/*` URL segmentleri ile özel yönlendirme ve içerik tabloları üzerinden sayfa bazlı kontrol  
  İngilizce içerikler admin panelden ayrı tablo yapıları ile yönetilebilmektedir.  

---

## 🎯 Admin Panel Yetkinlikleri  
- 🔐 Rol bazlı erişim yapısı  
- 📝 Sayfa içeriklerini CRUD işlemleri ile yönetebilme  
- 🌐 Çok dilli sayfa içerik ekleme desteği  
- 📁 Görsel yönetimi, AI prompt kayıtları, loglama vb.  

---

## 🧠 Bu Projeden Öğrendiklerim  
✅ API & AI entegrasyonlarını gerçek senaryolarda uygulama  
✅ Dinamik ve çok dilli sistem kurulumunda profesyonel yapı oluşturma  
✅ Clean code prensiplerine uygun modüler yapı kurma  
✅ Katmanlı mimari ve DbFirst ile kurumsal proje geliştirme deneyimi  

🎓 Teorik bilginin pratiğe dönüştüğü, yapay zeka ve yazılım mimarisiyle zenginleştirilmiş gerçek bir proje deneyimi oldu.  

## 🖼️ Uygulama Ekran Görüntüleri
### 👤 Admin Paneli
<img width="1893" height="860" alt="Image" src="https://github.com/user-attachments/assets/230fd405-0e75-4355-9617-9f1e2f5d1b73" />

<img width="1893" height="856" alt="Image" src="https://github.com/user-attachments/assets/d42d1f7f-33bc-4d7a-b675-345ce2aa14dd" />

<img width="1876" height="817" alt="Image" src="https://github.com/user-attachments/assets/6f42ad12-8f6d-4198-9453-798040e778c5" />

<img width="1877" height="898" alt="Image" src="https://github.com/user-attachments/assets/4bc542ee-1b07-411c-9969-57b0ae497524" />

<img width="1887" height="858" alt="Image" src="https://github.com/user-attachments/assets/0c256d96-9bd8-4691-a64d-26cd596c1576" />

<img width="1883" height="858" alt="Image" src="https://github.com/user-attachments/assets/1c5b803c-30fe-4946-ba46-e1605daef03b" />

<img width="1882" height="855" alt="Image" src="https://github.com/user-attachments/assets/e922686e-8353-47bd-b9ce-9f8008121b01" />

### 💎 UI
<img width="1882" height="916" alt="Image" src="https://github.com/user-attachments/assets/d1fa3d3f-2788-4028-84cd-9f73d25b8d0b" />

<img width="1888" height="918" alt="Image" src="https://github.com/user-attachments/assets/aacb30d0-afd2-46d3-b129-2690db7070fd" />

<img width="1451" height="860" alt="Image" src="https://github.com/user-attachments/assets/588df073-13f6-4f1a-913a-7b23a3376a58" />

<img width="1336" height="843" alt="Image" src="https://github.com/user-attachments/assets/6d0fc02f-55e9-4076-815d-2c70fcf36f32" />

<img width="1183" height="842" alt="Image" src="https://github.com/user-attachments/assets/7998b2e7-ead5-4d45-bc9b-b08a352257f5" />

<img width="1882" height="912" alt="Image" src="https://github.com/user-attachments/assets/45d2eb72-a958-45b1-97ec-c50a2afde6df" />

<img width="1472" height="861" alt="Image" src="https://github.com/user-attachments/assets/8d54944c-1b45-4a84-8827-637d3efe4df3" />

<img width="1423" height="767" alt="Image" src="https://github.com/user-attachments/assets/789abcd8-ab79-4582-8f62-84e323e11d2a" />

<img width="1895" height="673" alt="Image" src="https://github.com/user-attachments/assets/ea7a1799-7a80-4053-8b89-6b773d12def4" />
