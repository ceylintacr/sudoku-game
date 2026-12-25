# Sudoku

[![Oyna](https://img.shields.io/badge/oyna-taray%C4%B1c%C4%B1da-A8455F)](https://ceylintacr.github.io/sudoku-game/)
![Unity 6.3](https://img.shields.io/badge/Unity-6.3-222222?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-9B4F72)
![Türkçe ve İngilizce](https://img.shields.io/badge/dil-T%C3%BCrk%C3%A7e%20%7C%20English-6F8F72)

[English](README.md) · **Türkçe**

Aklındaki fikri ayrı bir dalda deneyip sonra ekleyebildiğin ya da vazgeçebildiğin bir sudoku oyunu. Bulmacanın zorluğunu boş hücre sayısı değil, çözmek için gereken teknikler belirliyor.

**[Tarayıcıda oyna](https://ceylintacr.github.io/sudoku-game/)**: ilk açılışta yaklaşık 17 MB iner.

<p align="center"><img src="docs/screens.png" alt="Menü, notlu oyun, dal modu ve kazanma ekranı"></p>
<p align="center"><sub>Menü, notlar, dal modu ve kazanma ekranı. Oynanışı gösteren GIF <a href="docs/demo.gif">burada</a>.</sub></p>

## Nasıl oynanır

- **Not:** Hücreye küçük aday rakamlar yaz. Bir rakam girince aynı not satırından, sütunundan ve kutusundan silinir.
- **Dal:** Can kaybetmeden rakam dene. Dal, rakamın doğru olup olmadığını söylemez ama satır, sütun ya da kutudaki çakışmayı gösterir.
- **Ekle ya da vazgeç:** Vazgeçince tahta eski haline döner. İçinde yanlış olan bir dalı eklersen dal silinir ve bir can gider.
- **Can ve ipucu:** İkisinden de üçer tane var.

| Tuş | İşlev |
|---|---|
| Oklar, `1`–`9` | Hücre seç, rakam gir |
| `N` | Not modunu aç ya da kapat |
| `Z` | Geri al |
| `Backspace` | Sil |

## Bir bulmacayı ne zor yapar

Boş hücre saymak iyi bir ölçü değil: ilk sürümü denediğimde en zor seviyedeki 146 bulmacanın 65'i en basit tekniklerle çözülebiliyordu. Artık her bulmacayı bir insan gibi, en kolay teknikten en zoruna doğru çözen bir değerlendirici var. Bulmaca ancak seçtiğin seviyeyi tam olarak gerektiriyorsa kullanılıyor.

| Seviye | Gereken en zor teknik |
|---|---|
| Başlangıç | Rakamın kutuda girebileceği tek yer |
| Acemi | Satır ya da sütundaki tek yer, hücreye kalan tek rakam |
| Tecrübeli | Çiftler ve kilitli adaylar |
| Uzman | Üçlüler, X-Wing, Swordfish, XY-Wing |
| Profesyonel | Bunların hiçbiri yetmez: bir rakamı deneyip nereye vardığına bakmak gerekir |

Bunu üretilen 1.442 bulmacada kontrol ettim. Hepsi kendi seviyesine uyuyordu ve tek çözümlüydü, en yavaşı 129 ms'de üretildi.

## Projeyi açma

Klasörü Unity 6.3 (`6000.3.25f1`) ile aç, `Assets/Scenes/SampleScene.unity` sahnesini aç ve Play'e bas. Arayüz kodla kurulduğu için sahne boş görünür. Testler **Window > General > Test Runner > EditMode** altında.

## Klasör yapısı

```
Assets/
├── Editor/          web sürümünü alan menü komutu
├── Scenes/          tek sahne
├── Scripts/
│   ├── Game/        kurallar, bulmaca üretici ve değerlendirici, Unity kodu yok
│   ├── UI/          ekranlar, tahta, renkler, metinler
│   └── SudokuApp.cs oyunu başlatır, ekranlar arasında geçer
├── Tests/           Game/ için testler
└── WebGLTemplates/  web sürümünün sayfası
```
