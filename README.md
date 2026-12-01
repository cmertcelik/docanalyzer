# DocAnalyzer

PDF belgelerini görüntüleyen, içlerindeki T.C. kimlik ve vergi numaralarını bulan, dosyaları dosya numarası ve etiketlere göre klasörlere gruplayan, ana dokümanları bir dil modeli API'siyle analiz eden ve belge bilgilerini Excel'e satır olarak ekleyen masaüstü uygulaması.

Windows, Linux ve macOS'ta çalışır. Önceden [WebAutomater](https://github.com/cmertcelik/webautomater) uygulamasının **Belge Tarama** sekmesiydi; ayrı bir uygulama olarak devam ediyor.

## Proje yapısı

```
src/
  DocAnalyzer.Core/    Arayüzden bağımsız işler
    Documents/         PDF (PDFium), okuma sırası, numara bulma, gruplama, Excel'e satır ekleme
    Analysis/          Ana doküman metnini dil modeli API'sine gönderme, cevabı okuma ve saklama
    Http/              Tarayıcıdan kopyalanan istekler (cURL/fetch), sorgulama, oturum/token yenileme
    Diagnostics/       Günlük dosyası
    Text/              Doğal sıralama
  DocAnalyzer.Gui/     Avalonia masaüstü uygulaması: DocAnalyzer
tests/
  DocAnalyzer.Tests/   Birim testleri
```

## Gereksinimler

- Geliştirme için [.NET 8 SDK](https://dotnet.microsoft.com/download) ya da daha yenisi (9, 10). Proje .NET 8'i hedefler ve C# 12 ile yazılır; daha yeni bir SDK ile derlense de .NET 8 SDK'sında açılmayacak bir şey eklenmez. Yalnızca daha yeni bir .NET kuruluysa uygulama onunla çalışır. Çözüm dosyası `DocAnalyzer.sln` (Visual Studio 2022 ve `dotnet` komutu açar). Yayınlanmış sürümde .NET kurulu olması gerekmez (self-contained).

## Kullanım

```bash
dotnet run --project src/DocAnalyzer.Gui
```

Soldan sağa dört panel (açıldığında PDF'in yanında bir de Analiz paneli) vardır; aralarındaki çizgiler sürüklenerek genişlikler değiştirilebilir.

1. **Dosyalar:** **Klasör seç...** ile klasörü seçin. Alt klasörler ok ya da çift tıklamayla açılır (klavyede sağ/sol ok, Enter). Seçilen klasör sonraki açılışta hatırlanır.
   - **Yeni klasör:** Seçili klasörün içinde (dosya seçiliyse onun klasöründe, hiçbir şey seçili değilse ana klasörde) yeni klasör oluşturur.
   - **Taşıma:** Dosya ya da klasörü sürükleyip bir klasörün üzerine bırakın. Bir dosyanın üzerine bırakınca o dosyanın klasörüne, listedeki boş alana bırakınca ana klasöre taşınır. Kapalı bir klasörün üzerinde biraz bekleyince klasör açılır. Hedefte aynı adda bir öğe varsa taşıma yapılmaz. Açık PDF taşınırsa görüntüleyici açık kalır, yolu güncellenir.
   - **Etiketler:** Etiket adını (ör. *vesayet*) ve PDF içinde aranacak kelimeleri virgülle ayırarak girin (ör. *vesayet kararı, vasi tayini*). Büyük/küçük harf ve Türkçe karakter farkı gözetilmez, kelimenin ekli halleri de bulunur. Aynı menüde dosya numarası hane aralığı (varsayılan 5–7) ve tek dosyalık numaralar için klasör açılıp açılmayacağı ayarlanır.
   - **Otomatik grupla:** Seçili klasörde (klasör seçili değilse ana klasörde) iki aşamada çalışır. Taşımadan önce hangi dosyanın hangi klasöre gideceğini ve hangi etiketin nerede bulunduğunu gösteren bir önizleme açılır.
     1. **Dosya numarasına göre gruplama:** Adında aynı dosya numarası geçen dosyalar (ör. *34765 karar.pdf*, *34765 tebligat.udf*) `34765` klasöründe toplanır. Etiket tanımlı olmasa da yapılır ve yalnızca dosya adlarına bakıldığı için hızlıdır. Sonradan gelen dosyalar var olan numara klasörüne eklenir. Numarası başka hiçbir dosyada geçmeyen dosya yerinde kalır (ayarla değiştirilebilir).
     2. **Etiket arama:** Yalnızca gruplanan dosyaların içinde etiket kelimeleri aranır. Bulunan etiket klasör adının sonuna eklenir: `34765` → `34765-vesayet`. Birden çok etiket bulunursa sırayla eklenir (`34765-vesayet-iflas`); etiket için ayrıca klasör açılmaz. Etiketi zaten yazılmış klasörlerde yalnızca yeni gelen dosyalar taranır. Etiketsiz klasörler yeniden taranır, böylece sonradan eklenen etiketler de bulunur. Bir grupta tüm etiketler bulununca o grubun kalan dosyalarına bakılmaz.
     - Aynı adlı dosyanın üzerine yazılmaz, adına sayı eklenir. Aynı numaralı birden çok klasör varsa etiketli olanda birleştirilir.
     - Okunamayan, bozuk, metin katmanı olmayan ya da 300 MB'tan büyük PDF'ler gruplamayı durdurmaz: yalnızca adlarındaki numaraya göre gruplanır ve önizlemede listelenir. Bir PDF'te en fazla 100 sayfaya bakılır. 60 saniyede okunamayan dosya atlanır.
   - **Otomatik analiz et:** Seçili klasördeki (klasör seçili değilse ana klasördeki) grupların ana dokümanlarını bir dil modeli API'sine gönderir ve dönen JSON cevabını **Analiz** panelinde gösterir.
     1. Klasörde henüz gruplanmamış dosya varsa önce **Otomatik grupla** çalışır (önizleme onayıyla). Önizlemede iptal edilirse analiz başlamaz. Seçili klasör zaten bir grup klasörüyse (`34765-vesayet`) yalnızca o analiz edilir.
     2. Her grup klasöründe adında **ana döküman** geçen PDF'lerin metni (görüntüleyicideki okuma sırasıyla) çıkarılır ve gruplar sırayla, tek tek API'ye gönderilir. Büyük/küçük harf, Türkçe karakter, boşluk ve alt çizgi farkı gözetilmez (`34765 ANA_DOKUMAN.pdf` de bulunur). Bir grupta birden çok ana doküman varsa metinler dosya adlarıyla birleştirilip tek istekte gider. Ana dokümanı olmayan gruplar atlanır ve durum satırında sayılır.
     3. Klasörde daha önce analiz edilmiş gruplar varsa başlamadan sorulur: **Sıfırdan analiz et** o klasördeki eski cevapları silip bütün grupları yeniden gönderir; **Yalnızca eksikleri** başarıyla analiz edilmiş ve ana dokümanları değişmemiş grupları atlar. Analiz sürerken düğme **Durdur** olur; tamamlanan grupların cevapları saklanır.
     - Cevaplar `analiz-sonuclari.json` dosyasında (günlük klasörünün yanındaki ayar klasöründe) saklanır, uygulama kapanınca da kalır. Klasör taşınır ya da gruplamada etiket eklenip yeniden adlandırılırsa cevap da klasörle birlikte gider. Günlüğe belge metni ya da cevap içeriği yazılmaz.
   - **Analiz ⚙ (API ayarları):** Ayrı bir pencerede adres (endpoint), yöntem (POST/PUT/PATCH/GET), başlıklar (her satıra bir `Ad: değer`), gövde şablonu ve sonuç alanı ayarlanır. Gövdede şu yer tutucular doldurulur: `{text}` PDF metni, `{group}` klasör adı, `{number}` dosya numarası, `{files}` PDF adları. Gövde JSON ise metin tırnak, satır sonu ve ters bölü kaçırılarak konur; yer tutucuyu tırnak içine yazın: `"content": "{text}"`.
     - **Sonuç alanı:** Yanıtın panelde gösterilecek alanı; `content` gibi bir ad ya da `choices.0.message.content` gibi noktalı yol (sayılar dizi sırası). Alan metin bloklarından oluşan bir diziyse (Claude'un `content` alanı) metin blokları birleştirilir. Boşsa yanıtın tamamı görünür.
     - **Claude örneği** düğmesi Claude Messages API için adresi, başlıkları, örnek gövdeyi ve sonuç alanını doldurur; `x-api-key` satırına kendi anahtarınızı yazmanız yeter. **Dene** kısa bir örnek metinle isteği gönderip sonuç alanının okunduğunu gösterir.
     - Zaman aşımı (varsayılan 300 sn) ve gönderilecek en fazla karakter (0: sınırsız; aşılırsa kısaltılır ve cevapta uyarı görünür) ayarlanabilir. 429 ve geçici sunucu hatalarında istek iki kez daha denenir.
     - Başlıklar (API anahtarı) Windows'ta hesabınıza özel şifreli saklanır (DPAPI); diğer sistemlerde düz metindir.
2. **PDF görüntüleyici:** PDF'e tıklayınca açılır. Ctrl + tekerlek yakınlaştırır; **Sığdır** sayfayı alan genişliğine oturtur. PageUp/PageDown/Home/End çalışır.
   - **Yazı seçip kopyalama:** Fareyle sürükleyerek yazıyı seçin (sayfalar arasında da; fare alanın dışına çıkınca sayfa kendiliğinden kayar). Çift tıklama kelimeyi, üç kez tıklama satırı seçer; Shift + tıklama seçimi uzatır. **Ctrl+C** kopyalar, **Ctrl+A** tüm belgeyi seçer, **Esc** seçimi kaldırır. Sağ tık menüsünde de **Kopyala** ve **Tümünü seç** var. Taranmış (görüntü) sayfalarda seçilecek yazı yoktur.
   - Seçim ve kopyalama sayfadaki **okuma sırasıyla** yapılır: PDF'te dosyaya karışık sırada konmuş parçalar (dilekçelerde tarih, konu, başlık, imza) yukarıdan aşağıya, soldan sağa dizilir. Girinti, aynı satırdaki parçalar arasındaki boşluk ve paragraf aralıkları boşluk/boş satır olarak korunur. Döndürülmüş yazılar (kenardaki dikey damga gibi) sayfa metninin sonuna eklenir.
   - **Metni kopyala:** Seçim varsa seçili yazıyı, yoksa belgenin tamamını bu düzenle panoya kopyalar; Word'e, Not Defteri'ne ya da başka bir yere yapıştırılabilir. Girintiler eş genişlikli yazı tipinde (Not Defteri, Consolas) sayfadakine en yakın görünür.
   - **Analiz paneli:** Görüntüleyicideki **Analiz** düğmesi PDF'in yanındaki paneli açıp kapatır; otomatik analiz başlayınca da kendiliğinden açılır. Panel açılınca Excel paneli kapanır. Panelde seçili dosyanın grubuna ait cevap görünür; başka bir grubun dosyasına geçince cevap da o grubunkine geçer. Model JSON döndürürse (```json bloğu içinde de olsa) alanlar başlık ve değer olarak listelenir, iç içe alanlar girintili görünür; değilse metin olduğu gibi görünür. **Analiz et** yalnızca bu grubu yeniden gönderir, **Kopyala** cevabı panoya alır, **Ham yanıt** sunucunun yanıtının tamamını gösterir. Başarısız isteklerde sunucunun mesajı (`HTTP 401 ...`) kırmızıyla yazar. Panelin genişliği ve açık/kapalı durumu hatırlanır.
3. **Bulunan Numaralar:** 11 haneli sayılar T.C. kimlik, 10 haneli sayılar vergi numarası olarak listelenir. Aynı numara tek satırda, geçtiği sayfalarla birlikte görünür; çift tıklama o sayfaya gider.
   - **✓** kontrol hanesi doğru, **?** hane sayısı uyuyor ama kontrol hanesi tutmuyor (telefon, belge numarası olabilir). **Yalnızca doğrulananlar** bunları gizler.
   - Bulunan numaralar sayfada renklendirilir: sarı doğrulanmış, turuncu doğrulanmamış. Bu yalnızca ekrandaki görünümdür, PDF dosyası değişmez. Görüntüleyicideki **Vurgula** düğmesi kapatıp açar.
   - **Hepsini bul:** Yalnızca açık PDF'te değil, seçilen klasördeki (alt klasörler dahil) tüm PDF'lerde arar. Her numara bir kez listelenir; altında geçtiği ilk dosya ve kaç dosyada daha geçtiği yazar. Tüm dosyaları görmek için satırın üzerinde bekleyin; çift tıklama ilk dosyayı o sayfada açar. Tarama sürerken düğme **Durdur** olur. **✕** toplu sonuçları kapatıp açık belgenin numaralarına döner. Açılamayan ve metin katmanı olmayan PDF'ler uyarı satırında sayılır.
   - **Tümünü kopyala** ya da seçip Ctrl+C. Numaralar alt alta kopyalanır, Excel'e yapıştırınca her biri ayrı satıra gelir. Excel baştaki sıfırı siler (`0123456789` gibi vergi numaraları); korumak için hedef sütunu önce Metin biçimine alın.
   - **Müşteri sorgulama / İstihbarat sorgulama:** Seçili numaraları (seçim yoksa listedeki tüm numaraları) bir web servisine sorgular. Yanındaki **⚙** ile isteği tanımlayın: Chrome'da F12 > Network sekmesinde sorgu isteğine sağ tıklayıp **Copy > Copy as cURL** (bash ya da cmd), **Copy as fetch** ya da **Copy as fetch (Node.js)** seçin, kutuya yapıştırın ve numaranın geçtiği yeri `{id}` ile değiştirin (adreste, başlıkta ya da gövdede olabilir). Kutunun altında isteğin nasıl anlaşıldığı (yöntem, adres, `{id}`'nin yeri) ve varsa uyarılar görünür. Ham HTTP isteği de yapıştırılabilir. Numaralar sırayla sorgulanır ve sonuçlar ayrı bir pencerede listelenir. Pencere kapanınca kalan sorgular iptal edilir.
     - **Sonuç alanı** (⚙ menüsünde; iki sorguda da varsayılan `value`): Yanıtın tamamı yerine yalnızca bu alan gösterilir. Alan boşsa (`[]`, `null`, boş metin) **Müşteri kaydı yok** / **İstihbarat kaydı yok** yazar. Doluysa içindeki değerler yazar (`Ad: Şule · MusteriNo: 12345`, birden çok kayıt ayrı satırlarda; `@odata...` gibi teknik alanlar atlanır). Alan bulunamazsa yanıtın içinde aynı adlı ilk alana bakılır. Alanı boş bırakırsanız yanıtın tamamı görünür.
     - **Başarısız istekler** kırmızıyla işaretlenir ve elle kontrol için mesajı yazar: `HTTP 401 Unauthorized: Oturum geçersiz` (sunucunun JSON ya da sayfa mesajı) ya da bağlantı hatası. 200 dönse de yanıt JSON değilse (oturum düşünce gelen giriş sayfası) ya da alan yoksa "kayıt yok" sayılmaz, kontrol edilecekler arasına girer.
     - Üstte kayıt var / kayıt yok / kontrol edilecek sayıları görünür. **Sonuçları kopyala** numara, tür, durum ve sonucu Excel'e yapıştırılacak biçimde kopyalar. **Ham yanıtı göster** gerekirse sunucunun yanıtının tamamını açar.
     - Tarayıcının **Copy as fetch** kopyası çerezleri içermez; sistem oturum çerezi istiyorsa cURL ya da Node.js fetch kopyasını kullanın. Oturum süresi dolunca istek hata verir (genellikle 401/403 ya da giriş sayfası); isteği yeniden kopyalayın.
     - **Oturum ⚙ (token'ın kendiliğinden yenilenmesi):** Chrome'da F12 > Network açıkken platforma giriş yapın. Token'ı alan isteği ve ardından giden oturum başlatma ("initiate user session") isteğini **Copy as cURL** ile kopyalayıp bu menüye yapıştırın. **Şimdi dene** ikisini sırayla gönderir ve sonucu gösterir. Sorgulama sırasında oturum yoksa, token'ın süresi dolmak üzereyse (JWT ise süresi okunur) ya da sorgu 401/403 veya giriş sayfası dönerse bu istekler tekrarlanır. Yeni token ve sunucunun verdiği çerezler müşteri/istihbarat isteklerindeki eskilerinin yerine konur ve aynı numara bir kez daha denenir. İki sorgu aynı oturumu paylaşır. Token yanıtta `access_token`, `token`, `accessToken` gibi bir alanda ya da JWT olarak kendiliğinden bulunur; bulunamazsa **Token alanı**na adını yazın. Yenileme de başarısız olursa (yenileme anahtarının süresi dolduysa) sorgulama durur ve sunucunun mesajı gösterilir; o zaman yalnızca token isteğini yeniden kopyalamak yeter. Giriş her seferinde SMS/doğrulama kodu istiyorsa kendiliğinden yenileme yapılamaz.
     - Kopyalanan istek çerez ve oturum bilgisi içerebilir; ayar dosyasında (`belge-tarama.json`) Windows'ta hesabınıza özel şifreli saklanır (DPAPI); diğer sistemlerde düz metindir. Oturumdan alınan token yalnızca bellekte tutulur ve günlüğe yazılmaz.
4. **Excel'e Kaydet:** Başlığın yanındaki **»** paneli kapatıp PDF'e yer açar, kenarda kalan **«** şeridi geri açar; panelin açık/kapalı durumu ve genişliği hatırlanır. **Seç...** ile mevcut dosyayı ya da **Yeni...** ile yeni dosyayı belirleyin, alanları doldurup **Excel'e kaydet**'e basın. Satır ilk çalışma sayfasının sonuna eklenir. PDF dosya yolu da bir alandır: kendiliğinden doldurulur, silinemez ama istemiyorsanız kapatabilir, yeniden adlandırabilir ya da sırasını değiştirebilirsiniz. Kayıttan sonra form temizlenir; hata olursa girilen bilgiler korunur.
   - **Alanları düzenle:** Alanları açıp kapatın, yeniden adlandırın, ▲▼ ile sıralayın ya da silin. **+ Alan ekle** ile dört türde alan eklenir: **Metin** (istenirse çok satırlı), **Tarih** (elle ya da takvimden), **Seçim listesi** (seçenekleri her satıra bir tane yazın) ve **Onay kutusu** (Excel'e "Evet"/"Hayır" yazılır). **Varsayılan** ilk alanlara döner. Alanlar sonraki açılışta hatırlanır.
   - Değerler, Excel'in ilk satırındaki **aynı adlı sütuna** yazılır (büyük/küçük harf önemsiz); o adda sütun yoksa sona yeni sütun eklenir. Böylece alan sırasını değiştirmek ya da yeni alan eklemek eski kayıtları bozmaz. Bir alanı yeniden adlandırırsanız Excel'de yeni bir sütun açılır.

Sınırlar:

- Numaralar PDF'in metin katmanından okunur. **Taranmış (görüntü) PDF'lerde numara bulunamaz** (OCR yok); uygulama bu durumda uyarı gösterir.
- Parola korumalı PDF'ler açılamaz.
- Excel dosyası Excel'de açıkken kayıt yapılamaz; dosyayı kapatıp yeniden deneyin. Yazma geçici dosya üzerinden yapıldığı için yarıda kalan kayıt dosyayı bozmaz.
- Mevcut dosya ClosedXML ile yeniden yazılır. Dosyada grafik, makro, resim gibi özel içerik varsa kayıt için ayrı bir dosya kullanın.

## Ayarlar, hata yönetimi ve günlük

Ayarlar (`belge-tarama.json`), analiz sonuçları (`analiz-sonuclari.json`) ve günlükler uygulamanın ayar klasöründedir:

- Windows: `%AppData%\DocAnalyzer\` (günlük: `logs\docanalyzer-YYYYMMDD.log`)
- macOS: `~/Library/Application Support/DocAnalyzer/`
- Linux: `~/.config/DocAnalyzer/`

İlk açılışta bu klasörde ayar dosyası yoksa, WebAutomater'ın Belge Tarama sekmesinde kullanılan ayarlar ve analiz sonuçları (`WebAutomater` klasöründen) kendiliğinden kopyalanır; eski dosyalara dokunulmaz.

Beklenmeyen bir hata uygulamayı kapatmaz. İşlem yarıda kalır ve pencerenin sağ alt köşesinde kısa bir hata bildirimi çıkar; bildirim birkaç saniye sonra kendiliğinden kapanır. Hatanın ayrıntısı günlük dosyasına yazılır. Bildirimdeki **Günlük klasörünü aç** klasörü açar. Her gün için ayrı dosya tutulur, 30 günden eski dosyalar silinir. Günlüğe uygulamanın açılıp kapanması, klasör açma, PDF açma hataları, gruplama, taşıma, Excel kaydı, analiz ve sorgulamalar yazılır. Sorgulamalarda numara, çerez ve yanıt içeriği; analizde belge metni ve cevap içeriği günlüğe yazılmaz.

## Geliştirme

```bash
dotnet build
dotnet test
```

## Yayınlama

```bash
./build/publish.sh                 # win-x64, linux-x64, osx-arm64, osx-x64
./build/publish.sh osx-arm64       # yalnızca bir platform
pwsh ./build/publish.ps1 -Rids win-x64
```

Her platform için `dist/<rid>/` klasöründe `DocAnalyzer` bulunur. .NET kurulumu gerekmez.

macOS'ta imzasız uygulamayı ilk açışta Finder'da sağ tık → **Aç** demeniz gerekebilir.
