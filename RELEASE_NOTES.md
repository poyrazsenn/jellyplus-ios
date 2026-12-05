## Poyraz Player 3.0 — beta 25
**Yenilikler**

- **Gizli parlaklık hareketi kaldırıldı:** Oynatıcıda ekranı yukarı-aşağı kaydırınca istemeden açılan parlaklık çubuğu artık yok. Parlaklığı üstteki Görüntü panelinden ayarlıyorsun.

**Beta 24'te gelenler**

- **Benzerleri düzeltmesi:** TMDB'nin sadece tür ve anahtar kelimeye bakan "benzer" listesi kaldırıldı; artık yalnızca izleyici davranışına dayanan öneriler kullanılıyor. Türleri çok farklı yapımlar eleniyor ve romantik olmayan aksiyon, savaş, korku ya da bilim kurgu yapımına romantik film önerilmiyor. Avengers'a Eternal Sunshine çıkmıyor.
- **Yeni depo adresi:** Güncelleme kontrolü artık GitHub'daki yeni depoya (poyrazplayer) bakıyor.

**Beta 23'te gelenler**

- **Fragmandan önce tema müziği:** Detay sayfasında tema müziği artık 20 saniye çalıyor, fragman ondan sonra başlıyor. Fragman arkada önceden hazırlandığı için beklemiyorsun.
- **Yumuşak fragman geçişi:** Fragman birden açılmıyor; görselin üstüne yavaşça beliriyor ve hafif yakından yerine oturuyor. Müzik 2 saniyede kısılırken fragmanın sesi aynı sürede yükseliyor.
- **Daha isabetli Benzerleri:** Sadece Jellyfin'in önerdiği yapımlarda aynı tür (film/dizi) ve "Dram, Aksiyon" gibi genel türler dışında ortak bir tür şart; Reacher'a Band of Brothers önerilmiyor. TMDB'den daha çok öneri alınıyor.

**Beta 22'de gelenler**

- **Fragman düzeltmesi:** Detay sayfasında önce tema müziği çalıyor; fragman hazır olunca müzik yumuşakça susuyor ve fragman sesli başlıyor. Bitince görsel ve müzik geri geliyor. Fragman artık iPhone'un kendi oynatıcısıyla açılıyor ve yeni Jellyfin'in fragman adresini de kullanıyor.

**Beta 21'de gelenler**

- **Netflix gibi fragman:** Film ya da dizi sayfasında fragman üstteki görselin yerinde oynuyor. Sağ alttaki düğmeyle sesini kapatırsın, bitince yeniden oynatırsın. Sayfayı kaydırınca, başka sayfaya geçince ya da oynatıcıyı açınca duruyor. Fragmanları sunucudaki Poyraz Tema 1.3 eklentisi indiriyor.
- **Fragman ayarı:** Profil → Fragmanları otomatik oynat: Açık, Sadece Wi-Fi ya da Kapalı.
- **Yeni Benzerleri:** Öneriler artık TMDB'den (Seerr üzerinden) geliyor ve en az bir ortak tür şartı var; savaş filmine romantik komedi, animasyona canlı çekim önerilmiyor. Altta "Sunucunda olmayan benzerleri" sırası: dokun, Seerr'den iste.
- **Pil tasarrufu:** Oynatıcıdaki menüler videonun üstünde her karede bulanıklaştırma yapmıyor. Kontroller gizliyken ekran boşuna yenilenmiyor. Video donanım çözücüyle oynuyor; Görüntü bilgisinde "Çözücü" satırı var. Görünmeyen sekmeler ve ana sayfa vitrini duruyor. Top 10 kütüphaneyi çok daha hafif tarıyor.
- **Türkçe tarih ve yaş sınırı:** Detaylar'da "2025-03-07" yerine "7 Mart 2025", "TR-13+" yerine "13 yaş ve üzeri".
- **Web istemcisi Cam görünümünde:** Tarayıcıdaki sürüm de Poyraz Player oldu: cam üst menü, beyaz kapsül düğmeler, yuvarlak köşeli kartlar, Disney+ yaş simgeleri yerine düz "13+" yazısı. Telefonda havada duran cam alt bar.

**Beta 20'de gelenler**

- **Önizleme menüsü düzeltmesi:** Basılı tutunca açılan menüde yazılar kırmızı ve altı çizili çıkıyordu; artık doğru görünüyor.

**Beta 19'da gelenler**

- **Keşfet sekmesi:** Seerr'den bugünün trendleri, popüler filmler ve diziler, yakında vizyona girecek filmler ve başlayacak diziler. Sunucunda olmasa da görürsün; dokunup İste dersin. Sunucunda olanlarda ✓, istediklerinde saat işareti.
- **Önizleme menüsü:** Bir karta basılı tut: kart büyür, arka plan bulanıklaşır; Oynat, Listeme ekle, İndir, İzlendi olarak işaretle ve Ayrıntılar menüsü açılır.
- **Ortak ayarlar:** Altyazı dili ve görünümü, otomatik atlama, sonraki bölüm gibi ayarlar Jellyfin hesabına kaydediliyor; iPad'de ve yeni kurulumda aynı geliyor.
- **Kararlılık:** Ana sayfa önce temel içerikle hızla açılıyor, kalan sıralar arkadan geliyor. Bağlantı takılırsa uygulama kendiliğinden yeniden deniyor; sunucu yavaşsa "Yeniden dene" düğmesi çıkıyor.
- **SideStore güncellemeleri:** Yeni betalar SideStore'da artık "Update" olarak görünüyor.

**Beta 18'de gelenler**

- **Profil düğmesi düzeltmesi:** Ana sayfadaki profil düğmesi artık sayfa kayarken ya da esnerken de her dokunuşta açılıyor. Düğme biraz büyüdü, basınca hafif titreşiyor.

**Beta 17'de gelenler**

- **iPad'de tam ekran detay sayfası:** Görsel ekranı boydan boya kaplıyor; altında solda bilgiler, Oynat ve İndir yan yana, sağda oyuncular ve eylemler. Sekmeler ve afişler bütün genişliği kullanıyor.
- **Güncelleme uyarısı düzeltmesi:** Sürüm adayları (RC) artık betalardan yeni sayılıyor; 3.0 RC çıkınca uyarı gelecek.

**Beta 16'da gelenler**

- **Yeni dizi ve film sayfası:** Üstte görsel, altında başlık, bilgi satırı, Devam et ve İndir düğmeleri, kalan süre, oyuncular ve simgeli eylemler. Sekmeler artık yazı halinde: Bölümler, Koleksiyon, Benzerleri, Detaylar.
- **Koleksiyon sekmesi ve sayfası:** Seriye ait yapımların sayfasında Koleksiyon sekmesi; afişler çıkış sırasıyla numaralı. Koleksiyona girince kendi sayfası açılıyor: kaçını izlediğin ve "Sırayla izle" düğmesi.
- **Güncelleme bildirimi:** Yeni sürüm çıkınca uygulama haber veriyor, "İndir"e basınca IPA doğrudan iniyor. Profil → Güncellemeleri denetle ile elle de bakabilirsin.

**Beta 15'te gelenler**

- **iPad düzeni:** iPad'de alt bar yerine üstte cam sekme kapsülü; solda logo, sağda profil. Aynı uygulama, ekran genişliğine göre kendiliğinden geçiyor.
- **İki sütunlu detay:** Yatay iPad'de detay sayfası ikiye bölünüyor; solda görsel, bilgiler ve oynat, sağda bölümler ve sekmeler.

**Beta 14'te gelenler**

- **Yakında: doğru yayın günleri:** Yeni bölüm tarihleri artık TVmaze'den geliyor; dijital platformda çıkan diziler (ör. Paramount+'ta Cuma) doğru günde görünüyor. Bölüm adları ve görselleri yine Seerr'den Türkçe.

**Beta 13'te gelenler**

- **Yakında düzeltmesi:** Sunucunda zaten olan bölümler artık "yakında" görünmüyor; yerine sezon takvimindeki gerçekten sıradaki bölüm geliyor.

**Beta 12'de gelenler**

- **Yakında artık Seerr'den:** Kütüphanendeki devam eden dizilerin yeni bölüm tarihleri Seerr'den (TMDB) geliyor; Jellyfin'in bilmediği bölümler de görünüyor.
- **Dizi sayfasında yeni bölüm:** Devam eden bir dizinin sayfasında "Yeni bölüm · Cuma, 27 Kasım" kartı; bölüm numarası, adı ve kaç gün kaldığı.

**Beta 11'de gelenler**

- **Top 10 düzeltmesi:** Liste artık Jellyfin'deki TMDB numaralarıyla eşleşiyor; Seerr'in kendi kütüphane taraması gerekmiyor. Seerr bağlı değilse ya da ulaşılamıyorsa ana sayfada nedenini yazan bir kart çıkıyor.

**Beta 10'da gelenler**

- **Oynatıcıda yeni simgeler:** Görüntü, ses ve altyazı ve bölümler düğmeleri tasarımdaki ince çizgili simgelere geçti.
- **iOS animasyonları:** Oynatıcı büyüyerek açılıp küçülerek kapanıyor. Görüntü ve ses/altyazı menüleri sağ üstten açılıp kapanıyor, bölümler şeridi kayarak geliyor.

**Beta 9'da gelenler**

- **Bugün Top 10:** Ana sayfada, dünyada bugün en popüler yapımlardan arşivinde olan ilk 10. Liste Seerr üzerinden gelir, Seerr bağlıyken görünür.
- **Yakında:** Takip ettiğin dizilerin çıkacak bölümleri. Ana sayfadaki sıraya dokununca günlere göre ayrılmış takvim açılır.
- **Seri sırası:** Bir koleksiyondaki filmin sayfasında, serinin bütün filmleri çıkış sırasıyla. İzlediklerin işaretli, açtığın film vurgulu.


**Beta 8'de gelenler**

- **Android parçaları temizlendi:** Giriş, profil seçimi, oyuncu sayfası, İsteklerim, Seerr bağlantısı ve altyazı arama iOS düzenine geçti. Büyük başlıklar, cam metin kutuları, beyaz kapsül düğmeler.
- **iOS uyarıları:** Güncelleme uyarısı iPhone'un kendi uyarı penceresi; bildirimler alttan çıkan yuvarlak kapsül.

**Beta 7'de gelenler**

- **Yeni Arama:** Büyük "Ara" başlığı, cam arama kutusu. Sonuçlar üç bölümde: Sunucunda, Kişiler (fotoğraflı) ve Seerr'den istenebilenler.
- **Yeni İndirilenler:** Depolama kartı; İndiriliyor, Diziler ve Filmler bölümleri. Diziler tek kartta toplanıyor, dokununca sezonlara göre bölümler açılıyor. İndirme ve silme menüleri iOS menüsü oldu.
- **Geri okundaki soru işareti düzeldi:** iOS simgeleri artık uygulamanın içinde.

**Beta 6'da gelenler**

- **Yeni ses ve altyazı menüsü:** Oynatıcıda alttan açılan sayfa kalktı. Üstteki düğmenin altında iki sütunlu cam menü açılıyor: solda ses, hız ve gece modu; sağda altyazı, zamanlama ve altyazı arama.
- **Gece modu:** Yüksek sesleri kısıp fısıltıları duyulur yapar; gece kulaklıksız izlerken işe yarar.

**Beta 5'te gelenler**

- **Disney+ izleri temizlendi:** Yuvarlak yaş ve içerik simgeleri kalktı. Detayda yaş sınırı Apple TV gibi ince çerçeveli "13+" etiketi; oynatıcıda açılışta küçük cam bilgi kartı.
- **Yeni sezon düğmeleri:** Dizilerde "Sezon 1, Sezon 2" cam kapsüller; seçili sezon beyaz. Bölüm kartları yuvarlak köşeli, ilerleme çubuğu içeride.

**Beta 4'te gelenler**

- **Yeni ana sayfa:** Disney+ kutuları kalktı. Kütüphanelere cam kısayollar, büyük "İzlemeye devam et" kartları (altında kalan süre), yuvarlak köşeli çerçevesiz kartlar ve sıra başlığına dokununca tümünü görme.
- **Ayarlardaki soru işaretleri düzeldi:** Ok ve tik simgeleri artık doğru görünüyor.

**Beta 3'te gelenler**

- **iOS kütüphane sayfaları:** Filmler, Diziler ve Listem büyük iOS başlığıyla açılıyor. Hepsi / Film / Dizi seçimi iOS segment düğmesi, sıralama iOS menüsünden seçiliyor.
- **iPhone gibi yenileme:** Aşağı çekince Android çarkı yerine iOS'un kendi göstergesi çıkıyor (ana sayfa, kütüphaneler, istekler).

**Beta 2'de gelenler**

- Yeni Profil ekranı: iOS Ayarlar düzeni, anahtarlar ve alt sayfalar.

**Beta 1'de gelenler**
- **Yeni isim ve logo:** Jelly+ artık Poyraz Player; yeni P + oynat simgesi.
- **Yeni arayüz:** A · Cam tasarımı: kenardan kenara vitrin, havada duran cam alt bar, cam düğmeler, yeni detay sayfası.
- **Gerçek iPhone hissi:** Dalga efektleri yerine iOS'taki gibi hafif küçülme, iOS anahtarları ve geçişleri, titreşim.
- **Yepyeni oynatıcı:** Sade cam kontroller, altta bölüm kartları, solda kaydırarak parlaklık, görüntü paneli (parlaklık, kontrast, doygunluk, gama).
- **Hoş geldin turu:** İlk açılışta yeni Poyraz Player'ı tanıtan kartlar.

**Ayrıntılar**
- Profil artık ana sayfanın sağ üstündeki yuvarlak düğmeden açılır; alt barda dört sekme var.
- Detay sayfasında Listem, İndir, Fragman gibi eylemler cam kutular; sekmeler iOS bölümlü seçici.
- Uygulama ana ekranda "Poyraz" adıyla görünür.

**Sonraki:** 3.0 RC ~10 Aralık, 3.0 18 Aralık.

**Kurulum:** SideStore'da Poyraz Player'ın yanındaki "Update"e bas (ya da `JellyPlus.ipa`'yı indirip eskisinin üzerine kur). Girişlerin ve indirdiklerin silinmez.

**Fragmanlar için:** Jellyfin → Eklentiler'de Poyraz Tema'yı 1.3'e güncelle, sunucuyu yeniden başlat, eklenti ayarlarında "Fragmanları indir"i aç ve Zamanlanmış Görevler → "Eksik fragmanları indir"i çalıştır.

**Web istemcisi:** Depodaki `web/jelly-plus.html`'i sunucudaki eskisinin üzerine kopyala.
