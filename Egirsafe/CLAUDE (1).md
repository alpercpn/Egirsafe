# EğirSafe - Sürdürebilir Turizm Gamification Platformu

Sen uzman bir .NET MAUI geliştiricisisin. "EğirSafe" adlı mobil uygulamayı Visual Studio 2022'de .NET MAUI (C#) kullanarak geliştirmeme yardım edeceksin.

---

## 📱 PROJE HAKKINDA

### Genel Konsept
EğirSafe, Göller Yöresi'nde (Eğirdir, Kovada, Gölcük, Salda vb.) sürdürebilir turizmi teşvik eden gamification tabanlı bir mobil platformdur. "Eğirdir'i Koru" (Eğir + Safe) mottosuyla çevresel koruma ve akıllı turizm yönetimini birleştirir.

### Ana Sorunlar
1. **Dengesiz turist dağılımı**: Eğirdir Gölü aşırı yüklü (%87 kapasite), diğer göller boş (Kovada %34, Gölcük %23)
2. **Çevre kirliliği**: Turistler çöp bırakıyor, plastik atık artıyor
3. **Sürdürebilirlik bilinci eksik**: Yerel üreticiler gelirden yeterince faydalanmıyor
4. **Davranış değişikliği yok**: Sürdürebilir turizm davranışları teşvik edilmiyor

### Çözüm
- **GPS tabanlı check-in** (QR kod YOK - önemli!)
- **Gamification**: Puan, rozet, seviye sistemi
- **Akıllı yönlendirme**: Az yoğun yerlere bonus puan
- **Çöp toplama ödüllendirme**: Fotoğraf + moderatör onayı
- **Karbon ayak izi takibi**
- **Puan ile indirim kuponu** sistemi

---

## 🎯 ANA ÖZELLİKLER

### 1. GPS TABANLI CHECK-IN SİSTEMİ

**ÖNEMLİ: QR KOD KULLANILMAYACAK!**

#### Çalışma Prensibi:
- Kullanıcı bir göl/doğa noktasına **100 metre içine** girince check-in yapabilir
- GPS ile otomatik konum doğrulaması (Haversine formülü)
- Günde **aynı noktaya 1 kez** check-in
- Puan kazanma: **+10 ile +40 arası** (yoğunluğa göre)

#### Geofencing (Sanal Çit):
- Her check-in noktası için **500m yarıçapında geofence**
- Kullanıcı 500m içine girince: **"Yaklaşıyorsun!"** bildirimi
- 100m içine girince: **"Check-in yapabilirsin!"** bildirimi
- Check-in yapmadan çıkarsa: **"Unutma!"** hatırlatması

#### Doğrulama Kuralları:
```
✅ Mesafe < 100m olmalı
✅ Aynı noktaya günde 1 kez
✅ Hız kontrolü (GPS fake önleme): Son check-in'den bu yana mesafe/süre mantıklı olmalı
✅ Günlük max 10 farklı check-in (spam önleme)
```

#### Bildirim Örnekleri:
- **500m mesafede**: "🌊 Eğirdir Gölü yakınındasın! Biraz daha yaklaş."
- **100m mesafede**: "✅ Check-in yapabilirsin! +25 puan kazan!"
- **Çıkış**: "👋 Check-in yapmayı unuttun mu?"

#### Mesafe Hesaplama (Haversine):
```csharp
// Haversine formülü ile GPS mesafe hesaplama
private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
{
    const double R = 6371000; // Dünya yarıçapı (metre)
    
    double dLat = ToRadians(lat2 - lat1);
    double dLon = ToRadians(lon2 - lon1);
    
    double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
               Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
               Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
               
    double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    
    return R * c; // metre cinsinden
}

private double ToRadians(double degrees)
{
    return degrees * Math.PI / 180.0;
}
```

---

### 2. ÇÖP TOPLAMA DOĞRULAMA SİSTEMİ

**3 SEVİYELİ DOĞRULAMA:**

#### Seviye 1: Fotoğraf + Manuel Moderatör Onayı (İlk Aşama)
```
Kullanıcı Akışı:
1. "Çöp Topla" butonuna bas
2. Kamerayı aç veya galeriden fotoğraf seç
3. Topladığı çöpün fotoğrafını çek
4. Opsiyonel: Açıklama ekle ("3 plastik şişe topladım")
5. GPS konumu otomatik eklenir
6. Tahmini miktar seç: Küçük/Orta/Büyük
7. Gönder

Backend İşlemi:
- Fotoğraf + konum + zaman damgası + hash kaydedilir
- Status: "Pending" (Bekliyor)
- Moderatör kuyruğuna düşer
- 2 farklı moderatör onaylamalı
- Onaylanınca:
  * Status: "Approved"
  * Puan eklenir
  * Kullanıcıya bildirim

Hile Önleme:
✅ Aynı fotoğraf 2 kez kullanılamaz (SHA256 hash kontrolü)
✅ Aynı GPS konumundan günde max 3 çöp bildirimi
✅ Şüpheli davranış flagleniyor → Detaylı manuel kontrol
```

#### Seviye 2: Organize Etkinlik Check-In (Yüksek Güvenilirlik)
```
Etkinlik Mekanizması:
- Belediye/STK temizlik etkinliği oluşturur
- Etkinliğe özel GPS koordinatları + zaman dilimi
- Katılımcılar etkinliğe check-in yapar
- Etkinlik sonunda:
  * Organizatör toplam çöp miktarını girer (örn: 200 kg)
  * Sistem 50 katılımcıya eşit dağıtır (her biri 4 kg kredisi)
  * Otomatik onay + bonus puan (+80 puan doğrulanmış etkinlik)

Avantajlar:
✅ Toplu doğrulama (moderatör yükü az)
✅ Topluluk oluşturma
✅ Yüksek güvenilirlik
✅ Sosyal aktivite teşviki
```

#### Seviye 3: AI Görüntü Tanıma (Gelecek - Opsiyonel)
```
Teknoloji Stack:
- Azure Cognitive Services Custom Vision
- veya TensorFlow Lite model (.NET MAUI ile)

Çalışma Prensibi:
1. Kullanıcı fotoğraf yükler
2. AI modeli analiz eder:
   - Çöp tespit edildi mi? (true/false)
   - Confidence score (0.0-1.0)
   - Çöp türü: plastic, glass, metal, organic
   - Miktar tahmini: small, medium, large
3. Karar:
   * Confidence > 0.85 → Otomatik onay
   * Confidence 0.60-0.85 → Moderatöre düşer
   * Confidence < 0.60 → Red

Örnek Response:
{
  "wasteDetected": true,
  "confidence": 0.92,
  "types": ["plastic_bottle", "plastic_bag"],
  "estimatedSize": "medium",
  "autoApproved": true,
  "pointsEarned": 50
}
```

---

### 3. GAMİFİCATION SİSTEMİ

#### Puan Kazanma Tablosu:
```
📍 CHECK-IN:
- Göl ziyareti (normal yoğunluk): +25 puan
- İlk defa ziyaret edilen yer: +%50 bonus
- Az yoğun yer bonusu (<40% kapasite): +%60 bonus
  Örnek: Kovada Gölü 25 × 1.6 = 40 puan

♻️ ÇÖP TOPLAMA:
- Küçük (0-1 kg): +25 puan
- Orta (1-3 kg): +50 puan
- Büyük (3+ kg): +100 puan
- Etkinlik katılımı: +80 puan (bonus)

🌱 YEREL ALIŞVERIS:
- Organik üretici: +20 puan
- Kooperatif: +15 puan
- Sertifikalı işletme: +25 puan

🚴 SÜRDÜREBİLİR ULAŞIM:
- Toplu taşıma: +15 puan
- Bisiklet: +25 puan
- Yürüyüş: +10 puan

🌳 ETKİNLİKLER:
- Ağaç dikimi: +100 puan
- Göl temizliği: +80 puan
- Eğitim semineri: +40 puan
```

#### Seviye Sistemi:
```
Seviye 1: Keşfedici       (0-100 puan)
Seviye 2: Gezgin          (100-300 puan)
Seviye 3: Aktivist        (300-600 puan)
Seviye 4: Koruyucu        (600-1000 puan)
Seviye 5: Efsane          (1000-2000 puan)
Seviye 6: Eğirdir Kahramanı (2000+ puan)
```

#### Rozet Sistemi:
```
🌸 GÜL KORUYUCUSU
   └─ Koşul: 5 yerel üreticiyi destekle

💧 SU DOSTU
   └─ Koşul: 4 farklı gölü ziyaret et

🌱 YEŞİL GEZGİN
   └─ Koşul: 500 puan topla

♻️ ÇEVRE ŞAMPIYONU
   └─ Koşul: 10 kg çöp topla

🚴 KARBON SIFIR
   └─ Koşul: 7 gün üst üste araç kullanma

🏆 EFSANE
   └─ Koşul: 2000 puan + tüm diğer rozetler

🌊 EĞİRDİR KORUYUCUSU (Özel)
   └─ Koşul: Eğirdir'de 10 kez temizlik etkinliğine katıl
```

#### Günlük Görevler:
```
Her gün saat 00:00'da sıfırlanan görevler:

✅ 1 check-in yap → +10 puan
⬜ 1 kg çöp topla → +50 puan
⬜ Yerel alışveriş yap → +20 puan
⬜ Arkadaşını davet et → +30 puan

Tüm görevler tamamlanırsa:
🎁 BONUS: +50 puan ekstra
```

---

### 4. AKILLI YÖNLENDİRME ALGORİTMASI

#### Kalabalık Yönetimi:
```
Anlık Yoğunluk Hesaplama:
- Son 24 saatteki check-in sayısı / Beklenen kapasite
- Eğirdir: 450 check-in / 500 kapasite = %90 → KIRMIZI
- Kovada: 35 check-in / 100 kapasite = %35 → YEŞİL
- Gölcük: 18 check-in / 80 kapasite = %22 → YEŞİL
- Salda: 120 check-in / 200 kapasite = %60 → SARI

Bonus Puan Formülü:
IF yoğunluk < %40:
   multiplier = 1.6  (örn: 25 puan → 40 puan)
ELSE IF yoğunluk < %60:
   multiplier = 1.2  (örn: 25 puan → 30 puan)
ELSE:
   multiplier = 1.0  (sadece base puan)

finalPoints = basePoints × multiplier
```

#### Öneri Algoritması (Kullanıcıya 3 Yer Öner):
```
Adımlar:
1. Kullanıcının ziyaret ETMEDİĞİ yerleri filtrele
2. Her yer için skor hesapla:
   
   score = (100 - yoğunluk%) × 0.4
         + (5.0 - mesafe_km) × 0.3
         + (puan / 10) × 0.3
   
   Örnek (Kovada):
   score = (100 - 34) × 0.4 = 26.4
         + (5.0 - 15/5) × 0.3 = 0.6
         + (40 / 10) × 0.3 = 1.2
         = 28.2

3. Skora göre sırala (yüksekten düşüğe)
4. İlk 3'ü göster
```

---

### 5. KARBON AYAK İZİ TAKİBİ

#### Hesaplama Formülleri:
```
ULAŞIM:
- Özel araç (benzinli): 120 g CO₂/km
- Otobüs: 40 g CO₂/km
- Bisiklet/Yürüyüş: 0 g CO₂/km

ÇÖP TOPLAMA:
- 1 kg plastik geri dönüşüm = -1.2 kg CO₂ tasarrufu
- 1 kg cam = -0.3 kg CO₂
- 1 kg genel atık = -0.8 kg CO₂

YEREL ÜRÜN:
- Yerel alışveriş (nakliye azalması) = -0.5 kg CO₂/ürün

Kullanıcı Dashboard Örneği:
"Bu ay sen:
 🚗 45 km araç kullandın → +5.4 kg CO₂
 🚴 12 km bisiklet → 0 kg
 ♻️ 3.5 kg çöp topladın → -4.2 kg CO₂
 🌱 5 yerel ürün aldın → -2.5 kg CO₂
 ─────────────────────────
 NET: -1.3 kg CO₂ tasarrufu! 🎉
 Ortalamadan %140 daha iyi!"
```

---

## 📱 UYGULAMA SAYFALARI & UI

### 1. Ana Sayfa (MainPage.xaml)

```
Bileşenler (ScrollView içinde, üstten alta):

┌─────────────────────────────────────┐
│  👤        EğirSafe         🔔 (3)  │ ← Header
├─────────────────────────────────────┤
│                                     │
│  👋 Merhaba Alper!                  │
│  🎯 Seviye 3 - Aktivist             │
│                                     │
│  ┌───────────────────────────────┐ │
│  │ ⭐ 347 puan  |  🏅 5 rozet    │ │
│  │ ▓▓▓▓▓▓▓▓░░░░  73%             │ │
│  │ 153 puan → Seviye 4           │ │
│  └───────────────────────────────┘ │
│                                     │
├─────────────────────────────────────┤
│  🗺️ YAKININDA                      │
│                                     │
│  [Mini Harita - 200px yükseklik]    │
│  📍 Sen buradasın (mavi nokta)     │
│                                     │
│  Yakın Noktalar (Liste):            │
│  ┌─────────────────────────────┐   │
│  │ 🌊 Eğirdir Gölü             │   │
│  │ 📍 2.3 km                   │   │
│  │ +25 puan | ⚠️ %87 yoğun     │   │
│  │ [Yol Tarifi]                │   │
│  └─────────────────────────────┘   │
│                                     │
│  ┌─────────────────────────────┐   │
│  │ 🌊 Kovada Gölü              │   │
│  │ 📍 45 metre ✅              │   │
│  │ +40 puan 🔥 BONUS!         │   │
│  │ [CHECK-IN YAP] ← Yeşil     │   │
│  └─────────────────────────────┘   │
│                                     │
├─────────────────────────────────────┤
│  💡 ÖNERİLER                        │
│                                     │
│  [Yatay kaydırmalı kart listesi]    │
│                                     │
│  ┌─────────────────────┐           │
│  │ [Fotoğraf]          │           │
│  │ 🌊 Kovada Gölü      │           │
│  │ 15 km | +40 puan    │           │
│  │ ⭐⭐⭐⭐⭐          │           │
│  │ 🔥 Az yoğun!        │           │
│  └─────────────────────┘           │
│                                     │
├─────────────────────────────────────┤
│  ⚡ GÜNLÜK GÖREVLER                 │
│                                     │
│  ✅ Check-in yap (1/1) +10         │
│  ⬜ 1 kg çöp topla +50              │
│  ⬜ Yerel alışveriş +20             │
│  ⬜ Arkadaş davet et +30            │
│                                     │
├─────────────────────────────────────┤
│  🌱 SENİN ETKİN                     │
│                                     │
│  Bu ay sen:                         │
│  ♻️ 3.5 kg çöp topladın             │
│  🚴 12 km karbon sıfır yolculuk     │
│  🌳 -1.8 kg CO₂ tasarruf            │
│                                     │
├─────────────────────────────────────┤
│  🏆 LİDERBOARD (Bu Hafta)           │
│                                     │
│  1. 🥇 Ayşe K.     842 puan        │
│  2. 🥈 Mehmet Y.   756 puan        │
│  3. 🥉 Zeynep A.   689 puan        │
│  ...                                │
│  18. 😊 Sen        347 puan        │
│                                     │
│  [Tüm Sıralama]                    │
└─────────────────────────────────────┘

ALT MENÜ (Shell TabBar):
🏠 Ana  🗺️ Keşfet  📷 Çöp Topla  🎫 Pasaport  👤 Profil
```

**UI Özellikleri:**
- RefreshView (pull-to-refresh)
- Skeleton loader (yükleme sırasında)
- Shadow effects (kartlarda)
- Border radius: 12-16px
- Padding/Margin: 16dp grid system

---

### 2. Harita Sayfası (MapPage.xaml)

```
- Tam ekran Microsoft.Maui.Controls.Maps
- Kullanıcı konumu: Mavi nokta + nabız animasyonu
- Check-in noktaları (Pin'ler):
  * Yeşil pin + dış halka: 100m içinde (yapılabilir)
  * Sarı pin: 100-500m arası
  * Gri pin: 500m+ uzakta
  * Tik işaretli pin: Bugün check-in yapılmış

Pin'e Tıklanınca (Bottom Sheet):
┌─────────────────────────────────┐
│ 🌊 Eğirdir Gölü                 │
│ 📍 2.3 km uzakta                │
│ ⭐⭐⭐⭐⭐ (4.8)               │
│ +25 puan                        │
│ ⚠️ %87 yoğunluk (kalabalık)     │
│                                 │
│ [Yol Tarifi] [Check-in]         │
│                                 │
│ Check-in butonu:                │
│ - Yeşil: 100m içindeyse         │
│ - Gri: Uzaktaysa + mesafe göster│
└─────────────────────────────────┘

Sağ Üst Filter Butonu:
☐ Sadece ziyaret edilmemiş
☐ Sadece az yoğun (<50%)
☑ Tümü

Sağ Alt: GPS merkezleme butonu
```

---

### 3. Çöp Toplama Sayfası (WasteCollectionPage.xaml)

```
┌─────────────────────────────────────┐
│ ♻️ ÇÖP TOPLA                        │
├─────────────────────────────────────┤
│                                     │
│ [KAMERA ÖNİZLEME ALANI]             │
│     640x480px                       │
│                                     │
│ [📷 Fotoğraf Çek] [📁 Galeriden]   │
│                                     │
├─────────────────────────────────────┤
│ 📍 Konum: Eğirdir Gölü Kıyısı      │
│ 📅 25 Nisan 2026, 14:32            │
│                                     │
│ Açıklama (Opsiyonel):               │
│ ┌─────────────────────────────┐    │
│ │ Plastik şişeler topladım... │    │
│ └─────────────────────────────┘    │
│                                     │
│ Tahmini Miktar:                     │
│ ○ Küçük (0-1 kg) → +25 puan        │
│ ⦿ Orta (1-3 kg) → +50 puan         │
│ ○ Büyük (3+ kg) → +100 puan        │
│                                     │
│ [GÖNDER VE ONAY BEKLE]              │
└─────────────────────────────────────┘

Gönderildikten Sonra:
┌─────────────────────────────────────┐
│ ⏳ Moderatör Onayı Bekleniyor        │
│                                     │
│ Bildiriminiz inceleniyor...         │
│ Genellikle 2-24 saat içinde         │
│ onaylanır.                          │
│                                     │
│ 📊 Senin İstatistiklerin:           │
│ ⏳ Bekleyen: 2                      │
│ ✅ Onaylanan: 8 (+400 puan)         │
│ ❌ Reddedilen: 0                    │
│                                     │
│ [Geçmişi Gör]                       │
└─────────────────────────────────────┘
```

**Teknik Detaylar:**
- MediaPicker kullan (kamera + galeri)
- Fotoğraf compression (max 2MB)
- SHA256 hash hesapla (duplicate check)
- GPS otomatik ekle
- Timestamp kaydet

---

### 4. Pasaport Sayfası (PassportPage.xaml)

```
Üst Kısım (Sabit):
┌─────────────────────────────────────┐
│  [Profil Fotoğrafı - 120x120]       │
│  Alper Çapan                        │
│  🎯 Seviye 3 - Aktivist             │
│  ▓▓▓▓▓▓▓▓░░░░ 73%                   │
│  153 puan → Seviye 4                │
└─────────────────────────────────────┘

Tab View (3 Sekme):

┌─────────────────────────────────────┐
│ [ZİYARETLER] [ROZETLER] [İSTATİSTİK]│
├─────────────────────────────────────┤
│                                     │
│ TAB 1 - ZİYARETLER:                 │
│ Grid Layout (2 kolon):              │
│                                     │
│ ┌──────────┬──────────┐            │
│ │ Eğirdir  │ Kovada   │            │
│ │ [Foto]   │ [Foto]   │            │
│ │ ✅ 5 kez │ ✅ 2 kez │            │
│ │ 15.04.26 │ 20.04.26 │            │
│ ├──────────┼──────────┤            │
│ │ Gölcük   │ Salda    │            │
│ │ [Gri]    │ [Gri]    │            │
│ │ ⬜ Henüz │ ⬜ Henüz │            │
│ └──────────┴──────────┘            │
│                                     │
│ TAB 2 - ROZETLER:                   │
│ Grid Layout (3 kolon):              │
│                                     │
│ ┌────┬────┬────┐                   │
│ │ 💧 │ ♻️ │ 🌸 │                   │
│ │ Su │Çevre│Gül │                   │
│ │✅  │3/10│0/5 │                   │
│ └────┴────┴────┘                   │
│                                     │
│ TAB 3 - İSTATİSTİKLER:              │
│                                     │
│ [Aylık puan line chart]             │
│ [Çevresel etki bar chart]           │
│                                     │
│ Toplam Sayılar:                     │
│ 📍 Check-in: 23                     │
│ ♻️ Çöp: 12 kg                       │
│ 🌳 CO₂: -8.5 kg                     │
│ 🚴 Karbon sıfır: 45 km              │
└─────────────────────────────────────┘
```

---

### 5. Mağaza Sayfası (StorePage.xaml)

```
┌─────────────────────────────────────┐
│ 💰 Kullanılabilir Puan: 347         │
│ "Puanlarınla indirim kazan!"        │
├─────────────────────────────────────┤
│                                     │
│ [İNDİRİMLER] [KUPONLARIM]           │
├─────────────────────────────────────┤
│                                     │
│ TAB 1 - İNDİRİMLER:                 │
│                                     │
│ Filter: [Tümü] [Restoran] [Otel]    │
│                                     │
│ ┌─────────────────────────────┐    │
│ │ [Logo] Göl Mutfağı          │    │
│ │ %15 İNDİRİM                 │    │
│ │ 💎 100 puan                 │    │
│ │ [KULLAN] ← Yeşil           │    │
│ └─────────────────────────────┘    │
│                                     │
│ ┌─────────────────────────────┐    │
│ │ [Logo] Lavanta Otel         │    │
│ │ %20 İNDİRİM                 │    │
│ │ 💎 200 puan                 │    │
│ │ [KULLAN] ← Gri (pasif)     │    │
│ │ "53 puan daha gerekiyor"    │    │
│ └─────────────────────────────┘    │
│                                     │
│ TAB 2 - KUPONLARIM:                 │
│                                     │
│ ┌─────────────────────────────┐    │
│ │ Göl Mutfağı                 │    │
│ │ %15 İndirim                 │    │
│ │ [QR KOD - 200x200]          │    │
│ │ Son: 30.04.2026             │    │
│ │ [İşletmeye Göster]          │    │
│ └─────────────────────────────┘    │
└─────────────────────────────────────┘
```

---

### 6. Profil Sayfası (ProfilePage.xaml)

```
┌─────────────────────────────────────┐
│  [Profil Foto - 100x100]            │
│  Alper Çapan                        │
│  alper@example.com                  │
│  [Hesabı Düzenle]                   │
├─────────────────────────────────────┤
│                                     │
│  ⚙️ Ayarlar                         │
│  📊 İstatistiklerim                 │
│  🌱 Karbon Ayak İzim                │
│  🏆 Başarılarım                     │
│  📚 Nasıl Çalışır?                  │
│  📞 Destek                          │
│  🚪 Çıkış Yap                       │
│                                     │
├─────────────────────────────────────┤
│  Versiyon: 1.0.0                    │
│  📱 Instagram | Twitter             │
└─────────────────────────────────────┘
```

---

## 🗂️ VERİ MODELLERİ

### User.cs
```csharp
public class User
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string ProfileImageUrl { get; set; }
    public int TotalPoints { get; set; }
    public int Level { get; set; }
    public List<string> BadgeIds { get; set; } = new();
    public double CarbonFootprintSaved { get; set; } // kg CO2
    public double WasteCollected { get; set; } // kg
    public DateTime CreatedAt { get; set; }
    public DateTime LastActiveAt { get; set; }
}
```

### Location.cs
```csharp
public class Location
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string ImageUrl { get; set; }
    public int BasePoints { get; set; }
    public int CurrentCrowdLevel { get; set; } // 0-100%
    public string Category { get; set; } // "Göl", "Kanyon", "Park"
    public double Rating { get; set; } // 0.0-5.0
    public bool IsActive { get; set; } = true;
}
```

### CheckIn.cs
```csharp
public class CheckIn
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string LocationId { get; set; }
    public DateTime CheckInTime { get; set; }
    public double UserLatitude { get; set; }
    public double UserLongitude { get; set; }
    public int PointsEarned { get; set; }
    public bool BonusApplied { get; set; }
    public double DistanceFromLocation { get; set; } // metre
}
```

### WasteCollection.cs
```csharp
public class WasteCollection
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public DateTime CollectedAt { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string PhotoUrl { get; set; }
    public string PhotoHash { get; set; } // SHA256 - duplicate kontrolü
    public string Description { get; set; }
    public WasteSize EstimatedSize { get; set; }
    public double EstimatedWeight { get; set; } // kg
    public WasteStatus Status { get; set; }
    public int PointsEarned { get; set; }
    public List<string> ModeratorIds { get; set; } = new();
    public DateTime? ApprovedAt { get; set; }
}

public enum WasteSize
{
    Small,   // 0-1 kg → +25 puan
    Medium,  // 1-3 kg → +50 puan
    Large    // 3+ kg → +100 puan
}

public enum WasteStatus
{
    Pending,   // Moderatör onayı bekliyor
    Approved,  // Onaylandı
    Rejected   // Reddedildi
}
```

### Badge.cs
```csharp
public class Badge
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string IconUrl { get; set; }
    public BadgeType Type { get; set; }
    public int RequiredCount { get; set; }
}

public enum BadgeType
{
    VisitLakes,        // 4 göl → Su Dostu
    CollectWaste,      // 10 kg → Çevre Şampiyonu
    LocalPurchase,     // 5 üretici → Gül Koruyucusu
    TotalPoints,       // 500 puan → Yeşil Gezgin
    CarbonNeutral,     // 7 gün → Karbon Sıfır
    Special            // Özel rozet
}
```

### DailyQuest.cs
```csharp
public class DailyQuest
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public DateTime Date { get; set; }
    public QuestType Type { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Points { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public enum QuestType
{
    CheckIn,
    CollectWaste,
    LocalPurchase,
    InviteFriend
}
```

### Coupon.cs & UserCoupon.cs
```csharp
public class Coupon
{
    public string Id { get; set; }
    public string BusinessName { get; set; }
    public string BusinessLogo { get; set; }
    public string DiscountText { get; set; } // "%15 indirim"
    public int RequiredPoints { get; set; }
    public CouponCategory Category { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UserCoupon
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string CouponId { get; set; }
    public DateTime PurchasedAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public string QRCodeData { get; set; }
    public bool IsUsed { get; set; } = false;
}

public enum CouponCategory
{
    Restaurant,
    Accommodation,
    Activity,
    Product
}
```

### Event.cs (Organize Etkinlikler)
```csharp
public class Event
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public EventType Type { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int ParticipantCount { get; set; }
    public int MaxParticipants { get; set; }
    public int PointsReward { get; set; }
    public double TotalWasteCollected { get; set; } // kg
    public List<string> ParticipantIds { get; set; } = new();
    public string OrganizerName { get; set; }
}

public enum EventType
{
    WasteCollection,   // Çöp toplama
    TreePlanting,      // Ağaç dikimi
    Education          // Eğitim
}
```

---

## ⚙️ TEKNİK MİMARİ

### Platform & Tools
- **.NET MAUI** (.NET 8 veya 9)
- **Visual Studio 2022**
- **C# 12**
- **Target**: Android + iOS

### Mimari Pattern
- **MVVM** (Model-View-ViewModel)
- **Dependency Injection**
- **Repository Pattern** (veri katmanı)
- **Services katmanı**

### Gerekli NuGet Paketleri
```
✅ CommunityToolkit.Mvvm (MVVM helpers)
✅ CommunityToolkit.Maui (UI components, MediaPicker)
✅ Microsoft.Maui.Controls.Maps (harita)
✅ Newtonsoft.Json veya System.Text.Json
✅ SQLite-net-pcl (local database)
✅ Plugin.LocalNotification (bildirimler)
✅ Microsoft.Maui.Essentials (GPS, kamera, connectivity)

Opsiyonel:
- Azure.AI.Vision.ImageAnalysis (AI görüntü tanıma - gelecek)
- SkiaSharp (grafikler için)
```

### Proje Klasör Yapısı
```
EgirSafe/
├── Models/
│   ├── User.cs
│   ├── Location.cs
│   ├── CheckIn.cs
│   ├── WasteCollection.cs
│   ├── Badge.cs
│   ├── DailyQuest.cs
│   ├── Coupon.cs
│   ├── UserCoupon.cs
│   └── Event.cs
│
├── ViewModels/
│   ├── MainPageViewModel.cs
│   ├── MapPageViewModel.cs
│   ├── WasteCollectionPageViewModel.cs
│   ├── PassportPageViewModel.cs
│   ├── StorePageViewModel.cs
│   └── ProfilePageViewModel.cs
│
├── Views/
│   ├── MainPage.xaml / .xaml.cs
│   ├── MapPage.xaml / .xaml.cs
│   ├── WasteCollectionPage.xaml / .xaml.cs
│   ├── PassportPage.xaml / .xaml.cs
│   ├── StorePage.xaml / .xaml.cs
│   └── ProfilePage.xaml / .xaml.cs
│
├── Services/
│   ├── ILocationService.cs / LocationService.cs
│   ├── ICheckInService.cs / CheckInService.cs
│   ├── IWasteService.cs / WasteService.cs
│   ├── IGamificationService.cs / GamificationService.cs
│   ├── IAuthService.cs / AuthService.cs
│   ├── IGeofencingService.cs / GeofencingService.cs
│   └── IStorageService.cs / StorageService.cs
│
├── Helpers/
│   ├── DistanceCalculator.cs (Haversine)
│   ├── HashHelper.cs (SHA256)
│   ├── ValidationHelper.cs
│   └── Constants.cs
│
├── Converters/
│   ├── BoolToColorConverter.cs
│   ├── ProgressToPercentConverter.cs
│   └── DateToStringConverter.cs
│
├── Resources/
│   ├── Fonts/
│   ├── Images/
│   ├── Styles/
│   │   ├── Colors.xaml
│   │   └── Styles.xaml
│   └── AppIcon/
│
├── Platforms/
│   ├── Android/
│   └── iOS/
│
├── MauiProgram.cs
├── App.xaml / App.xaml.cs
└── AppShell.xaml / AppShell.xaml.cs
```

---

## 🔧 SERVİS INTERFACE'LERİ

### ILocationService
```csharp
public interface ILocationService
{
    Task<List<Location>> GetAllLocations();
    Task<List<Location>> GetNearbyLocations(double latitude, double longitude, double radiusKm);
    Task<List<Location>> GetRecommendedLocations(string userId);
    Task<Location> GetLocationById(string locationId);
    Task<int> GetCrowdLevel(string locationId);
    Task UpdateCrowdLevel(string locationId, int level);
}
```

### ICheckInService
```csharp
public interface ICheckInService
{
    Task<CheckInResult> ValidateAndCheckIn(string userId, string locationId, double latitude, double longitude);
    Task<List<CheckIn>> GetUserCheckIns(string userId);
    Task<bool> HasCheckedInToday(string userId, string locationId);
    Task<int> GetDailyCheckInCount(string userId);
}

public class CheckInResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public int PointsEarned { get; set; }
    public bool BonusApplied { get; set; }
    public List<Badge> NewBadges { get; set; } = new();
    public bool LeveledUp { get; set; }
    public int NewLevel { get; set; }
    public double Distance { get; set; }
}
```

### IWasteService
```csharp
public interface IWasteService
{
    Task<WasteSubmissionResult> SubmitWasteCollection(
        string userId,
        string photoPath,
        double latitude,
        double longitude,
        WasteSize estimatedSize,
        string description);
    
    Task<List<WasteCollection>> GetPendingSubmissions(string userId);
    Task<List<WasteCollection>> GetApprovedSubmissions(string userId);
    Task<WasteStats> GetUserWasteStats(string userId);
}

public class WasteSubmissionResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string SubmissionId { get; set; }
}

public class WasteStats
{
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
    public int RejectedCount { get; set; }
    public double TotalWeight { get; set; }
    public int TotalPoints { get; set; }
}
```

### IGamificationService
```csharp
public interface IGamificationService
{
    Task<int> CalculatePoints(string locationId, int basePoints);
    Task UpdateUserPoints(string userId, int points);
    Task<List<Badge>> CheckNewBadges(string userId);
    Task<int> CalculateLevel(int totalPoints);
    Task<double> GetLevelProgress(int currentPoints);
    Task<List<DailyQuest>> GetDailyQuests(string userId);
    Task CompleteQuest(string userId, string questId);
    Task<LeaderboardEntry[]> GetWeeklyLeaderboard(int topCount = 10);
}

public class LeaderboardEntry
{
    public int Rank { get; set; }
    public string UserId { get; set; }
    public string UserName { get; set; }
    public int Points { get; set; }
    public bool IsCurrentUser { get; set; }
}
```

### IGeofencingService
```csharp
public interface IGeofencingService
{
    Task RegisterGeofences(List<Location> locations);
    Task<bool> IsWithinCheckInRadius(double userLat, double userLng, Location location);
    Task<Location> GetNearestLocation(double userLat, double userLng);
}
```

---

## 🎨 TASARIM SİSTEMİ

### Renk Paleti (Colors.xaml)
```xml
Birincil Renkler:
- Primary: #1E88E5 (Mavi - Su/Göller teması)
- PrimaryDark: #1565C0
- PrimaryLight: #42A5F5

Aksan Renkler:
- Accent: #43A047 (Yeşil - Çevre/Sürdürebilirlik)
- AccentDark: #2E7D32
- Success: #4CAF50
- Warning: #FF9800
- Error: #F44336

Nötr Renkler:
- Background: #FFFFFF
- Surface: #F5F5F5
- TextPrimary: #212121
- TextSecondary: #757575
- Border: #E0E0E0

Özel Renkler:
- BonusGold: #FFC107
- CrowdRed: #F44336
- CrowdYellow: #FFEB3B
- CrowdGreen: #4CAF50
```

### Tipografi
```
Başlıklar: Bold, 20-24pt
Alt başlıklar: SemiBold, 16-18pt
Body: Regular, 14-16pt
Caption: Regular, 12pt

Font Family: System default (SF Pro iOS, Roboto Android)
```

### Spacing System (Grid: 8dp)
```
XXS: 4dp
XS: 8dp
S: 12dp
M: 16dp
L: 24dp
XL: 32dp
XXL: 48dp
```

### Border Radius
```
Small: 8dp (butonlar)
Medium: 12dp (kartlar)
Large: 16dp (büyük kartlar)
Circle: 50% (profil fotoğrafları)
```

---

## 📊 MOCK DATA (İlk Geliştirme İçin)

### MockDataService.cs
```csharp
public class MockDataService
{
    public static List<Location> GetMockLocations()
    {
        return new List<Location>
        {
            new Location
            {
                Id = "1",
                Name = "Eğirdir Gölü",
                Description = "Türkiye'nin 4. büyük gölü",
                Latitude = 38.0541,
                Longitude = 30.8576,
                BasePoints = 25,
                CurrentCrowdLevel = 87,
                Category = "Göl",
                Rating = 4.5,
                ImageUrl = "egirdir.jpg",
                IsActive = true
            },
            new Location
            {
                Id = "2",
                Name = "Kovada Gölü",
                Description = "Saklı cennet",
                Latitude = 37.9745,
                Longitude = 30.9123,
                BasePoints = 25,
                CurrentCrowdLevel = 34,
                Category = "Göl",
                Rating = 4.8,
                ImageUrl = "kovada.jpg",
                IsActive = true
            },
            new Location
            {
                Id = "3",
                Name = "Gölcük",
                Description = "Dingin doğa",
                Latitude = 37.8956,
                Longitude = 30.5234,
                BasePoints = 30,
                CurrentCrowdLevel = 23,
                Category = "Göl",
                Rating = 4.7,
                ImageUrl = "golcuk.jpg",
                IsActive = true
            },
            new Location
            {
                Id = "4",
                Name = "Yazılı Kanyon",
                Description = "Muhteşem doğa",
                Latitude = 38.1234,
                Longitude = 30.7456,
                BasePoints = 20,
                CurrentCrowdLevel = 45,
                Category = "Kanyon",
                Rating = 4.6,
                ImageUrl = "yazili.jpg",
                IsActive = true
            }
        };
    }
    
    public static List<Badge> GetMockBadges()
    {
        return new List<Badge>
        {
            new Badge
            {
                Id = "badge_1",
                Name = "Su Dostu",
                Description = "4 farklı gölü ziyaret et",
                IconUrl = "badge_water.png",
                Type = BadgeType.VisitLakes,
                RequiredCount = 4
            },
            new Badge
            {
                Id = "badge_2",
                Name = "Çevre Şampiyonu",
                Description = "10 kg çöp topla",
                IconUrl = "badge_waste.png",
                Type = BadgeType.CollectWaste,
                RequiredCount = 10
            },
            new Badge
            {
                Id = "badge_3",
                Name = "Gül Koruyucusu",
                Description = "5 yerel üreticiyi destekle",
                IconUrl = "badge_rose.png",
                Type = BadgeType.LocalPurchase,
                RequiredCount = 5
            }
        };
    }
}
```

---

## 🚀 GELİŞTİRME ADIMLARI

### Faz 1: Temel Altyapı (Gün 1-2)
```
1. ✅ .NET MAUI projesi oluştur
2. ✅ NuGet paketleri yükle
3. ✅ Klasör yapısını oluştur
4. ✅ Models oluştur
5. ✅ DI container setup (MauiProgram.cs)
6. ✅ Mock data service
7. ✅ Navigation (AppShell.xaml)
```

### Faz 2: Ana Sayfa + GPS (Gün 3-4)
```
1. ✅ MainPage.xaml UI tasarımı
2. ✅ MainPageViewModel + bindings
3. ✅ GPS izin kontrolü
4. ✅ Geolocation service
5. ✅ Haversine mesafe hesaplama
6. ✅ Mock check-in fonksiyonu
7. ✅ Puan sistemi basit versiyonu
```

### Faz 3: Harita (Gün 5)
```
1. ✅ MapPage.xaml + Microsoft.Maui.Maps
2. ✅ Custom pin'ler (renk kodlu)
3. ✅ Bottom sheet component
4. ✅ Pin tıklama event
5. ✅ GPS merkezleme
```

### Faz 4: Çöp Toplama (Gün 6-7)
```
1. ✅ WasteCollectionPage.xaml
2. ✅ MediaPicker entegrasyonu (kamera + galeri)
3. ✅ Fotoğraf compression
4. ✅ SHA256 hash hesaplama
5. ✅ Mock moderasyon kuyruğu
6. ✅ Pending/Approved/Rejected durumları
```

### Faz 5: Gamification (Gün 8)
```
1. ✅ Rozet kontrolü algoritması
2. ✅ Seviye hesaplama
3. ✅ Günlük görev sistemi
4. ✅ Liderboard
5. ✅ Puan kazanma animasyonları
```

### Faz 6: Pasaport & Mağaza (Gün 9)
```
1. ✅ PassportPage tab view
2. ✅ Rozet grid
3. ✅ İstatistik grafikleri (SkiaSharp)
4. ✅ StorePage kupon listesi
5. ✅ QR kod oluşturma
```

### Faz 7: Profil & Ayarlar (Gün 10)
```
1. ✅ ProfilePage
2. ✅ Karbon ayak izi hesaplama
3. ✅ Ayarlar sayfası
4. ✅ Çıkış işlemi
```

### Faz 8: Polish & Test (Gün 11-12)
```
1. ✅ UI iyileştirmeleri
2. ✅ Animasyonlar (konfeti, rozet pop-up)
3. ✅ Error handling
4. ✅ Loading states
5. ✅ Test (Android + iOS)
```

---

## 💡 ÖNEMLİ NOTLAR

### GPS Kullanımı
```csharp
// İzin kontrolü
var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
if (status != PermissionStatus.Granted)
{
    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
}

// Konum alma
var location = await Geolocation.GetLocationAsync(new GeolocationRequest
{
    DesiredAccuracy = GeolocationAccuracy.High,
    Timeout = TimeSpan.FromSeconds(10)
});

double latitude = location.Latitude;
double longitude = location.Longitude;
```

### Fotoğraf Çekme
```csharp
var photo = await MediaPicker.CapturePhotoAsync();
if (photo != null)
{
    var stream = await photo.OpenReadAsync();
    // Compress ve hash hesapla
}
```

### Bildirimler
```csharp
var notification = new NotificationRequest
{
    NotificationId = 1000,
    Title = "Eğirdir Gölü yakınındasın!",
    Description = "Check-in yap, puan kazan!",
    Schedule = new NotificationRequestSchedule
    {
        NotifyTime = DateTime.Now.AddSeconds(5)
    }
};

await LocalNotificationCenter.Current.Show(notification);
```

### Offline Support
```
- SQLite ile local cache
- Connectivity kontrolü
- Sync mekanizması (internet gelince)
- "Offline" banner gösterimi
```

---

## 🎯 BAŞLANGIÇ PLANI

**İlk olarak şunları yap:**

1. MainPage.xaml tasarımını oluştur
2. MainPageViewModel ile binding'leri kur
3. Mock data ile test et
4. GPS izni al ve konum göster
5. Yakındaki lokasyonları listele
6. Basit check-in fonksiyonu (100m kontrolü)

**Sonraki adımlar için bana sor!**

---

## ❓ SORULAR & YARDIM

Geliştirme sırasında şunları sor:

- "MainPage.xaml'i nasıl tasarlayayım?"
- "Haversine formülünü implement et"
- "GPS check-in validation kodu yaz"
- "Çöp toplama sayfasını oluştur"
- "Rozet kontrolü algoritması yaz"
- "Kart animasyonu nasıl yapılır?"

**Her adımda kod örnekleri ve açıklamalar vereceğim!**

---

Hazır mısın? Nereden başlamak istersin? 🚀
